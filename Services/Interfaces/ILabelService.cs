using Task_Management_API.Dtos.Label;

namespace Task_Management_API.Services.Interfaces
{
    public interface ILabelService
    {
        Task<List<LabelDto>> GetLabelsAsyc();
        Task<LabelDto> GetLabelById(int labelId);
        Task<LabelDto> CreateLabel(LabelDto label);
        Task<LabelDto> UpdateLabel(int labelId, LabelDto label);
        Task<bool> DeleteLabel(int labelId);
    }
}
