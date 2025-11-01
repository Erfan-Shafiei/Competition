using Microsoft.AspNetCore.Mvc;
using System.Linq;
using ClosedXML.Excel;
using System.IO;
using Competition.Data;
namespace Competition.Controllers;


public class AdminController : Controller
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) { _db = db; }


    [HttpGet]
    public IActionResult Login()
    {
        return View(); 
    }


    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        // اعتبارسنجی ساده — طبق خواسته شما
        if (username == "Erfan" && password == "Erfan2010")
        {
            // برای سادگی از سشن استفاده می‌کنیم
            HttpContext.Session.SetString("IsAdmin", "true");
            return RedirectToAction("Dashboard");
        }
        TempData["Error"] = "یوزرنیم یا پسورد اشتباه است";
        return RedirectToAction("Login");
    }


    [HttpGet]
    public IActionResult Dashboard()
    {
        var isAdmin = HttpContext.Session.GetString("IsAdmin");
        if (isAdmin != "true") return RedirectToAction("Login");


        var list = _db.Registrants.ToList();
        return View(list); 
    }


    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("IsAdmin");
        return RedirectToAction("Login");
    }


    [HttpGet]
    public IActionResult ExportExcel()
    {
        var list = _db.Registrants.ToList();


        using (var wb = new XLWorkbook())
        {
            var ws = wb.Worksheets.Add("Registrants");
            ws.Cell(1, 1).Value = "Id";
            ws.Cell(1, 2).Value = "نام";
            ws.Cell(1, 3).Value = "نام خانوادگی";
            ws.Cell(1, 4).Value = "کد ملی";
            ws.Cell(1, 5).Value = "شماره موبایل";


            int row = 2;
            foreach (var r in list)
            {
                ws.Cell(row, 1).Value = r.Id;
                ws.Cell(row, 2).Value = r.FirstName;
                ws.Cell(row, 3).Value = r.LastName;
                ws.Cell(row, 4).Value = r.NationalCode;
                ws.Cell(row, 5).Value = r.Phone;
                row++;
            }


            using (var ms = new MemoryStream())
            {
                wb.SaveAs(ms);
                ms.Seek(0, SeekOrigin.Begin);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "registrants.xlsx");
            }
        }
    }
}