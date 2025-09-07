using AgriculturePresentation.Models;
using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
namespace AgriculturePresentation.Controllers
{
    public class AnnouncementController : Controller
    {
        private readonly IAnnouncementService _announcementService;

        public AnnouncementController(IAnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }

        public IActionResult Index()
        {
            var values = _announcementService.GetListAll();
            return View(values);
        }
        [HttpGet]
        public IActionResult AddAnnouncement()
        {
            return View(new AnnouncementModel());
        }
        [HttpPost]
        public IActionResult AddAnnouncement(AnnouncementModel model)
        {
            if (ModelState.IsValid)
            {
                _announcementService.Insert(new Announcement() {
                    Title = model.Title,
                    Description=model.Description,
                    Date = DateTime.Now,
                    Status = false
                });
            return RedirectToAction("Index");
            }
            return View(model);
        }
        public IActionResult DeleteAnnouncement(int id)
        {
            var values = _announcementService.GetById(id);
            _announcementService.Delete(values);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult EditAnnouncement(int id)
        {
            var values = _announcementService.GetById(id);

            var model = new AnnouncementModel
            {
                Id = values.AnnouncementId,
                Title = values.Title,
                Description = values.Description,
                Date = DateTime.Now,
                Status = values.Status
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult EditAnnouncement(AnnouncementModel model)
        {
            if (ModelState.IsValid)
            {
                var updatedValue = new Announcement
                {
                    AnnouncementId = model.Id,
                    Title = model.Title,
                    Description = model.Description,
                    Date = DateTime.Now,
                    Status = model.Status
                };

                _announcementService.Update(updatedValue);

                return RedirectToAction("Index");
            }

            return View(model);
        }
        public IActionResult ChangeStatusToTrue(int id)
        {
            _announcementService.AnnouncementStatusToTrue(id);
            return RedirectToAction("Index");
        }
        public IActionResult ChangeStatusToFalse(int id)
        {
            _announcementService.AnnouncementStatusToFalse(id);
            return RedirectToAction("Index");
        }
    }
}
