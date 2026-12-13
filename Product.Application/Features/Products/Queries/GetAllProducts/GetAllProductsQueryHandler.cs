using MediatR;
using Product.Application.DTOs;
using Product.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Queries.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery,List<ProductDto>>
    {
        private readonly IProductService _service;

        public GetAllProductsQueryHandler(IProductService service)
        {
            _service = service;
        }

        public async Task<List<ProductDto>> Handle(GetAllProductsQuery request,CancellationToken cancellationToken)
        {
            return await _service.GetAllAsync();
        }
    }
}
