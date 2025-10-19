using GymMangmentDAL.Entites;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Matching;

namespace GymMangmentPL.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
            //var  Result = new ViewResult();
            //return Result;
        }

        //public ActionResult Trainers()
        //{
        //    var Trainers = new List<Trainer>()
        //    {
        //        new Trainer(){Name = "Ahmed " ,Phone= "0102457414"},
        //        new Trainer(){Name = "Aya" ,Phone="054015210"    }
        //    };
        //    return Json(Trainers);
        //}
        //public ActionResult Redirect() 
        //{
        //    return Redirect("https://www.netflix.com/eg-en/");
        //}

        //public ActionResult Content()
        //{
        //    return Content("<h1>Hello From Mangment System</h1>","text/html");
        //}
        //public ActionResult DownlodeFile()
        //{
        //    var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "site.css");
        //    var FileBytes = System.IO.File.ReadAllBytes(FilePath);
        //    return File(FileBytes, "text/css", "DownloadSite.css");
        //}

        //public ActionResult EmptyAction()
        //{ 
        //    return new EmptyResult();
        //}


    } 
}
