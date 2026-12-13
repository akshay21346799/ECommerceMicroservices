using MediatR;
using Product.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Queries.GetAllProducts
{

    public record GetAllProductsQuery() : IRequest<List<ProductDto>>;
}
