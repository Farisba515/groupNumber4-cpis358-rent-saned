using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentSaned.Data;
using RentSaned.Models;

namespace RentSaned.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    public IActionResult SetCookies(string cookieName, string cookieValue)
    {
        CookieOptions options = new CookieOptions {
            Expires = DateTime.Now.AddDays(15), 
            HttpOnly = true,                    
            Secure = true,                      
            SameSite = SameSiteMode.Strict     
        };
        Response.Cookies.Append(cookieName, cookieValue, options);
        return Ok("Cookies has been set.");
    }

    
    public IActionResult SetSession(string key, string value)
    {
        
        HttpContext.Session.SetString(key, value);
        return RedirectToAction("Index");
    }

    
    public IActionResult Index()
    {
        
        if (HttpContext.Session.GetString("id") == null)
        {
            SetSession("id", Guid.NewGuid().ToString());
        }

        
        if (HttpContext.Session.GetString("username") == null)
        {
            SetSession("username", "guest");
            SetCookies("userName", "guest");
        }

        
        SetCookies("browserName", Request.Headers["User-Agent"].ToString());

        return View();
    }

    
    public IActionResult About()
    {
        return View();
    }


    public IActionResult SignUp()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignUp([Bind("fullName,email,phone,password,birthDate,city,district,accountType,notes")] Customer customer)
    {
        if (ModelState.IsValid)
        {
           
            var oldCustomer = await _context.Customer.FirstOrDefaultAsync(m => m.email == customer.email);
            if (oldCustomer != null)
            {
                ViewBag.message = "This email is already registered. Please log in.";
                return View();
            }

            _context.Add(customer);
            await _context.SaveChangesAsync();

           
            SetSession("username", customer.fullName);
            SetSession("email", customer.email);
            SetCookies("userName", customer.fullName);

            return RedirectToAction("Index", "Account");
        }
        ViewBag.message = "Please fill in all the required fields.";
        return View();
    }


    public IActionResult Login()
    {
        
        var cookies = Request.Cookies;
        foreach (var c in cookies)
        {
            if (c.Key == "userName" && c.Value != "guest")
            {
                ViewBag.lastUser = "Last time you logged in as: " + c.Value;
            }
        }
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        var customer = await _context.Customer.FirstOrDefaultAsync(m => m.email == email && m.password == password);
        if (customer == null)
        {
            ViewBag.message = "Wrong email or password. Please try again.";
            return View();
        }

        SetSession("username", customer.fullName);
        SetSession("email", customer.email);
        SetCookies("userName", customer.fullName);

        return RedirectToAction("Index", "Account");
    }

   
    public IActionResult Logout()
    {
        SetSession("username", "guest");
        SetSession("email", "");
        SetCookies("userName", "guest");
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
    }
}
