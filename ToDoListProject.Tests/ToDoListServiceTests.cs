using AutoMapper;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoListProject.DTO;
using ToDoListProject.Exceptions;
using ToDoListProject.Model;
using ToDoListProject.Repositories;
using ToDoListProject.Services;
using Xunit;

namespace ToDoListProject.Tests.Services
{
    public class ToDoListServiceTests
    {
        private readonly Mock<IToDoListRepository> _mockRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ToDoListService _service;

        public ToDoListServiceTests()
        {
            _mockRepo = new Mock<IToDoListRepository>();
            _mockMapper = new Mock<IMapper>();
            _service = new ToDoListService(_mockRepo.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllTasksAsync_ReturnsMappedDTOList_WithOneTask()
        {
            // Arrange
            var fakeTasks = new List<ToDoList>
            {
                new ToDoList
                {
                    Id = 1,
                    Title = "Task 1",
                    Description = "Mock description",
                    DueDate = new DateTime(2025, 8, 28),
                    IsCompleted = false,
                    Priority = Priority.Medium,
                    ParentTaskId = null
                }
            };

            var fakeDtoList = new List<GetTaskDTO>
            {
                new GetTaskDTO
                {
                    Id = 1,
                    Title = "Task 1",
                    Description = "Mock description",
                    DueDate = new DateTime(2025, 8, 28),
                    IsCompleted = false,
                    Priority = Priority.Medium
                }
            };

            _mockRepo.Setup(r => r.GetAllAsync())
                     .ReturnsAsync(fakeTasks);

            _mockMapper.Setup(m => m.Map<List<GetTaskDTO>>(fakeTasks))
                       .Returns(fakeDtoList);

            // Act
            var result = await _service.GetAllTasksAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Task 1", result[0].Title);
            Assert.Equal(Priority.Medium, result[0].Priority);
        }

        [Fact]
        public async Task GetTaskByIdAsync_ExistingId_ReturnsMappedDTO()
        {
            // Arrange
            var taskId = 1;
            var task = new ToDoList
            {
                Id = taskId,
                Title = "Test Task",
                Description = "Sample description",
                DueDate = DateTime.Now.AddDays(1),
                IsCompleted = false,
                Priority = Priority.High
            };

            var dto = new GetTaskDTO
            {
                Id = taskId,
                Title = "Test Task",
                Description = "Sample description",
                DueDate = task.DueDate,
                IsCompleted = false,
                Priority = Priority.High
            };

            _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _mockMapper.Setup(m => m.Map<GetTaskDTO>(task)).Returns(dto);

            // Act
            var result = await _service.GetTaskByIdAsync(taskId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(taskId, result.Id);
            Assert.Equal("Test Task", result.Title);
            Assert.Equal(dto.Description, result.Description);
            Assert.Equal(dto.DueDate, result.DueDate);
            Assert.Equal(dto.IsCompleted, result.IsCompleted);
            Assert.Equal(dto.Priority, result.Priority);
        }

        [Fact]
        public async Task GetTaskByIdAsync_UnknownId_ThrowsNoIdException()
        {
            // Arrange
            var unknownId = 999;

            _mockRepo.Setup(r => r.GetByIdAsync(unknownId)).ReturnsAsync((ToDoList)null);

            // Act & Assert
            await Assert.ThrowsAsync<NoIdException>(() => _service.GetTaskByIdAsync(unknownId));
        }

        [Fact]
        public async Task AddTaskAsync_ValidTask_AddsTaskAndReturnsId()
        {
            // Arrange
            var addDto = new AddParentTaskDTO { Title = "New Task", IsCompleted = true};
            var entity = new ToDoList { Id = 42, Title = "New Task", IsCompleted=true };

            _mockMapper.Setup(m => m.Map<ToDoList>(addDto)).Returns(entity);
            _mockRepo.Setup(r => r.AddAsync(entity)).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _service.AddTaskAsync(addDto);

            // Assert
            Assert.Equal(entity.Id, result);
            _mockRepo.Verify(r => r.AddAsync(entity), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task AddTaskAsync_EmptyTitle_ThrowsArgumentException()
        {
            // Arrange
            var invalidDto = new AddParentTaskDTO { Title = "  " , IsCompleted = true };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.AddTaskAsync(invalidDto));
        }

        [Fact]
        public async Task UpdateTaskAsync_ExistingTask_UpdatesSuccessfully()
        {
            // Arrange
            var updateDto = new UpdateParentTaskDTO
            {
                Id = 1,
                Title = "Updated Title",
                Description = "Updated Description",
                DueDate = new DateTime(2025, 9, 1),
                Priority = Priority.High,
                ParentTaskId = null
            };

            var existingTask = new ToDoList
            {
                Id = 1,
                Title = "Old Title",
                Description = "Old Description",
                DueDate = new DateTime(2025, 8, 28),
                Priority = Priority.Medium,
                IsCompleted = false,
                ParentTaskId = 5
            };

            _mockRepo.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync(existingTask);
            _mockRepo.Setup(r => r.Update(It.IsAny<ToDoList>()));
            _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            await _service.UpdateTaskAsync(updateDto);

            // Assert
            _mockRepo.Verify(r => r.GetByIdAsync(updateDto.Id), Times.Once);
            _mockRepo.Verify(r => r.Update(It.Is<ToDoList>(t =>
                t.Title == updateDto.Title &&
                t.Description == updateDto.Description &&
                t.DueDate == updateDto.DueDate &&
                t.Priority == updateDto.Priority &&
                t.ParentTaskId == updateDto.ParentTaskId
            )), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateTaskAsync_TaskNotFound_ThrowsNoIdException()
        {
            // Arrange
            var updateDto = new UpdateParentTaskDTO { Id = 999, Title = "Any" };
            _mockRepo.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync((ToDoList)null);

            // Act & Assert
            await Assert.ThrowsAsync<NoIdException>(() => _service.UpdateTaskAsync(updateDto));
        }

        [Fact]
        public async Task DeleteTaskAsync_ExistingTask_DeletesSuccessfully()
        {
            // Arrange
            int taskId = 1;
            var existingTask = new ToDoList { Id = taskId, Title = "Task to Delete", IsCompleted=true };

            _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(existingTask);
            _mockRepo.Setup(r => r.Delete(existingTask));
            _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteTaskAsync(taskId);

            // Assert
            _mockRepo.Verify(r => r.GetByIdAsync(taskId), Times.Once);
            _mockRepo.Verify(r => r.Delete(existingTask), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteTaskAsync_TaskNotFound_ThrowsNoIdException()
        {
            // Arrange
            int taskId = 999;
            _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((ToDoList)null);

            // Act & Assert
            await Assert.ThrowsAsync<NoIdException>(() => _service.DeleteTaskAsync(taskId));
        }

        [Fact]
        public async Task MarkTaskAsCompleted_AllSubtasksCompleted_ReturnsTrue()
        {
            // Arrange
            int taskId = 1;
            var task = new ToDoList
            {
                Id = taskId,
                Title = "task1",
                IsCompleted = false,
                SubTasks = new List<ToDoList>
                    {
                        new ToDoList { Title = "sub1", IsCompleted = true },
                        new ToDoList { Title = "sub2", IsCompleted = true }
                    }
            };

            _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
            _mockRepo.Setup(r => r.Update(task));
            _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _service.MarkTaskAsCompleted(taskId);

            // Assert
            Assert.True(result);
            Assert.True(task.IsCompleted);
            _mockRepo.Verify(r => r.Update(task), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task MarkTaskAsCompleted_TaskNotFound_ThrowsNoIdException()
        {
            // Arrange
            int taskId = 999;
            _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((ToDoList)null);

            // Act & Assert
            await Assert.ThrowsAsync<NoIdException>(() => _service.MarkTaskAsCompleted(taskId));
        }

        [Fact]
        public async Task MarkTaskAsCompleted_SubtasksIncomplete_ThrowsInvalidOperationException()
        {
            // Arrange
            int taskId = 1;
            var task = new ToDoList
            {
                Id = taskId,
                Title = "task1",
                IsCompleted = false,
                SubTasks = new List<ToDoList>
                    {
                        new ToDoList { Title = "sub1", IsCompleted = true },
                        new ToDoList { Title = "sub2", IsCompleted = false } // Incomplete subtask
                    }
            };

            _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.MarkTaskAsCompleted(taskId));
        }

        [Fact]
        public async Task GetFilteredTasksAsync_ReturnsMappedDTOs()
        {
            // Arrange
            var filters = new TaskFilterParamsDTO(); // Fill if needed
            var tasks = new List<ToDoList>
                {
                    new ToDoList { Id = 1, Title = "Filtered Task", IsCompleted=true }
                };

            var mapped = new List<GetTaskDTO>
                {
                    new GetTaskDTO { Id = 1, Title = "Filtered Task", IsCompleted = true }
                };

            _mockRepo.Setup(r => r.GetFilteredTasksAsync(filters)).ReturnsAsync(tasks);
            _mockMapper.Setup(m => m.Map<List<GetTaskDTO>>(tasks)).Returns(mapped);

            // Act
            var result = await _service.GetFilteredTasksAsync(filters);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Filtered Task", result[0].Title);
        }

        [Fact]
        public async Task GetSortedTasksByPriorityAsync_ReturnsSortedMappedDTOs()
        {
            // Arrange
            string order = "asc";
            var tasks = new List<ToDoList>
                {
                    new ToDoList { Id = 1, Title = "Task A", IsCompleted=true, Priority=Priority.High }
                };

            var mapped = new List<GetTaskDTO>
                {
                    new GetTaskDTO { Id = 1, Title = "Task A", IsCompleted=true, Priority=Priority.High }
                };

            _mockRepo.Setup(r => r.GetSortedByPriorityAsync(order)).ReturnsAsync(tasks);
            _mockMapper.Setup(m => m.Map<List<GetTaskDTO>>(tasks)).Returns(mapped);

            // Act
            var result = await _service.GetSortedTasksByPriorityAsync(order);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Task A", result[0].Title);
        }

        [Fact]
        public async Task GetPaginatedTasksAsync_ReturnsPaginatedDTOs()
        {
            // Arrange
            int page = 1, size = 10;
            var tasks = new List<ToDoList>
                {
                    new ToDoList { Id = 1, Title = "Paginated Task", IsCompleted=true }
                };

            var mapped = new List<GetTaskDTO>
                {
                    new GetTaskDTO { Id = 1, Title = "Paginated Task", IsCompleted = true }
                };

            _mockRepo.Setup(r => r.GetTaskPaginatedAsync(page, size)).ReturnsAsync(tasks);
            _mockMapper.Setup(m => m.Map<List<GetTaskDTO>>(tasks)).Returns(mapped);

            // Act
            var result = await _service.GetPaginatedTasksAsync(page, size);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Paginated Task", result[0].Title);
        }
    }
}
