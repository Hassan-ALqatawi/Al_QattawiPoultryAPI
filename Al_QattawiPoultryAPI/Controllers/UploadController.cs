using Al_QattawiPoultryAPI.Data;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/Upload")]
    [ApiController]
    public class UploadController : ControllerBase
    {


        private readonly AppDbContext _context;
        public UploadController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {



            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var fileName = Guid.NewGuid().ToString() + ".webp";
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);

            using var stream = file.OpenReadStream();
            using var image = await SixLabors.ImageSharp.Image.LoadAsync(stream);

            // التعديل 1: الحفاظ على نسبة العرض إلى الارتفاع
            var resizeOptions = new ResizeOptions
            {
                //Size = new Size(1200, 450), // زيادة الأبعاد
                Size = new Size(900, 450),
                /*  Mode = ResizeMode.Max,*/ // الحفاظ على النسبة
                Sampler = KnownResamplers.Lanczos3 // أفضل خوارزمية إعادة عينة
            };

            image.Mutate(x => x.Resize(resizeOptions));

            // التعديل 2: تحسين إعدادات التشفير
            var encoder = new SixLabors.ImageSharp.Formats.Webp.WebpEncoder
            {
                Quality = 90, // زيادة الجودة (0-100)
                Method = WebpEncodingMethod.Level4, // تحسين الضغط
                FileFormat = WebpFileFormatType.Lossy // أو Lossless لجودة أفضل
            };

            using var fileStream = new FileStream(filePath, FileMode.Create);
            await image.SaveAsync(fileStream, encoder);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var fullImageUrl = $"{baseUrl}/images/{fileName}";

            return Ok(fullImageUrl);


        }

        [HttpPost("UploadOurBusiness")]
        public async Task<IActionResult> UploadOurBusiness(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("لم يتم اختيار ملف");

            // ✅ قائمة الامتدادات المسموحة
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mov", ".avi", ".mkv" };

            // استخراج الامتداد
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            // التحقق من الامتداد
            if (!allowedExtensions.Contains(extension))
                return BadRequest("نوع الملف غير مسموح. الامتدادات المسموحة: صور وفيديو فقط.");

            // ✅ مسار الحفظ
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "OurBusiness");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var uniqueFileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(folderPath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileUrl = $"{Request.Scheme}://{Request.Host}/OurBusiness/{uniqueFileName}";
            return Ok(fileUrl);
        }



        [HttpPut("UpdateImage/{id}")]
        public async Task<IActionResult> UpdateImage(IFormFile file, int id)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var product = await _context.Protacteds.FindAsync(id);
            if (product == null)
                return NotFound("Product not found.");

            // حذف الصورة القديمة إن وجدت
            if (!string.IsNullOrEmpty(product.Image))
            {
                var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", Path.GetFileName(product.Image));
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            // إعداد المسار الجديد
            var fileName = Guid.NewGuid().ToString() + ".webp";
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);

            // حفظ الصورة بصيغة WebP وبحجم محدد
            using var stream = file.OpenReadStream();
            using var image = await SixLabors.ImageSharp.Image.LoadAsync(stream);
            image.Mutate(x => x.Resize(412, 300));

            using var fileStream = new FileStream(filePath, FileMode.Create);
            await image.SaveAsync(fileStream, new SixLabors.ImageSharp.Formats.Webp.WebpEncoder());

            // تحديث مسار الصورة في قاعدة البيانات
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var fullImageUrl = $"{baseUrl}/images/{fileName}";


            return Ok(fullImageUrl);
        }


        [HttpPut("UpdateImageByName/{imageName}")]
        public async Task<IActionResult> UpdateImageByName(string imageName, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var safeImageName = Path.GetFileName(imageName);
            if (string.IsNullOrWhiteSpace(safeImageName) || safeImageName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return BadRequest("Invalid image name.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            var oldImagePath = Path.Combine(folderPath, safeImageName);

            if (System.IO.File.Exists(oldImagePath))
                System.IO.File.Delete(oldImagePath);
            else
                return NotFound("Image not found.");

            var fileName = Guid.NewGuid().ToString() + ".webp";
            var newImagePath = Path.Combine(folderPath, fileName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            using var stream = file.OpenReadStream();
            using var image = await SixLabors.ImageSharp.Image.LoadAsync(stream);
            image.Mutate(x => x.Resize(412, 300));

            using var fileStream = new FileStream(newImagePath, FileMode.Create);
            await image.SaveAsync(fileStream, new SixLabors.ImageSharp.Formats.Webp.WebpEncoder());

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var newImageUrl = $"{baseUrl}/images/{fileName}";

            // ✅ الآن يمكنك إرجاع المسار فقط، وتخزينه لاحقًا في أي منتج
            return Ok(newImageUrl);
        }


        [HttpDelete("DeleteImage/{imageName}")]
        public async Task<IActionResult> DeleteImage(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                return BadRequest("Invalid image name.");

            // تأكد من أن الاسم آمن وأنه ليس مسارًا غير صالح
            var safeImageName = Path.GetFileName(imageName);
            if (string.IsNullOrWhiteSpace(safeImageName) || safeImageName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return BadRequest("Invalid image name.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            var imagePath = Path.Combine(folderPath, safeImageName);

            // تحقق مما إذا كانت الصورة موجودة في المجلد
            if (!System.IO.File.Exists(imagePath))
                return NotFound("Image not found.");

            // حذف الصورة من المجلد
            System.IO.File.Delete(imagePath);

            return Ok("Image deleted successfully.");
        }

        [HttpDelete("DeleteOurBusinessConteger/{Name}")]
        public async Task<IActionResult> DeleteOurBusiness(string Name)
        {
            if (string.IsNullOrWhiteSpace(Name))
                return BadRequest("Invalid image name.");

            // تأكد من أن الاسم آمن وأنه ليس مسارًا غير صالح
            var safeImageName = Path.GetFileName(Name);
            if (string.IsNullOrWhiteSpace(safeImageName) || safeImageName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return BadRequest("Invalid image name.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "OurBusiness");
            var imagePath = Path.Combine(folderPath, safeImageName);

            // تحقق مما إذا كانت الصورة موجودة في المجلد
            if (!System.IO.File.Exists(imagePath))
                return NotFound("Image not found.");

            // حذف الصورة من المجلد
            System.IO.File.Delete(imagePath);

            return Ok("Image deleted successfully.");
        }




    }
}
