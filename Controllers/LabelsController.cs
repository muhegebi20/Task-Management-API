using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.Label;
using Task_Management_API.Mapper;
using Task_Management_API.Models;

namespace Task_Management_API.Controllers
{
    [Route("api/labels")]
    [ApiController]
    public class LabelsController : ControllerBase
    {
        private readonly TaskContext _context;
        public LabelsController(TaskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLabels()
        {
            var labels = await _context.Labels.Select(l=>l.ToLabelDto()).ToListAsync();
            return Ok(labels);
        }

        [HttpGet("{labelId}")]
        public async Task<IActionResult> GetLabelById([FromRoute] int labelId)
        {
            var label = await _context.Labels.FirstOrDefaultAsync(l => l.Id == labelId);
            if (label == null) return NotFound("Label not found");
            return Ok(label.ToLabelDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateLabel([FromBody] LabelDto newLabel)
        {
            if (newLabel == null) return BadRequest("Create Label first");
            Label label = new() { Name = newLabel.Name };
            await _context.AddAsync(label);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLabelById), new { labelId = label.Id }, label.ToLabelDto());
        }

        [HttpPut("{labelId}")]
        public async Task<IActionResult> UpdateLabel([FromRoute] int labelId, [FromBody] Label label)
        {
            var existingLabel = await _context.Labels.FirstOrDefaultAsync(l => l.Id == labelId);
            if (existingLabel == null) return NotFound("No label found to update");
            existingLabel.Name = label.Name;
            await _context.SaveChangesAsync();
            return Ok(existingLabel.ToLabelDto());
        }

        [HttpDelete("{labelId}")]
        public async Task<IActionResult> DeleteLabel([FromRoute] int labelId)
        {
            var existingLabel = await _context.Labels.FirstOrDefaultAsync(l => l.Id == labelId);
            if (existingLabel == null) return NotFound("No label found to delete");
            _context.Remove(existingLabel);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
