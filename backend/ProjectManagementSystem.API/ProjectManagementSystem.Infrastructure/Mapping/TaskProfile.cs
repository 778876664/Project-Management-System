using AutoMapper;
using ProjectManagementSystem.Application.DTOs.ProjectManagement;

public class TaskProfile : Profile
{
    public TaskProfile()
    {


        CreateMap<Taske, TaskDTO>()
    .ForMember(dest => dest.ProjectName,
        opt => opt.MapFrom(src => src.Project.Name))

    .ForMember(dest => dest.Status,
        opt => opt.MapFrom(src => src.StatusNavigation.Name))

    .ForMember(dest => dest.Priority,
        opt => opt.MapFrom(src => src.PriorityNavigation.Name));

        //CreateMap<Taske, TaskDTO>().ReverseMap();


        CreateMap<TaskCreateDTO, Taske>();

        CreateMap<TaskUpdateDTO, Taske>().ReverseMap();
    }
}