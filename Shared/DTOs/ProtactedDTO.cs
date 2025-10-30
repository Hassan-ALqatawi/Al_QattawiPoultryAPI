using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class ProtactedDTO : ICloneable
    {
        
        public int ID { get; set; }
        [Required(ErrorMessage = "ادخل الاسم")]
        [MaxLength(250, ErrorMessage = "اكبر عدد يمكن ادخله 50 حرف")]
        public string Name { get; set; }
        public string? Descriptionn { get; set; }
        public string? Image { get; set; }
        public decimal? Price { get; set; }
        [Required(ErrorMessage = "اختر الفئة")]
        [Range(1, double.MaxValue, ErrorMessage = "الفئة يجب ان تكون اكبر من 1")]
        public int ServiceId { get; set; }

        public object Clone()
        {
            return MemberwiseClone();
        }

    }




    //public class ProtactedDTO : ICloneable
    //{
    //    public int ID { get; set; }

    //    [Required(ErrorMessage = "Name is required")]
    //    public string Name { get; set; }

    //    [Required(ErrorMessage = "Description is required")]
    //    public string Description { get; set; }

    //    [Required(ErrorMessage = "Price is required")]
    //    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    //    public decimal Price { get; set; }

    //    public string? ImageUrl { get; set; }
    //    [Required(ErrorMessage = "Service ID is required")]
    //    public int ServiceId { get; set; }
    //    public object Clone()
    //    {
    //        return MemberwiseClone();
    //    }
    //}
}