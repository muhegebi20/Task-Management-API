using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.Label;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Services
{
    public class LabelServices : ILabelService
    {
        private readonly TaskContext _context;
        public LabelServices(TaskContext context)
        {
            _context = context;
        }
        public async Task<LabelDto> CreateLabel(LabelDto labelDto)
        {
            if (labelDto == null) return null;
            Label label = new() { Name = labelDto.Name };
            await _context.AddAsync(label);
            await _context.SaveChangesAsync();
            return label.ToLabelDto();
        }

        public async Task<bool> DeleteLabel(int labelId)
        {
            var existingLabel = await _context.Labels.FirstOrDefaultAsync(l => l.Id == labelId);
            if (existingLabel == null) return false;
            _context.Remove(existingLabel);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LabelDto> GetLabelById(int labelId)
        {
            var label = await _context.Labels.FirstOrDefaultAsync(l => l.Id == labelId);
            if (label == null) return null;
            return label.ToLabelDto();
        }

        public async Task<List<LabelDto>> GetLabelsAsyc()
        {
            var labels = await _context.Labels.Select(l => l.ToLabelDto()).ToListAsync();
            return labels;
        }

        public async Task<LabelDto> UpdateLabel(int labelId, LabelDto label)
        {
            var existingLabel = await _context.Labels.FirstOrDefaultAsync(l => l.Id == labelId);
            if (existingLabel == null) return null;
            existingLabel.Name = label.Name;
            await _context.SaveChangesAsync();
            return existingLabel.ToLabelDto();
        }
    }
}
