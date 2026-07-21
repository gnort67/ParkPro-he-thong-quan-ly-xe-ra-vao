using ParkingManagement.Web.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ParkingManagement.Web.Services;

public class PdfService
{
    public PdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateInvoicePdf(Invoice invoice)
    {
        var session = invoice.ParkingSession!;
        var vehicle = session.Vehicle!;
        var zone = session.Zone!;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("HỆ THỐNG QUẢN LÝ BÃI XE").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
                            c.Item().Text("ParkPro Management System").FontSize(9).FontColor(Colors.Grey.Darken1);
                        });
                        row.ConstantItem(100).AlignRight().Text(invoice.Status == PaymentStatus.Paid ? "ĐÃ THANH TOÁN" : "CHƯA THANH TOÁN")
                            .Bold().FontSize(9).FontColor(invoice.Status == PaymentStatus.Paid ? Colors.Green.Darken2 : Colors.Red.Darken2);
                    });
                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(15).Column(col =>
                {
                    col.Item().AlignCenter().Text("HÓA ĐƠN GỬI XE").Bold().FontSize(16);
                    col.Item().AlignCenter().PaddingBottom(10).Text($"Số: {invoice.InvoiceCode}").FontSize(10).FontColor(Colors.Grey.Darken2);

                    col.Item().PaddingTop(5).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(1);
                            c.RelativeColumn(1.5f);
                        });

                        void Row(string label, string value)
                        {
                            table.Cell().Padding(4).Text(label).FontColor(Colors.Grey.Darken2);
                            table.Cell().Padding(4).Text(value).Bold();
                        }

                        Row("Mã vé", session.TicketCode);
                        Row("Biển số xe", vehicle.LicensePlate);
                        Row("Loại xe", vehicle.VehicleType?.Name ?? "");
                        Row("Khu vực đỗ", $"{zone.Code} - {zone.Name}");
                        Row("Thời gian vào", session.EntryTime.ToString("HH:mm dd/MM/yyyy"));
                        Row("Thời gian ra", session.ExitTime?.ToString("HH:mm dd/MM/yyyy") ?? "-");
                        Row("Thời gian gửi", FormatDuration(session.Duration));
                        Row("Khách hàng", invoice.Customer?.FullName ?? "Khách vãng lai");
                        Row("Số điện thoại", invoice.Customer?.Phone ?? "-");
                    });

                    col.Item().PaddingTop(15).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(2);
                            c.RelativeColumn(1);
                        });

                        table.Cell().Text("Tiền gửi xe");
                        table.Cell().AlignRight().Text($"{invoice.Amount:N0} đ");

                        table.Cell().Text("Giảm giá");
                        table.Cell().AlignRight().Text($"- {invoice.Discount:N0} đ");

                        table.Cell().PaddingTop(6).Text("TỔNG CỘNG").Bold().FontSize(12);
                        table.Cell().PaddingTop(6).AlignRight().Text($"{invoice.TotalAmount:N0} đ").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                    });

                    col.Item().PaddingTop(15).Row(row =>
                    {
                        row.RelativeItem().Text(t =>
                        {
                            t.Span("Phương thức thanh toán: ").FontColor(Colors.Grey.Darken2);
                            t.Span(GetPaymentMethodName(invoice.PaymentMethod)).Bold();
                        });
                    });
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text(t =>
                        {
                            t.Span("Ngày lập hóa đơn: ").FontColor(Colors.Grey.Darken2);
                            t.Span(invoice.IssuedDate.ToString("HH:mm dd/MM/yyyy")).Bold();
                        });
                    });
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text(t =>
                        {
                            t.Span("Người lập: ").FontColor(Colors.Grey.Darken2);
                            t.Span(invoice.IssuedBy ?? "-").Bold();
                        });
                    });

                    if (!string.IsNullOrWhiteSpace(invoice.Note))
                    {
                        col.Item().PaddingTop(8).Text(t =>
                        {
                            t.Span("Ghi chú: ").FontColor(Colors.Grey.Darken2);
                            t.Span(invoice.Note);
                        });
                    }
                });

                page.Footer().Column(col =>
                {
                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    col.Item().PaddingTop(6).AlignCenter().Text("Cảm ơn Quý khách. Vui lòng giữ hóa đơn để đối soát khi cần thiết.")
                        .FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        });

        return document.GeneratePdf();
    }

    private static string FormatDuration(TimeSpan ts)
    {
        var totalHours = (int)ts.TotalHours;
        var minutes = ts.Minutes;
        return $"{totalHours} giờ {minutes} phút";
    }

    private static string GetPaymentMethodName(PaymentMethod method) => method switch
    {
        PaymentMethod.Cash => "Tiền mặt",
        PaymentMethod.BankTransfer => "Chuyển khoản",
        PaymentMethod.Card => "Thẻ / QR",
        _ => method.ToString()
    };
}
