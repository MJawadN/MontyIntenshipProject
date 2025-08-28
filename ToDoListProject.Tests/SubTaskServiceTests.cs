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
    public class SubTaskServiceTests
    {
        private readonly Mock<ISubTaskRepository> _mockRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly SubTaskService _service;

        public SubTaskServiceTests()
        {
            _mockRepo = new Mock<ISubTaskRepository>();
            _mockMapper = new Mock<IMapper>();
            _service = new SubTaskService(_mockRepo.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetSubTasksAsync_ReturnsMappedList()
        {
            // Arrange
            int taskId = 1;
            var subTasks = new List<ToDoList>
                {
                    new ToDoList { Id = 10, Title = "Subtask 1", IsCompleted= true }
                };
            var dtoList = new List<GetSubTaskDTO>
                {
                    new GetSubTaskDTO { Id = 10, Title = "Subtask 1" , IsCompleted = true}
                };

            _mockRepo.Setup(r => r.GetSubTasksAsync(taskId)).ReturnsAsync(subTasks);
            _mockMapper.Setup(m => m.Map<List<GetSubTaskDTO>>(subTasks)).Returns(dtoList);

            // Act
            var result = await _service.GetSubTasksAsync(taskId);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Subtask 1", result[0].Title);
        }

        [Fact]
        public async Task GetSubTaskByIdAsync_ReturnsMappedDTO()
        {
            // Arrange
            int taskId = 1, subtaskId = 10;
            var subTask = new ToDoList { Id = subtaskId, Title = "Subtask 10", IsCompleted = true };
            var dto = new GetSubTaskDTO { Id = subtaskId, Title = "Subtask 10", IsCompleted = true };

            _mockRepo.Setup(r => r.GetSubTaskByIdAsync(taskId, subtaskId)).ReturnsAsync(subTask);
            _mockMapper.Setup(m => m.Map<GetSubTaskDTO>(subTask)).Returns(dto);

            // Act
            var result = await _service.GetSubTaskByIdAsync(taskId, subtaskId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(subtaskId, result.Id);
            Assert.Equal("Subtask 10", result.Title);
        }

        [Fact]
        public async Task CreateSubTaskAsync_CreatesAndReturnsId()
        {
            // Arrange
            int taskId = 1;
            var addDto = new AddSubTaskDTO { Title = "New Subtask", IsCompleted=true };
            var entity = new ToDoList { Id = 42, Title = "New Subtask", IsCompleted = true, ParentTaskId = taskId };

            _mockMapper.Setup(m => m.Map<ToDoList>(addDto)).Returns(entity);
            _mockRepo.Setup(r => r.AddSubTaskAsync(entity)).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateSubTaskAsync(taskId, addDto);

            // Assert
            Assert.Equal(entity.Id, result);
            _mockRepo.Verify(r => r.AddSubTaskAsync(entity), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateSubTaskAsync_ExistingSubTask_UpdatesSuccessfully()
        {
            // Arrange
            int taskId = 1, subtaskId = 10;
            var existing = new ToDoList { Id = subtaskId, Title="Title", ParentTaskId = taskId, IsCompleted=false };
            var updateDto = new UpdateSubtaskDTO
            {
                Title = "Updated Title",
                Description = "Updated Desc",
                DueDate = DateTime.Now.AddDays(5),
                IsCompleted = true,
                Priority = Priority.High,
                ParentTaskId = taskId
            };

            _mockRepo.Setup(r => r.GetSubTaskByIdAsync(taskId, subtaskId)).ReturnsAsync(existing);
            _mockRepo.Setup(r => r.UpdateSubTaskAsync(existing)).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            await _service.UpdateSubTaskAsync(taskId, subtaskId, updateDto);

            // Assert
            Assert.Equal(updateDto.Title, existing.Title);
            Assert.Equal(updateDto.Description, existing.Description);
            Assert.Equal(updateDto.IsCompleted, existing.IsCompleted);
            _mockRepo.Verify(r => r.UpdateSubTaskAsync(existing), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateSubTaskAsync_SubTaskNotFound_ThrowsNoIdException()
        {
            // Arrange
            int taskId = 1, subtaskId = 99;
            var existing = new ToDoList { Id = 2, Title = "Title", ParentTaskId = taskId, IsCompleted = false };
            var updateDto = new UpdateSubtaskDTO
            {
                Title = "Updated Title Wrong",
                Description = "Updated Desc",
                DueDate = DateTime.Now.AddDays(5),
                IsCompleted = true,
                Priority = Priority.Medium,
                ParentTaskId = taskId
            };

            _mockRepo.Setup(r => r.GetSubTaskByIdAsync(taskId, subtaskId)).ReturnsAsync((ToDoList)null);

            // Act & Assert
            await Assert.ThrowsAsync<NoIdException>(() => _service.UpdateSubTaskAsync(taskId, subtaskId, updateDto));
        }

        [Fact]
        public async Task DeleteSubTaskAsync_ExistingSubTask_DeletesSuccessfully()
        {
            // Arrange
            int taskId = 1, subtaskId = 10;
            var subTask = new ToDoList { Id = subtaskId, Title= "SubToDelete", IsCompleted = true, ParentTaskId = taskId };

            _mockRepo.Setup(r => r.GetSubTaskByIdAsync(taskId, subtaskId)).ReturnsAsync(subTask);
            _mockRepo.Setup(r => r.DeleteSubTaskAsync(subTask)).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteSubTaskAsync(taskId, subtaskId);

            // Assert
            _mockRepo.Verify(r => r.DeleteSubTaskAsync(subTask), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteSubTaskAsync_SubTaskNotFound_ThrowsNoIdException()
        {
            // Arrange
            int taskId = 1, subtaskId = 99;

            _mockRepo.Setup(r => r.GetSubTaskByIdAsync(taskId, subtaskId)).ReturnsAsync((ToDoList)null);

            // Act & Assert
            await Assert.ThrowsAsync<NoIdException>(() => _service.DeleteSubTaskAsync(taskId, subtaskId));
        }

        [Fact]
        public async Task GetFilteredSubTasksAsync_ReturnsMappedDTOs()
        {
            // Arrange
            int taskId = 1;
            var filters = new TaskFilterParamsDTO();
            var filteredSubTasks = new List<ToDoList>
                {
                    new ToDoList { Id = 10, Title = "Filtered Subtask" , IsCompleted = true}
                };
            var dtoList = new List<GetSubTaskDTO>
                {
                    new GetSubTaskDTO { Id = 10, Title = "Filtered Subtask" , IsCompleted = true}
                };

            _mockRepo.Setup(r => r.GetFilteredSubTasksAsync(taskId, filters)).ReturnsAsync(filteredSubTasks);
            _mockMapper.Setup(m => m.Map<List<GetSubTaskDTO>>(filteredSubTasks)).Returns(dtoList);

            // Act
            var result = await _service.GetFilteredSubTasksAsync(taskId, filters);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Filtered Subtask", result[0].Title);
        }

        [Fact]
        public async Task GetPaginatedSubTasksAsync_ReturnsPaginatedDTOs()
        {
            // Arrange
            int taskId = 1, pageNumber = 1, pageSize = 10;
            var subTasks = new List<ToDoList>
                {
                    new ToDoList { Id = 10, Title = "Paginated Subtask" , IsCompleted = true}
                };
            var dtoList = new List<GetSubTaskDTO>
                {
                    new GetSubTaskDTO { Id = 10, Title = "Paginated Subtask" , IsCompleted = true}
                };

            _mockRepo.Setup(r => r.GetSubTaskPaginatedAsync(taskId, pageNumber, pageSize)).ReturnsAsync(subTasks);
            _mockMapper.Setup(m => m.Map<List<GetSubTaskDTO>>(subTasks)).Returns(dtoList);

            // Act
            var result = await _service.GetPaginatedSubTasksAsync(taskId, pageNumber, pageSize);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Paginated Subtask", result[0].Title);
        }


    }

}
