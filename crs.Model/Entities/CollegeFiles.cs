using crs.Model.Common;
using crs.Model.CommonModels;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.Entities
{
    public class CollegeFiles : BaseEntity
    {
        public string? FileName { get; set; }
        public string FilePath { get; set; } = null!;
        public FileType Type { get; set; }

        [ForeignKey("College")]
        public int CollegeId { get; set; } // FK to College
        public College? College { get; set; }
    }
}
