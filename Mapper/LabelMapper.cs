using Task_Management_API.Dtos.Label;
using Task_Management_API.Models;

namespace Task_Management_API.Mapper
{
    public static class LabelMapper
    {
        public static LabelDto ToLabelDto(this Label label)
        {
            return new LabelDto(label.Id, label.Name);
        }
    }
}
