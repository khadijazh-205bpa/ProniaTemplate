using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaTemplate.DAL.Contexts;
using ProniaTemplate.Models;
using ProniaTemplate.ViewModels;

namespace ProniaTemplate.Controllers;
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        //List<Product> product = new List<Product>
        //{
        //    new Product
        //    {

        //    }
        //};

        //List<Category> catogories = new List<Category>
        //{
        //    new Category
        //    {

        //    }
        //};

        //List<Sliders> sliders = _db.Sliders.ToList();
        //List<Product> products = _db.Products
        //    .Include(p => p.Images)
        //    .ToList();


        //HomeVM vm = new HomeVM()
        //{
        //    Products = products,
        //    Sliders = sliders
        //};
        return View();
    }
    public IActionResult Details(int Id)
    {


        //Product SingleProduct = _db.Products

        //    .FirstOrDefault(p => p.Id == Id);

        return View();
    }
}

