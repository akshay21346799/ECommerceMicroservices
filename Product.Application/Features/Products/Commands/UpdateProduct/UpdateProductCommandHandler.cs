using MediatR;
using Product.Application.DTOs;
using Product.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IProductService _service;

        public UpdateProductCommandHandler(IProductService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(UpdateProductCommand request,CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id,
                new UpdateProductDto
                {
                    Name = request.Name,
                    Price = request.Price,
                    Stock = request.Stock
                });

            return true;
        }
    }
}
