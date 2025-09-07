using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace AgriculturePresentation.ViewComponents
{
	public class _AnnouncementPartial : ViewComponent
	{
		private readonly IAnnouncementService _announcementService;

		public _AnnouncementPartial(IAnnouncementService announcementService)
		{
			_announcementService = announcementService;
		}
		public IViewComponentResult Invoke()
		{
            var announcements = _announcementService
                           .GetListAll()
                           .OrderByDescending(x => x.AnnouncementId)
                           .Take(3)
                           .ToList();

            ViewBag.AnnouncementTitle1 = announcements.ElementAtOrDefault(0)?.Title;
            ViewBag.AnnouncementDate1 = announcements.ElementAtOrDefault(0)?.Date.ToString("dd.MM.yyyy");
            ViewBag.AnnouncementDescription1 = announcements.ElementAtOrDefault(0)?.Description;

            ViewBag.AnnouncementTitle2 = announcements.ElementAtOrDefault(1)?.Title;
            ViewBag.AnnouncementDate2 = announcements.ElementAtOrDefault(0)?.Date.ToString("dd.MM.yyyy");
            ViewBag.AnnouncementDescription2 = announcements.ElementAtOrDefault(1)?.Description;

            ViewBag.AnnouncementTitle3 = announcements.ElementAtOrDefault(2)?.Title;
            ViewBag.AnnouncementDate3 = announcements.ElementAtOrDefault(0)?.Date.ToString("dd.MM.yyyy");
            ViewBag.AnnouncementDescription3 = announcements.ElementAtOrDefault(2)?.Description;

            return View();
        }
	}
}
