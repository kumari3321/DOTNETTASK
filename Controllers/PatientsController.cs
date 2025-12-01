
using DotNetTask.Models;
using DotNetTask.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNetTask.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   
    public class PatientsController : ControllerBase
    {     
            private readonly IPatientService _service;

            public PatientsController(IPatientService service)
            {
                _service = service;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var patients = await _service.GetAllAsync();
                return Ok(patients);
            }
            [HttpGet("{id:int}")]
            public async Task<IActionResult> GetById(int id)
            {
                var patient = await _service.GetByIdAsync(id);
                if (patient == null) return NotFound();
                return Ok(patient);
            }
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] Patient patient)
            {
                var created = await _service.CreateAsync(patient);
                return Ok(created);
            }

            [HttpPut("{id:int}")]
            public async Task<IActionResult> Update(int id, [FromBody] Patient patient)
            {
                var updated = await _service.UpdateAsync(id, patient);
                if (updated == null) return NotFound();
                return Ok(updated);
            }
        }
    }
   
