using DotNET_service.Models;

namespace DotNET_service.Services;

public interface IStudentApiClient
{
    Task<StudentDetail?> GetStudentByIdAsync(int id, CancellationToken cancellationToken);
}
