using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.CommonModels
{
    public class BaseEntity
    {

        [Key]
        public int Id { get; set; }
        [StringLength(455)]
        public string? CreatedBy { get; set; }
        [StringLength(455)]
        public string? UpdatedBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
