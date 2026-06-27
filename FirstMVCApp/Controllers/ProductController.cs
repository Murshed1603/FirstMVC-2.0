using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult List(string category, int id)
        {
            ViewBag.Category = category; // ViewBag is used to send data from a Controller to a View
            ViewBag.Id = id;
            return View();
        }
    }
}
