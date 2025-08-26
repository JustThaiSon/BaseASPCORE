namespace HailouAICore.Models.Models
{
    public class AdminProfile
    {
        public long AdminID { get; set; }
        public string? UserName { get; set; }
        public string? DisplayName { get; set; }
        public string? Password { get; set; }
        public bool Status { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}