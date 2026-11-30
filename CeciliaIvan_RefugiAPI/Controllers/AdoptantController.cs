using CeciliaIvan_RefugiAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CeciliaIvan_RefugiAPI.Controllers;

[ApiController]
[Route("api/adoptants")]
public class AdoptantController
{
    private readonly AdoptantService _adoptantService;
    
    public AdoptantController(AdoptantService adoptantService)
    {
        _adoptantService = adoptantService;
    }
    [HttpGet("dni")]
    public async Task<IActionResult> GetAnimalsDelsAdoptants(string dni)
    {
        return await _adoptantService.GetAnimalsDelsAdoptants(dni);
    }
}