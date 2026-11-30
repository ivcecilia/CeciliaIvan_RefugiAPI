using CeciliaIvan_RefugiAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CeciliaIvan_RefugiAPI.Controllers;
[ApiController]
[Route("api/Animals")]

public class AnimalController : ControllerBase
{
    private readonly AnimalService _animalService;
 
    public AnimalController(AnimalService animalService)
    {
        _animalService = animalService;
    }
 
    [HttpGet("{id}")]                                   // GET /api/professors/3
    public async Task<IActionResult> GetAnimal(int id)
    {
        return await _animalService.GetAnimal(id);
    }

}