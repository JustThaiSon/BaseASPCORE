using System.ComponentModel.DataAnnotations;

namespace BaseCore.Models.Models
{
    public class MessageCommon
    {
        [Key]
        public long ResponseCode { get; set; }
        public string? Content_VI { get; set; }
        public string? Content_EN { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
