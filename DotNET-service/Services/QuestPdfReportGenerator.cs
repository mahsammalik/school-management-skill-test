using DotNET_service.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DotNET_service.Services;

public sealed class QuestPdfReportGenerator : IPdfReportGenerator
{
    public byte[] GenerateStudentReport(StudentDetail student)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(32);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(text => text.FontSize(11));

                page.Header().Text("Student Report").FontSize(20).SemiBold().FontColor(Colors.Blue.Darken2);

                page.Content().Column(column =>
                {
                    column.Spacing(8);
                    AddField(column, "Student ID", student.Id.ToString());
                    AddField(column, "Name", student.Name);
                    AddField(column, "Email", student.Email);
                    AddField(column, "Gender", student.Gender);
                    AddField(column, "Date of Birth", FormatDate(student.Dob));
                    AddField(column, "Phone", student.Phone);
                    AddField(column, "Class", student.ClassName);
                    AddField(column, "Section", student.Section);
                    AddField(column, "Roll", student.Roll?.ToString());
                    AddField(column, "Admission Date", FormatDate(student.AdmissionDate));
                    AddField(column, "Reporter", student.ReporterName);
                    AddField(column, "Current Address", student.CurrentAddress);
                    AddField(column, "Permanent Address", student.PermanentAddress);
                    AddField(column, "Father Name", student.FatherName);
                    AddField(column, "Father Phone", student.FatherPhone);
                    AddField(column, "Mother Name", student.MotherName);
                    AddField(column, "Mother Phone", student.MotherPhone);
                    AddField(column, "Guardian Name", student.GuardianName);
                    AddField(column, "Guardian Phone", student.GuardianPhone);
                    AddField(column, "Relation Of Guardian", student.RelationOfGuardian);
                    AddField(column, "System Access", student.SystemAccess ? "Active" : "Inactive");
                });

                page.Footer().AlignRight().Text(x =>
                {
                    x.Span("Generated on ");
                    x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'"));
                });
            });
        }).GeneratePdf();
    }

    private static void AddField(ColumnDescriptor column, string label, string? value)
    {
        column.Item().Row(row =>
        {
            row.ConstantItem(150).Text(label).SemiBold();
            row.RelativeItem().Text(string.IsNullOrWhiteSpace(value) ? "-" : value);
        });
    }

    private static string FormatDate(DateTime? date)
    {
        return date?.ToString("yyyy-MM-dd") ?? "-";
    }
}
