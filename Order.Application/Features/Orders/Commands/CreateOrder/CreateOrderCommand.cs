using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Commands.CreateOrder
{
    public record CreateOrderCommand(int ProductId,int Quantity,decimal TotalAmount) : IRequest<bool>;
}
