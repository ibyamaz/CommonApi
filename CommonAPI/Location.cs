using Microsoft.AspNetCore.Mvc;

namespace CommonAPI;

public class Location : Controller
{
    //endpunkt für location
        
    
    // GET
    public IActionResult Index()
    {
        return View();
    }
}