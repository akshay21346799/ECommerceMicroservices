using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(int Id,string Name,decimal Price,int Stock) : IRequest<bool>;
}
