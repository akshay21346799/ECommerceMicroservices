using MediatR;
using Product.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;
}
