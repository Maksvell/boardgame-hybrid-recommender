using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.Interfaces.IOrderServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class CheckoutController(ICheckoutService checkoutService) : BaseApiController
{
    [Authorize]
    [HttpPost("checkout-session")]
    public async Task<IActionResult> CreateCheckoutSession([FromBody] GetOrderDto dto)
    {
        try
        {
            var session = await checkoutService.CreateCheckoutSessionAsync(dto);
            return Ok(new { url = session.Url });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}