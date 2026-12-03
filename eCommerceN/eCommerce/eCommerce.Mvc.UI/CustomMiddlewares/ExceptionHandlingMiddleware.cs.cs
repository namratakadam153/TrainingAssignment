
namespace eCommerce.Mvc.UI.CustomMiddlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "An unhandled exception occurred.");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();

                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                // Re-execute the request using the Error action
                context.SetEndpoint(null);
                context.Request.RouteValues.Clear();

                var originalPath = context.Request.Path;
                var originalQueryString = context.Request.QueryString;

                context.Request.Path = "/Home/Error";
                context.Request.QueryString = QueryString.Empty;

                try
                {
                    await _next(context);
                }
                finally
                {
                    context.Request.Path = originalPath;
                    context.Request.QueryString = originalQueryString;
                }
            }
        }
    }
}
