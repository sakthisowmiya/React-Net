
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
namespace React_.Net.Models
{

    [Table("client")]
    public class Client
    {
        [Key]
        [Column ("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("clientname")]
        public string ClientName { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [MaxLength(255)]
        [Column("model")]
        public string Model { get; set; }

        [Column("filepath")]
        public string FilePath { get; set; }

        [MaxLength(100)]
        [Column("workflowtype")]
        public string WorkflowType { get; set; }

        [Column("retentionperiod")]
        public int? RetentionPeriod { get; set; }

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
