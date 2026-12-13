using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Commands.CreateProduct
{
    public record CreateProductCommand(string Name,decimal Price,int Stock) : IRequest<bool>;
}
