using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Commands.UpdateOrder
{
    public record UpdateOrderCommand(int Id,int ProductId,int Quantity,decimal TotalAmount) : IRequest<bool>;
}
