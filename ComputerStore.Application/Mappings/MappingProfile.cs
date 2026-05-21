using AutoMapper;
using ComputerStore.Application.DTOs.Category;
using ComputerStore.Application.DTOs.Product;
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

        // Product Mappings
        CreateMap<Product, ProductDto>().ReverseMap();
        
        // We ignore Categories here because we will map the IDs manually in the Service
        CreateMap<CreateProductDto, Product>()
            .ForMember(dest => dest.Categories, opt => opt.Ignore());
            
        CreateMap<UpdateProductDto, Product>()
            .ForMember(dest => dest.Categories, opt => opt.Ignore());
    }
}
