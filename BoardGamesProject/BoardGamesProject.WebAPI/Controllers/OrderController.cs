using BoardGamesProject.WebAPI.Extensions;
using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.Extensions;
using BusinessLogicLayer.Interfaces.IOrderServices;
using DataAccessLayer.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

[Authorize]
public class OrderController(IOrderService orderService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetOrdersForUser([FromQuery] PaginationParams paginationParams)
    {
        var orders = await orderService.GetPaginatedOrdersAsync(User.GetUserId(), paginationParams);

        Response.AddPaginationHeader(orders);

        return Ok(orders);
    }

    [Authorize(Policy = "RequireWorkerRole")]
    [HttpGet("moderation")]
    public async Task<IActionResult> GetOrders([FromQuery] PaginationParams paginationParams)
    {
        var orders = await orderService.GetPaginatedItemsAsync(paginationParams);

        Response.AddPaginationHeader(orders);

        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderForUser(int id)
    {
        var order = await orderService.GetItemByIdAsync(id, User.GetUserId());

        return Ok(order);
    }

    [Authorize(Policy = "RequireWorkerRole")]
    [HttpGet("moderation/{id:int}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await orderService.GetItemByIdAsync(id);

        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> AddOrder(SetOrderDto orderDto)
    {
        await orderService.AddOrderForUserAsync(orderDto, User.GetUserId());

        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        await orderService.DeleteOrderByIdAsync(id, User.GetUserId());

        return Ok();
    }

    [Authorize(Policy = "RequireWorkerRole")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateOrderStatus(int id, UpdateOrderStatusDto dto)
    {
        await orderService.UpdateOrderStatusByIdAsync(id, dto);

        return Ok();
    }

    [HttpGet("receipt/{orderId:int}")]
    public async Task<IActionResult> GetOrderReceipt(int orderId)
    {
        var receipt = await orderService.GenerateReceipt(orderId);

        return File(receipt, "application/pdf", "receipt.pdf");
    }

    [HttpGet("receipt/{orderId:int}/email")]
    public async Task<IActionResult> GetOrderReceiptEmail(int orderId)
    {
        await orderService.SendOrderReceiptEmail(orderId);

        return Ok();
    }
}