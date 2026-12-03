
using eCommerce.Dal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers;

[Area("Carts")]
public class InvoiceController : Controller
{
    private readonly ECommerceDbContext _context;

    public InvoiceController(ECommerceDbContext context)
    {
        _context = context;
    }

    private async Task<eCommerce.Domain.Order?> GetPaidOrder(int id)
    {
        int? paidOrderId = HttpContext.Session.GetInt32("LastPaidOrderId");

        if (paidOrderId == null || paidOrderId.Value != id)
            return null;

        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o =>
                o.OrderId == id && o.OrderStatus == "Paid");
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await GetPaidOrder(id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    public async Task<IActionResult> Download(int id)
    {
        var order = await GetPaidOrder(id);

        if (order == null)
            return NotFound();

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(column =>
                {
                    column.Item().Text("SOLESTYLE")
                        .FontSize(26)
                        .Bold()
                        .FontColor(Colors.Blue.Darken3);

                    column.Item().Text("INVOICE")
                        .FontSize(18)
                        .Bold();

                    column.Item().Text($"Invoice No: SS-{order.OrderId}");
                    column.Item().Text(
                        $"Order Date: {order.OrderDate:dd MMM yyyy}");
                });

                page.Content().PaddingVertical(20).Column(column =>
                {
                    column.Spacing(12);

                    column.Item().Text("Customer Details")
                        .Bold().FontSize(15);

                    column.Item().Text(
                        $"Name: {order.Customer.ContactName}");

                    column.Item().Text(
                        $"Email: {order.Customer.Email}");

                    column.Item().Text(
                        $"Phone: {order.Customer.Phone}");

                    column.Item().Text(
                        $"Address: {order.Customer.Address}, {order.Customer.City}");

                    column.Item().PaddingTop(15)
                        .Text("Purchased Products")
                        .Bold().FontSize(15);

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("Product");
                            header.Cell().Element(HeaderStyle).Text("Size");
                            header.Cell().Element(HeaderStyle).Text("Qty");
                            header.Cell().Element(HeaderStyle).Text("Price");
                            header.Cell().Element(HeaderStyle).Text("Total");
                        });

                        foreach (var item in order.OrderItems)
                        {
                            table.Cell().Element(CellStyle).Text(item.ProductName);
                            table.Cell().Element(CellStyle).Text(item.Size.ToString());
                            table.Cell().Element(CellStyle).Text(item.Quantity.ToString());
                            table.Cell().Element(CellStyle).Text(
                                $"Rs. {item.UnitPrice:N2}");
                            table.Cell().Element(CellStyle).Text(
                                $"Rs. {item.UnitPrice * item.Quantity:N2}");
                        }
                    });

                    column.Item().PaddingTop(20).AlignRight()
                        .Text($"Grand Total: Rs. {order.TotalAmount:N2}")
                        .Bold().FontSize(17)
                        .FontColor(Colors.Blue.Darken3);

                    column.Item().Text("Payment Status: PAID")
                        .Bold().FontColor(Colors.Green.Darken2);

                    column.Item().PaddingTop(20)
                        .AlignCenter()
                        .Text("Thank you for shopping with SoleStyle!");
                });

                page.Footer().AlignCenter().Text(
                    "SoleStyle - Step Into Something Amazing.");
            });
        }).GeneratePdf();

        return File(
            pdf,
            "application/pdf",
            $"SoleStyle-Invoice-{order.OrderId}.pdf");
    }

    private static IContainer HeaderStyle(IContainer container)
    {
        return container
            .Background(Colors.Blue.Darken3)
            .Padding(8)
            .DefaultTextStyle(x => x
                .FontColor(Colors.White)
                .Bold());
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(8);
    }
}
