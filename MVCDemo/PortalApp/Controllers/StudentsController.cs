using System.Data.Common;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;

namespace PortalApp.Controllers;

public class StudentsController: Controller
{
    public IActionResult Index()
    {
        ProjectTeam team = new ProjectTeam();
        this.ViewData["allStudents"] = team.GetAllStudent();
        return View();
    }
}