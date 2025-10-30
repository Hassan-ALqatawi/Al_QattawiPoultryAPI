using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class ContactDTO : ICloneable
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "ادخل العنوان")]
        [MaxLength(250, ErrorMessage = "اكبر عدد يمكن ادخله 250 حرف")]
        public string Address { get; set; }

        [Required(ErrorMessage = "ادخل رقم التلفون")]
        [MaxLength(13, ErrorMessage = "اكبر عدد يمكن ادخله 13 رقم")]
        public string PhoneNamber { get; set; }

        [Required(ErrorMessage = "ادخل ربط الفيسبوك")]
        [MaxLength(250, ErrorMessage = "اكبر عدد يمكن ادخله 250 حرف")]
        public string Facebook { get; set; }

        [Required(ErrorMessage = "ادخل رقم الوتساب")]
        [MaxLength(13, ErrorMessage = "اكبر عدد يمكن ادخله 13 رقم")]
        public string WhatsApp { get; set; }
        public object Clone()
        {
            return MemberwiseClone();
        }
    }
  
}
