using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EcommerceMVC.Data; // 👈 تأكد إن ده اسم مسار الـ Data عندك
using EcommerceMVC.Models;
using System.IO;

namespace EcommerceMVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        // بنسحب الـ DbContext وبنسحب الـ Environment عشان نقدر نوصل لفولدر الـ wwwroot ونحفظ الصور فيه
        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1️⃣ صفحة عرض كل المنتجات (Index)
        public async Task<IActionResult> Index()
        {
            // بنعمل Include للـ Category عشان اسم القسم يظهر جنب المنتج
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        // 2️⃣ صفحة إضافة منتج جديد (GET: Product/Create) - دي اللي بتعرض الـ View اللي إنت بعتهالي
        public IActionResult Create()
        {
            // بنجيب قائمة الأقسام عشان الـ Dropdown List يقرأها
            ViewBag.CategoryList = _context.Categories.ToList();
            return View();
        }

        // 3️⃣ استقبال بيانات الفورم وحفظ المنتج والصورة (POST: Product/Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                // 📂 الجزء الخاص برفع وحفظ الصورة جوة الـ wwwroot/images
                if (imageFile != null && imageFile.Length > 0)
                {
                    // تحديد مسار فولدر الحفظ
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                    // تأكيد إن الفولدر موجود، ولو مش موجود هينشئه أوتوماتيك
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // توليد اسم فريد للصورة عشان الصور ما تدخلش في بعضها (مثال: guid_filename.jpg)
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // حفظ الصورة على السيرفر محلياً
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    // حفظ مسار الصورة جوة خاصية الـ ImagUrl في الموديل
                    product.ImagUrl = "/images/" + uniqueFileName;
                }

                // حفظ بيانات المنتج كاملة في الداتابيز
                _context.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // لو الـ Validation فيه مشكلة، بنرجع الأقسام تاني عشان الصفحة ما تضربش
            ViewBag.CategoryList = _context.Categories.ToList();
            return View(product);
        }
    }
}