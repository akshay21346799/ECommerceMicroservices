using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(int Id) : IRequest<bool>;
}
