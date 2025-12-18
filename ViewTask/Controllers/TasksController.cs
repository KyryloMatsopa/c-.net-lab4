using Microsoft.AspNetCore.Mvc;
using YourProject.Models;

public class TasksController : Controller
{
    public IActionResult SprintTasks()
    {
        return View();
    }

    public IActionResult Greetings()
    {
        var currentDay = DateTime.Now.DayOfWeek;
        var greeting = currentDay == DayOfWeek.Saturday || currentDay == DayOfWeek.Sunday ? "Good Morning" : "Good Evening";
        ViewData["Greeting"] = greeting;
        ViewData["CurrentDay"] = currentDay;
        return View();
    }

    public IActionResult ProductInfo()
    {
        var products = new List<Product>
        {
            new Product { Name = "Bread", Price = 10 },
            new Product { Name = "Milk", Price = 11 },
            new Product { Name = "Cheese", Price = 140 },
            new Product { Name = "Sausage", Price = 110 }
        };

        return View(products);
    }

    public IActionResult SuperMarkets()
    {
        ViewBag.Supermarkets = new List<string> { "WellMart", "Silpo", "ATB", "Furshet", "Metro" };
        return View();
    }

    public IActionResult ShoppingList()
    {
        var shoppingList = new Dictionary<string, int>
        {
            { "Milk", 2 },
            { "Bread", 3 },
            { "Cake", 1 },
            { "Ice Cream", 5 },
            { "Cola", 10 }
        };

        return View(shoppingList);
    }

    [HttpPost]
    public IActionResult ShoppingCart(string fullName, string address, string supermarket)
    {
        ViewData["Message"] = $"Your products will be shipped to: {address}. Bon Appétit, {fullName}!";
        return View();
    }

    public IActionResult ShoppingCart()
    {
        return View();
    }
}
