using MediatR;
using Order.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Commands.DeleteOrder
{
    public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, bool>
    {
        private readonly IOrderService _service;

        public DeleteOrderCommandHandler(IOrderService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DeleteOrderCommand request,CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
            return true;
        }
    }
}
