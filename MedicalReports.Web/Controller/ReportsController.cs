using Microsoft.AspNetCore.Mvc;
using MedicalReports.Web.Models;
using MedicalReports.Web.Repository;

namespace MedicalReports.Web.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IReportRepository _repository;

        public ReportsController(IReportRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View(new ReportFilter());
        }

        [HttpPost]
        public async Task<IActionResult> Search(ReportFilter filter)
        {
            var data = await _repository.SearchAsync(filter);

            return Json(data);
        }
    }
}