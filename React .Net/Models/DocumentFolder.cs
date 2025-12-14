using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace React_.Net.Models
{
    [Table("documentfolder")]
    public class DocumentFolder
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("clientid")]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("foldername")]
        public string FolderName { get; set; }

        [Column("parentfolderid")]
        public int? ParentFolderId { get; set; }

        [Column("createdon")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Column("createdby")]
        public string CreatedBy { get; set; } = "System";

        [Column("modifiedon")]
        public DateTime ModifiedOn { get; set; } = DateTime.UtcNow;

        [Column("modifiedby")]
        public string ModifiedBy { get; set; } = "System";
    }
}