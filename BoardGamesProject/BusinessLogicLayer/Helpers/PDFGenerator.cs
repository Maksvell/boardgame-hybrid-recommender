using DataAccessLayer.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BusinessLogicLayer.Helpers;

public static class PDFGenerator
{
    public static byte[] GenerateReceiptForUserOrder(Order order)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().PaddingBottom(10).Row(row =>
                {
                    row.RelativeItem(1).Column(col => { });
                    row.RelativeItem(6).Column(col =>
                    {
                        col.Item().Text("Order Receipt").FontSize(18).Bold().AlignCenter();
                        col.Item().Text($"Generated on {DateTime.Now:yyyy-MM-dd HH:mm}").AlignCenter().Italic().FontColor(Colors.Grey.Medium);
                    });
                    row.RelativeItem(1).Column(col =>
                    {
                        col.Item().AlignRight().Width(36).Height(36).Image("../BusinessLogicLayer/Assets/BGSLogo.jpg");
                    });
                });

                page.Content().Column(col =>
                {
                    col.Item().Text("Thank you for your choose!").Bold().FontSize(14).AlignCenter();

                    col.Item().Container().PaddingTop(15).Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text($"Customer: {order.User.Fullname}");
                            col.Item().Text($"Order date: {order.CreationDate:yyyy-MM-dd}");
                            col.Item().Text($"Estimated delivery: {order.EstimatedDeliveryDate:yyyy-MM-dd}");
                        });

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text($"Payment type: {PaymentTypeHelper.GetPaymentTypeString(order.PaymentType)}");
                            col.Item().Text($"Delivery type: {DeliveryTypeHelper.GetDeliveryTypeString(order.DeliveryType)}");
                            col.Item().Text($"Order status: {OrderStatusHelper.GetStatusString(order.Status)}");
                        });
                    });

                    col.Item().Container().PaddingVertical(20).LineHorizontal(1);

                    col.Item().Container().PaddingBottom(15).Text("Products").FontSize(16).Bold().AlignCenter();

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(26);
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Blue.Medium).Padding(2).Text("#").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Lighten2).Padding(2).Text("Product").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Medium).Padding(2).Text("Unit cost").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Lighten2).Padding(2).Text("Quantity").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Medium).Padding(2).Text("Price").FontColor(Colors.White).Bold();
                        });

                        int index = 1;
                        foreach(var productOrder in order.ProductOrders)
                        {
                            table.Cell().BorderRight(1).BorderColor(Colors.Blue.Lighten3).BorderBottom(1).PaddingLeft(2).PaddingVertical(2).Text(index.ToString());
                            table.Cell().BorderRight(1).BorderColor(Colors.Blue.Lighten3).BorderBottom(1).PaddingLeft(2).PaddingVertical(2).Text(productOrder.Product.Name);
                            table.Cell().BorderRight(1).BorderColor(Colors.Blue.Lighten3).BorderBottom(1).PaddingLeft(2).PaddingVertical(2).Text($"{productOrder.Price:C}");
                            table.Cell().BorderRight(1).BorderColor(Colors.Blue.Lighten3).BorderBottom(1).PaddingLeft(2).PaddingVertical(2).Text(productOrder.Count.ToString());
                            table.Cell().BorderColor(Colors.Blue.Lighten3).BorderBottom(1).PaddingLeft(2).PaddingVertical(2).Text($"{productOrder.Price * productOrder.Count:C}");
                            index++;
                        }

                        table.Cell().ColumnSpan(4).Background(Colors.Blue.Medium);
                        table.Cell().Background(Colors.Blue.Medium).Padding(2).Text("Total").AlignLeft().FontColor(Colors.White).Bold();
                        table.Cell().ColumnSpan(4).Background(Colors.Grey.Lighten4);
                        table.Cell().Background(Colors.Grey.Lighten4).Padding(2).AlignLeft().Text($"{order.Price:C}").Bold();
                    });
                });

                page.Footer().AlignCenter().PaddingTop(10).Column(col =>
                {
                    col.Item().Container().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                    col.Item().Text("Programmers are not responsible for anything").FontColor(Colors.Grey.Lighten3).AlignCenter();
                });
            });
        });

        return document.GeneratePdf();
    }
}