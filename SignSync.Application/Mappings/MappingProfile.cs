using AutoMapper;
using SignSync.Application.DTOs;
using SignSync.Domain.Entities;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();

        CreateMap<Company, CompanyDto>().ReverseMap();

        CreateMap<Template, TemplateDto>().ReverseMap();
    }
}