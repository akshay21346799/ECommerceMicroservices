using MediatR;
using Product.Application.DTOs;
using Product.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery,ProductDto?>
    {
        private readonly IProductService _service;

        public GetProductByIdQueryHandler(IProductService service)
        {
            _service = service;
        }

        public async Task<ProductDto?> Handle(GetProductByIdQuery request,CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
