using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagementApi.Data;
using TaskManagementApi.Models;
using TaskManagementApi.Services;

namespace TaskManagementApi.Tests.Services
{
    public class TaskServiceTests : IDisposable
    {
        private readonly TaskDbContext _context;
        private readonly Mock<IValidator<CreateTaskRequest>> _mockValidator;
        private readonly Mock<ILogger<TaskService>> _mockLogger;
        private readonly TaskService _service;

        public TaskServiceTests()
        {
            var options = new DbContextOptionsBuilder<TaskDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TaskDbContext(options);
            _mockValidator = new Mock<IValidator<CreateTaskRequest>>();
            _mockLogger = new Mock<ILogger<TaskService>>();
            _service = new TaskService(_context, _mockValidator.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task CreateTaskAsync_WithValidRequest_ReturnsTaskResponse()
        {
            var request = new CreateTaskRequest
            {
                Title = "Test Task",
                Description = "Test Description",
                Status = TaskStatus.Pending,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            _mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), default))
                .ReturnsAsync(new ValidationResult());

            var result = await _service.CreateTaskAsync(request);

            result.Should().NotBeNull();
            result.Id.Should().BeGreaterThan(0);
            result.Title.Should().Be("Test Task");
            result.Description.Should().Be("Test Description");
            result.Status.Should().Be("Pending");
            result.DueDateTime.Should().BeCloseTo(request.DueDateTime, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public async Task CreateTaskAsync_WithInvalidRequest_ThrowsValidationException()
        {
            var request = new CreateTaskRequest
            {
                Title = "", 
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            var validationFailures = new List<ValidationFailure>
            {
                new ValidationFailure("Title", "Title is required")
            };

            _mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), default))
                .ReturnsAsync(new ValidationResult(validationFailures));

            await Assert.ThrowsAsync<ValidationException>(() => 
                _service.CreateTaskAsync(request));
        }

        [Fact]
        public async Task CreateTaskAsync_TrimsWhitespaceFromTitle()
        {
            var request = new CreateTaskRequest
            {
                Title = "  Test Task  ",
                Description = "  Test Description  ",
                Status = TaskStatus.Pending,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            _mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), default))
                .ReturnsAsync(new ValidationResult());

            var result = await _service.CreateTaskAsync(request);

            result.Title.Should().Be("Test Task");
            result.Description.Should().Be("Test Description");
        }

        [Fact]
        public async Task CreateTaskAsync_WithNullDescription_SavesAsNull()
        {
            var request = new CreateTaskRequest
            {
                Title = "Test Task",
                Description = null,
                Status = TaskStatus.Pending,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            _mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), default))
                .ReturnsAsync(new ValidationResult());

            var result = await _service.CreateTaskAsync(request);

            result.Description.Should().BeNull();
        }

        [Fact]
        public async Task CreateTaskAsync_WithEmptyDescription_SavesAsNull()
        {
            var request = new CreateTaskRequest
            {
                Title = "Test Task",
                Description = "   ",
                Status = TaskStatus.Pending,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            _mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), default))
                .ReturnsAsync(new ValidationResult());

            var result = await _service.CreateTaskAsync(request);

            result.Description.Should().BeNull();
        }

        [Fact]
        public async Task CreateTaskAsync_SavesTaskToDatabase()
        {
            var request = new CreateTaskRequest
            {
                Title = "Database Test",
                Status = TaskStatus.InProgress,
                DueDateTime = DateTime.UtcNow.AddDays(2)
            };

            _mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), default))
                .ReturnsAsync(new ValidationResult());

            var result = await _service.CreateTaskAsync(request);

            var savedTask = await _context.Tasks.FindAsync(result.Id);
            savedTask.Should().NotBeNull();
            savedTask!.Title.Should().Be("Database Test");
            savedTask.Status.Should().Be(TaskStatus.InProgress);
        }

        [Fact]
        public async Task CreateTaskAsync_SetsCreatedAtToCurrentTime()
        {
            var request = new CreateTaskRequest
            {
                Title = "Time Test",
                Status = TaskStatus.Pending,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            _mockValidator
                .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), default))
                .ReturnsAsync(new ValidationResult());

            var beforeCreate = DateTime.UtcNow;

            var result = await _service.CreateTaskAsync(request);

            var afterCreate = DateTime.UtcNow;

            result.CreatedAt.Should().BeOnOrAfter(beforeCreate);
            result.CreatedAt.Should().BeOnOrBefore(afterCreate);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}