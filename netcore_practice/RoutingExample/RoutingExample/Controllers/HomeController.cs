using Microsoft.AspNetCore.Mvc;

namespace RoutingExample.Controllers
{
    //Create a controller named HomeController with a route attribute to handle the default route
    public class HomeController : Controller
    {
        //Action method to handle the default route to define a attribute called route
        //with the value of "/" to handle the default route.

        [Route("/")]
        public string Index()
        {
            return "Welcome to controller";
        }

        [Route("/about")]
        public string About()
        {
            return "Welcome to about page";
        }

        [Route("/home")]
        public string Home()
        {
            return "Welcome to home page";
        }

        [Route("/home/{name}")]
        public string Home(string name)
        {
            return $"Welcome to home page of {name}";
        }
        //Multiple parameters in routing 
        [Route("/home/{name}/{Location}")]
        public string Home(string name, string Location)
        {
            return $"Welcome to home page of {name} & {Location}";
        }
    }
}
