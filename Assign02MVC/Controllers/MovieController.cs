using Microsoft.AspNetCore.Mvc;

namespace Assign02MVC.Controllers
{
    public class MovieController:Controller
    {
        [HttpGet]
        public string GetMovie(int? Id)
        {
            if (Id == 1)
            {
                return $"The Movie with Id: {Id}, is Avatar";
            }
            else if (Id == 2)
            {
                return $"The Movie with Id: {Id}, is Gladiator";
            }
            else if (Id == 3)
            {
                return $"The Movie with Id: {Id}, is Fight Club";
            }
            else if (Id == 4)
            {
                return $"The Movie with Id: {Id}, is Taxi Driver";
            }
            else if (Id == 5)
            {
                return $"The Movie with Id: {Id}, is 3 idiots";
            }
            else return "Another Movie";

        }

        [HttpGet]
        public string Index()
        {
            return "Hello! World";
            //return RedirectToAction("GetMovie","Movie",new {Id=5}); u will need to make the return type IActionResult
        }

                         
    }
}


