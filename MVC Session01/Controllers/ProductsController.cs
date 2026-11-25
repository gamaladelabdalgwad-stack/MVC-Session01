using Microsoft.AspNetCore.Mvc;
using MVC_Session01.Models;

namespace MVC_Session01.Controllers
{
    public class ProductsController : Controller
    {

        //Base URL  /Products/GetProductById
        public Product GetProductById()
        {

            return new Product {Id=1,Name="laptop",Price=30 };
        }
        //Base URL  /Products/GetAllProducts
        public List<Product> GetAllProducts()
        {
            return new List<Product>() { 
            new Product { Id = 1, Name = "laptop", Price = 30 }, 
            new Product { Id = 2, Name = "laptop", Price = 30 }, 
            new Product { Id = 3, Name = "laptop", Price = 30 }, 
            new Product { Id = 4, Name = "laptop", Price = 30 }, 
            new Product { Id = 5, Name = "laptop", Price = 30 }, 
            new Product { Id = 6, Name = "laptop", Price = 30 }, 
            new Product { Id = 7, Name = "laptop", Price = 30 } };

        }

        //Base URL  /Products/Index
        public ViewResult Index()
        {
            return View();
        }


        //Base URL  /Products/DownloadFile
        public FileContentResult DownloadFile()
        {
            var Byte = System.IO.File.ReadAllBytes("WWWroot/files/Note.txt");
            return new FileContentResult(Byte,"Application/txt");
        }

        //Base URL  /Products/GoGoogle
        public RedirectResult GoGoogle()
        {
            return  Redirect("HTTPS://WWW.Google.Com");
        }


        public RedirectToActionResult RedirectToGoogle()
        {
            return  RedirectToAction("GoGoogle","Products",null);
        }

    }
}
