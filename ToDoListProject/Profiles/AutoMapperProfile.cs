using AutoMapper;
using ToDoListProject.DTO;
using ToDoListProject.Model;

namespace ToDoListProject.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile() 
        {
            CreateMap<AddParentTaskDTO, ToDoList>();
            CreateMap<AddSubTaskDTO, ToDoList>();
            CreateMap<GetSubTaskDTO, ToDoList>();
            CreateMap<GetTaskDTO, ToDoList>();
            CreateMap<MarkTaskAsCompleteDTO, ToDoList>();
            CreateMap<UpdateParentTaskDTO, ToDoList>();
            CreateMap<UpdateSubtaskDTO, ToDoList>();
            CreateMap<ToDoList, AddParentTaskDTO>();
            CreateMap<ToDoList, AddSubTaskDTO>();
            CreateMap<ToDoList, GetSubTaskDTO>();
            CreateMap<ToDoList, GetTaskDTO>();
            CreateMap<ToDoList, MarkTaskAsCompleteDTO>();
            CreateMap<ToDoList, UpdateParentTaskDTO>();
            CreateMap<ToDoList, UpdateSubtaskDTO>();
        }
    }
}
