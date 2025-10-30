using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class SliderDTO : ICloneable
    {
        public int ID { get; set; }

        [Required(ErrorMessage = " ادخل عنوان الصفحة")]
        [MaxLength(100, ErrorMessage = "اكبر عدد يمكن ادخله 100 حرف")]
        public string Title { get; set; }

        [Required(ErrorMessage = "ادخل وصف الصفحة")]
        [MaxLength(500, ErrorMessage = "اكبر عدد يمكن ادخله 500 حرف")]
        public string Descriptionn { get; set; }

        [Required(ErrorMessage = "اختر صورة")]
        [MaxLength(250, ErrorMessage = "اكبر عدد يمكن ادخله 250 حرف")]
        public string Image { get; set; }

        [Required(ErrorMessage = "اختر اسم الصفحة")]
        [Range(1, double.MaxValue, ErrorMessage = "يجب ان يكون من القائمة")]
        public int Kind { get; set; }
        public object Clone()
        {
            return MemberwiseClone();
        }
    }
   
}
