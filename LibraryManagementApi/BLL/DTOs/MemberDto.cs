using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class MemberDto
    {
        [MaxLength(100)]
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
