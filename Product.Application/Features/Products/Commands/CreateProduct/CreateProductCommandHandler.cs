using MediatR;
using Product.Application.DTOs;
using Product.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, bool>
    {
        private readonly IProductService _service;

        public CreateProductCommandHandler(IProductService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(CreateProductCommand request,CancellationToken cancellationToken)
        {
            await _service.CreateAsync(
                new CreateProductDto
                {
                    Name = request.Name,
                    Price = request.Price,
                    Stock = request.Stock
                });

            return true;
        }
    }
}
