using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ToDoListProject.Model;

namespace ToDoListProject.IntegrationTests.ControllerTests
{
    public class ToDoListControllerTest : IDisposable
    {
        private CustomWebApplicationFactory _factory;
        private HttpClient _client;

        public ToDoListControllerTest()
        {
            _factory = new CustomWebApplicationFactory();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetTasks_ReturnsAllTasks()
        {
            var mockTasks = new ToDoList[]
            {
                new () {Id = 1, Title = "A", IsCompleted = true},
                new () {Id = 2, Title = "A", IsCompleted = false}
            }.AsQueryable();

            _factory._mockRepo
                .Setup(r => r.GetAllAsync())
                .Returns(Task.FromResult(mockTasks.AsEnumerable()));

            var response = await _client.GetAsync("/api/ToDoList");
            
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            
            var data = JsonConvert.DeserializeObject<IEnumerable<ToDoList>>(await response.Content.ReadAsStringAsync());

            //Assert.Collection((data as IEnumerable<ToDoList>)!,
            //    r =>
            //    {
            //        Assert.Equal("A", r.Title);
            //        Assert.True(r.IsCompleted);
            //    },

            //    r =>
            //    {
            //        Assert.Equal("A", r.Title);
            //        Assert.False(r.IsCompleted);
            //    }
            //);
        }

        public void Dispose() 
        { 
            _client.Dispose();
            _factory.Dispose();
        }
    }
}
