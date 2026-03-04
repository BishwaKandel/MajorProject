using crs.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(
         List<string> to,
         string subject,
         string htmlBody,
         List<string>? cc = null);

        Task SendCollegeQueryEmailAsync(CollegeQueryDTO dto, string courseName);

    }
}
