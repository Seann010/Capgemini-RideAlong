using Microsoft.AspNetCore.Mvc;
using RideAlong.Models;

namespace RideAlong.Controllers
{
    public class MapController : Controller
    {
        private static List<Marker> markers = new List<Marker>();

        // GET: Map/Index
        public ActionResult Index()
        {
            return View(markers);
        }

        // POST: Map/AddMarker
        [HttpPost]
        public ActionResult AddMarker(Marker marker)
        {
            if (ModelState.IsValid)
            {
                markers.Add(marker);
            }
            return RedirectToAction("Index");
        }
    }
}
