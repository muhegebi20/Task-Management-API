using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.Label;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Controllers
{
    [Route("api/labels")]
    [ApiController]
    public class LabelsController : ControllerBase
    {
        private readonly ILabelService _labelService;
        public LabelsController(ILabelService labelService)
        {
            _labelService = labelService;
        }

        [HttpGet]
        [Authorize()]
        public async Task<IActionResult> GetLabels()
        {
            var labels = await _labelService.GetLabelsAsyc();
            return Ok(labels);
        }

        [HttpGet("{labelId}")]
        [Authorize()]
        public async Task<IActionResult> GetLabelById([FromRoute] int labelId)
        {
            var label = await _labelService.GetLabelById(labelId) ;
            if (label == null) return NotFound("Label not found");
            return Ok(label);
        }

        [HttpPost]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> CreateLabel([FromBody] LabelDto newLabel)
        {
            var label = await _labelService.CreateLabel(newLabel);
            return CreatedAtAction(nameof(GetLabelById), new { labelId = label.Id }, newLabel);
        }

        [HttpPut("{labelId}")]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> UpdateLabel([FromRoute] int labelId, [FromBody] LabelDto labelDto)
        {
            var existingLabel = await _labelService.UpdateLabel(labelId, labelDto);
            if (existingLabel == null) return NotFound("No label found to update");
            return Ok(existingLabel);
        }

        [HttpDelete("{labelId}")]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> DeleteLabel([FromRoute] int labelId)
        {
            var existingLabel = await _labelService.DeleteLabel(labelId);
            if (!existingLabel) return NotFound("No label found to delete");
            return NoContent();
        }
    }
}
