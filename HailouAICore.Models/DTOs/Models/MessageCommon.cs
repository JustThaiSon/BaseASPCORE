namespace HailouAICore.Models.DTOs.Models
{
    public class MessageCommon
    {
        public long ResponseCode { get; set; }
        public string? Content_VI { get; set; }
        public string? Content_EN { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
