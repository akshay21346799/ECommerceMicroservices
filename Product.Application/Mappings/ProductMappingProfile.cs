using AutoMapper;
using Product.Application.DTOs;
using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Mappings
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<ProductModel, ProductDto>();

            CreateMap<CreateProductDto, ProductModel>();

            CreateMap<UpdateProductDto, ProductModel>();
        }
    }
}
