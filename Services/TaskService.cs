using FluentValidation;
using TaskManagementApi.Data;
using TaskManagementApi.Models;

namespace TaskManagementApi.Services
{
 
    public class TaskService : ITaskService
    {
        private readonly TaskDbContext _context;
        private readonly IValidator<CreateTaskRequest> _validator;
        private readonly ILogger<TaskService> _logger;

        public TaskService(
            TaskDbContext context, 
            IValidator<CreateTaskRequest> validator,
            ILogger<TaskService> logger)
        {
            _context = context;
            _validator = validator;
            _logger = logger;
        }

        public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Task creation validation failed: {Errors}", 
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                throw new ValidationException(validationResult.Errors);
            }

            var task = new CaseworkTask
            {
                Title = request.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) 
                    ? null 
                    : request.Description.Trim(),
                Status = request.Status,
                DueDateTime = request.DueDateTime,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Task created successfully with ID: {TaskId}", task.Id);

                return MapToResponse(task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task");
                throw new ApplicationException("An error occurred while creating the task", ex);
            }
        }

        private TaskResponse MapToResponse(CaseworkTask task)
        {
            return new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status.ToString(),
                DueDateTime = task.DueDateTime,
                CreatedAt = task.CreatedAt
            };
        }
    }
}