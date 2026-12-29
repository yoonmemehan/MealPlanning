using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Domain.Food;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Food;

namespace SmartCateenManagement.Api.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class FoodController : ControllerBase
{
    private readonly IFoodService _foodService;

    public FoodController(IFoodService foodService)
    {
        _foodService = foodService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFoodRequest request)
    {
        var result = await _foodService.CreateFoodAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] string? category = null, [FromQuery] bool? isActive = null)
    {
        var result = await _foodService.GetFoodsAsync(category, isActive);
        return Ok(result);
    }

    [HttpGet("{foodId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int foodId)
    {
        var result = await _foodService.GetFoodByIdAsync(foodId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPut("{foodId:int}")]
    public async Task<IActionResult> Update(int foodId, [FromBody] UpdateFoodRequest request)
    {
        var result = await _foodService.UpdateFoodAsync(foodId, request);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPatch("{foodId:int}/status")]
    public async Task<IActionResult> SetStatus(int foodId, [FromBody] ToggleFoodStatusRequest request)
    {
        var result = await _foodService.SetFoodStatusAsync(foodId, request.IsActive);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
