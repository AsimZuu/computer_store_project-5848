using AutoMapper;
using ComputerStore.Application.DTOs.Category;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Category Mappings
        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
    }
}
