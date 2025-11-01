using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Competition.Models;
using Competition.Data;

namespace Competition.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) { _db = db; }


    [HttpGet]
    public IActionResult Index()
    {
        return View(); 
    }


    [HttpPost]
    public async Task<IActionResult> Register(Registrant model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }
        _db.Registrants.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "ثبت‌نام با موفقیت انجام شد";
        return RedirectToAction("Index");
    }
}
