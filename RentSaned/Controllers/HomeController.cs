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

    // ----- Cookies -----
    public IActionResult SetCookies(string cookieName, string cookieValue)
    {
        CookieOptions options = new CookieOptions {
            Expires = DateTime.Now.AddDays(15), // Cookie expires in 15 days
            HttpOnly = true,                    // Prevent JavaScript access to the cookies
            Secure = true,                      // Use Secure flag (HTTPS)
            SameSite = SameSiteMode.Strict      // Prevent CSRF attacks
        };
        Response.Cookies.Append(cookieName, cookieValue, options);
        return Ok("Cookies has been set.");
    }

    // ----- Sessions -----
    public IActionResult SetSession(string key, string value)
    {
        // Set session value
        HttpContext.Session.SetString(key, value);
        return RedirectToAction("Index");
    }

    // ----- Home page -----
    public IActionResult Index()
    {
        // create a session id (one time for each visit)
        if (HttpContext.Session.GetString("id") == null)
        {
            SetSession("id", Guid.NewGuid().ToString());
        }

        // the user did not log in yet, so save "guest"
        if (HttpContext.Session.GetString("username") == null)
        {
            SetSession("username", "guest");
            SetCookies("userName", "guest");
        }

        // Get the browser type
        SetCookies("browserName", Request.Headers["User-Agent"].ToString());

        return View();
    }

    // ----- About Us page -----
    public IActionResult About()
    {
        return View();
    }

    // ----- Sign Up page -----
    // GET: Home/SignUp
    public IActionResult SignUp()
    {
        return View();
    }

    // POST: Home/SignUp
    // receive the data from the Sign Up form and save it in the database
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignUp([Bind("fullName,email,phone,password,birthDate,city,district,accountType,notes")] Customer customer)
    {
        if (ModelState.IsValid)
        {
            // check if the email is already registered
            var oldCustomer = await _context.Customer.FirstOrDefaultAsync(m => m.email == customer.email);
            if (oldCustomer != null)
            {
                ViewBag.message = "This email is already registered. Please log in.";
                return View();
            }

            _context.Add(customer);
            await _context.SaveChangesAsync();

            // the new customer is logged in now
            SetSession("username", customer.fullName);
            SetSession("email", customer.email);
            SetCookies("userName", customer.fullName);

            return RedirectToAction("Index", "Account");
        }
        ViewBag.message = "Please fill in all the required fields.";
        return View();
    }

    // ----- Login page -----
    // GET: Home/Login
    public IActionResult Login()
    {
        // read the cookies to show the last user name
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

    // POST: Home/Login
    // receive the email and the password from the Login form and search for them in the database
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

    // ----- Logout -----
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
