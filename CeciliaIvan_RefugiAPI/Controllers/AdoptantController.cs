using CeciliaIvan_RefugiAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CeciliaIvan_RefugiAPI.Controllers;

[ApiController]
[Route("api/adoptants")]
public class AdoptantController
{
    private readonly AdoptantService _adoptantService;
    
    [HttpGet("")]
    public async Task<IActionResult> GetTots()
    {
        return await _adoptantService.GetTots();
    }
    
    public AdoptantController(AdoptantService adoptantService)
    {
        _adoptantService = adoptantService;
    }
    [HttpGet("dni")]
    public async Task<IActionResult> GetAnimalsDelsAdoptants(string dni)
    {
        return await _adoptantService.GetAnimalsDelsAdoptants(dni);
    }
    [HttpPut("/api/adoptants/{dni}/adopta/{codiXip}")]           // PUT /api/professors/4/mentor/1
    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        return await _adoptantService.Adoptar( dni, codiXip);
    }

}