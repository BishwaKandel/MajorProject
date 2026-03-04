using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.DTO
{
    public class NearestCollegeDto
    {
        public string Name { get; set; }
        public double DistanceKm { get; set; }
        public string MapUrl { get; set; }
    }

}
