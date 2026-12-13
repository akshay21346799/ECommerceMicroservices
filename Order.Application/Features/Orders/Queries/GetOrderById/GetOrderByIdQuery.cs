using MediatR;
using Order.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Queries.GetOrderById
{
    public record GetOrderByIdQuery(int Id) : IRequest<OrderDto?>;
}
