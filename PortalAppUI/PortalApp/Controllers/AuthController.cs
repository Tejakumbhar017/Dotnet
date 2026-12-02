using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;
using PortalApp.Repositories;
using PortalApp.Services;
using System.Threading.Tasks;


namespace PortalApp.Controllers;

public class AuthController : Controller
{
    private IRegisterServices _services;

    public AuthController(IRegisterServices svc)
    {
        _services=svc;
    }


    //Action Methods
    [HttpGet]
    public IActionResult Login()
    {
        return  View();
    }
    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if(model.Username=="tejaswini" && model.Password == "12345")
        {
            return RedirectToAction("Index","Dashboard");
        }
        
        ViewBag.Message = "Invalid username or password";
        return View();
    }

    public async Task<IActionResult> Register()
    {
        return   View();
    }
    [HttpPost]
    public async Task<IActionResult> Register(Register model)
    {
        bool isRegister = await _services.CreateAsync(model,CancellationToken.None);
        if(isRegister)
        {
            return RedirectToAction("Login");
        }

         ViewBag.Message = "Check your Username and Password";
         return View();
    }


    public IActionResult Logout()
    {
        return this.RedirectToAction("Login");
    }

}
