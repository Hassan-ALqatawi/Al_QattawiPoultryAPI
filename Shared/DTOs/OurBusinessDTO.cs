using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
   public class OurBusinessDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(500)]
        public string Path { get; set; }
    }
}
