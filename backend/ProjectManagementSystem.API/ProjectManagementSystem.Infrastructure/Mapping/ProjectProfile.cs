using AutoMapper;
using ProjectManagementSystem.Application.DTOs.ProjectManagement;

public class ProjectProfile : Profile
{
    public ProjectProfile()
    {

        CreateMap<Project, ProjectDTO>()
    .ForMember(dest => dest.TasksCount,
        opt => opt.Ignore()); // نحسبها يدوي


        //CreateMap<Project, ProjectDTO>().ReverseMap();


        CreateMap<ProjectDTO.ProjectCreateDTO, Project>();


        CreateMap<ProjectDTO.ProjectUpdateDTO, Project>();
    }
}