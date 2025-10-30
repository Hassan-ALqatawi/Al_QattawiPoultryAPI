using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class ServiceDTO : ICloneable
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "ادخل الاسم الخدمة")]
        [MaxLength(50, ErrorMessage = "اكبر عدد يمكن ادخله 50 حرف")]
        public string Title { get; set; }

        [Required(ErrorMessage = "ادخل وصف الخدمة")]
        [MaxLength(250, ErrorMessage = "اكبر عدد يمكن ادخله250  حرف")]
        public string Descriptionn { get; set; }
        [Required(ErrorMessage = "اختر صورة")]
        [MaxLength(250, ErrorMessage = "اكبر عدد يمكن ادخله 250 حرف")]
        public string Image { get; set; }
        public object Clone()
        {
            return MemberwiseClone();
        }
    }
   
}
