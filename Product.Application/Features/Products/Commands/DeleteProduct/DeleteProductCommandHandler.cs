using MediatR;
using Product.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Features.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductService _service;

        public DeleteProductCommandHandler(IProductService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DeleteProductCommand request,CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return true;
        }
    }
}
