//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace React_.Net.Models
//{
//    public class Document
//    {
//    }
//}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace React_.Net.Models
{
    [Table("document")]
    public class Document
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("clientid")]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("documentname")]
        public string DocumentName { get; set; }

        [Column("folderid")]
        public int? FolderId { get; set; }

        [Column("filecontent")]
        public byte[] FileContent { get; set; }

        [Column("filesize")]
        public long? FileSize { get; set; }

        [Column("contenttype")]
        [MaxLength(100)]
        public string ContentType { get; set; }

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