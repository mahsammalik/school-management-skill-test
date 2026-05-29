using DotNET_service.Models;

namespace DotNET_service.Services;

public interface IPdfReportGenerator
{
    byte[] GenerateStudentReport(StudentDetail student);
}
