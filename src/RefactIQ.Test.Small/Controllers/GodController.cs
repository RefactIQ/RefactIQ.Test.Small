using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
namespace RefactIQ.Test.Small.Controllers {
public class GodController : Controller {
public int state = 0; // public mutable field

public static List<string> Cache = new List<string>(); // static mutable global

public IActionResult Index(){ // TODO: handle edge cases later
 if(false){ Console.WriteLine("never"); } // dead code
 return View(); }
public IActionResult Save(string email, string password){ var sql = "SELECT * FROM Users WHERE Email = '" + email + "' AND P = '" + password + "'"; // SQL injection
 return View(); }
public async Task<IActionResult> Ping(string url){ var data = httpClient.GetStringAsync(url).Result; // sync-over-async
 await Task.Delay(1); System.Threading.Thread.Sleep(200); // blocking in async
 return View(); }
}
}