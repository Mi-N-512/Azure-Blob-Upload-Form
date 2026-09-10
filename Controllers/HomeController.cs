using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebToBlob.Models;
using WebToBlob.Services;

namespace WebToBlob.Controllers
{
    public class HomeController : Controller
    {
        private readonly Azure_Blob_Service _azureBlobService;

        public HomeController(Azure_Blob_Service azureBlobService)
        {
            _azureBlobService = azureBlobService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var result = await _azureBlobService.UploadFileAsync(file, "Projectcontainertest");
                ViewBag.Message = "Upload successfully";
            }
            return View();
        }
    }
}