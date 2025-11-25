using TaskManagementApi.Models;

namespace TaskManagementApi.Services
{

    public interface ITaskService
    {
        Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request);
    }
}