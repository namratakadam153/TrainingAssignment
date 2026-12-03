using DAL;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public abstract class Repository<TEntity>(PoDbContext context) : IRepository<TEntity>
    where TEntity : class, new()
{
    protected PoDbContext Context { get; } = context;
    protected DbSet<TEntity> Set => Context.Set<TEntity>();
    protected virtual IQueryable<TEntity> Query => Set;
    protected virtual Task<bool> HasDependentsAsync(int id) => Task.FromResult(false);

    public async Task<IReadOnlyList<TEntity>> GetAllAsync() =>
        await Query.AsNoTracking().ToListAsync();

    public Task<TEntity?> GetByIdAsync(int id)
    {
        var entityType = Context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"No EF entity type is registered for {typeof(TEntity).Name}.");
        var keyProperty = entityType.FindPrimaryKey()?.Properties.Single()
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} must have one primary key.");

        return Query.AsNoTracking()
            .SingleOrDefaultAsync(entity => EF.Property<int>(entity, keyProperty.Name) == id);
    }

    public async Task AddAsync(TEntity entity)
    {
        var entityType = Context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"No EF entity type is registered for {typeof(TEntity).Name}.");
        var keyProperty = entityType.FindPrimaryKey()?.Properties.Single()
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} must have one primary key.");
        var newEntity = new TEntity();
        var entry = Context.Entry(newEntity);
        entry.CurrentValues.SetValues(entity);
        entry.Property(keyProperty.Name).CurrentValue = 0;
        await Set.AddAsync(newEntity);
        await Context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TEntity entity)
    {
        var entityType = Context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"No EF entity type is registered for {typeof(TEntity).Name}.");
        var keyProperty = entityType.FindPrimaryKey()?.Properties.Single()
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} must have one primary key.");
        var id = Context.Entry(entity).Property<int>(keyProperty.Name).CurrentValue;
        var existingEntity = await Set.FindAsync(id);

        if (existingEntity is null)
        {
            throw new KeyNotFoundException($"{typeof(TEntity).Name} {id} was not found.");
        }

        Context.Entry(existingEntity).CurrentValues.SetValues(entity);
        await Context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var transaction = await Context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var entity = await Set.FindAsync(id);
        if (entity is null)
        {
            throw new KeyNotFoundException($"{typeof(TEntity).Name} {id} was not found.");
        }

        if (await HasDependentsAsync(id))
        {
            throw new InvalidOperationException($"This {typeof(TEntity).Name} cannot be deleted because dependent records exist.");
        }

        Set.Remove(entity);
        await Context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
