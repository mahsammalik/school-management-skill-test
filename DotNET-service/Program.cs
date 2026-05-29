using DotNET_service.Models;
using DotNET_service.Options;
using DotNET_service.Services;
using Microsoft.Extensions.Options;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<BackendApiOptions>(
    builder.Configuration.GetSection(BackendApiOptions.SectionName)
);

builder.Services.AddHttpClient<IStudentApiClient, StudentApiClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<BackendApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
});

builder.Services.AddSingleton<IPdfReportGenerator, QuestPdfReportGenerator>();

QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

app.MapGet("/api/v1/students/{id:int}/report", async (
    int id,
    IStudentApiClient studentApiClient,
    IPdfReportGenerator pdfReportGenerator,
    CancellationToken cancellationToken
) =>
{
    var student = await studentApiClient.GetStudentByIdAsync(id, cancellationToken);
    if (student is null)
    {
        return Results.NotFound(new { message = "Student not found" });
    }

    var pdfBytes = pdfReportGenerator.GenerateStudentReport(student);
    var fileName = $"student-{student.Id}-report.pdf";
    return Results.File(pdfBytes, "application/pdf", fileName);
})
.WithName("GetStudentReport");

app.Run();
