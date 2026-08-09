using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseCore.Models.Models;

[Table("AdminProfile")]
public class AdminProfile
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long AdminID { get; set; }

    [Required, MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? DisplayName { get; set; }

    [Required, MaxLength(500)]
    public string Password { get; set; } = string.Empty;

    public bool Status { get; set; }
    public DateTime? LastLoginTime { get; set; }
    public DateTime CreatedTime { get; set; }
}
