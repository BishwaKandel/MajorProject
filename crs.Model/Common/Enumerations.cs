using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.Common
{
   public enum CollegeType
    {
        Government = 0,
        Private = 1,
        Community,
        Technical,
        Vocational,
        Others=99
    }
    public enum FileType
    {
        Logo=1,
        Brochure,
        Prospectus,
        Images,
        Others= 99
    }
}
