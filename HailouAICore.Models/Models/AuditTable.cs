using System.ComponentModel.DataAnnotations;

namespace HailouAICore.Models.Models
{
    public class AuditTable
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string TableName { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDeleted { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string PrimaryKeyValue { get; set; }
        public string ColumnName { get; set; }
        public string UserName { get; set; }
    }
}
