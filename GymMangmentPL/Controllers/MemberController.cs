using Microsoft.AspNetCore.Mvc;

namespace GymMangmentPL.Controllers
{
    public class MemberController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetMembers()
        {
            return View();
        }
        public ActionResult CreateMember()
        {
            return View();
        }
    }
}
