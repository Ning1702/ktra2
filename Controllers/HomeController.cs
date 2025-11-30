using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VuDucAnNinh_231230859.Models;

namespace VuDucAnNinh_231230859.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly QlhangHoaContext _db = new QlhangHoaContext();

        public HomeController(QlhangHoaContext _context,ILogger<HomeController> logger)
        {
            _db= _context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public JsonResult VdanLoadLoaiHang()
        {
            var LoaiHang = _db.LoaiHangs.ToList();
            return Json(LoaiHang);
        }

        public JsonResult VdanHangHoaByLoai()
        {
            var hangHoas = _db.HangHoas.Where(x=>x.Gia>100).ToList();
            return Json(hangHoas);
        }
    }
}
