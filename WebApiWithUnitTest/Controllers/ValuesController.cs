using Microsoft.AspNetCore.Mvc;
using WebApiWithUnitTest.Models;
using WebApiWithUnitTest.Services;

namespace WebApiWithUnitTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly IValuesService _service;

        public ValuesController(IValuesService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ValueModel>>> Get()
        {
            var values = await _service.GetAllAsync();
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ValueModel>> Get(Guid id)
        {
            var value = await _service.GetByIdAsync(id);
            if (value == null)
                return NotFound();
            return Ok(value);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ValueModel model)
        {
            var id = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(Get), new { id = id }, null);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(Guid id, [FromBody] ValueModel model)
        {
            var updated = await _service.UpdateAsync(id, model);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
