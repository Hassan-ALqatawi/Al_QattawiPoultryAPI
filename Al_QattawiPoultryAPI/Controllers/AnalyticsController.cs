using AdminDashboardAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Analytics;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly GoogleAnalyticsService _analyticsService;

        public AnalyticsController(GoogleAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        //[HttpGet("active-users")]
        //public async Task<IActionResult> GetActiveUsers()
        //{
        //    try
        //    {
        //        var report = await _analyticsService.GetActiveUsersLast7Days();
        //        return Ok(report);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { Error = ex.Message });
        //    }
        //}



        [HttpGet]
        public async Task<ActionResult<WebAnalyticsDTO>> GetFullAnalytics()
        {
            try
            {
                var report = await _analyticsService.GetFullAnalyticsReport();
                return Ok(report);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Error = "فشل في جلب البيانات",
                    Details = ex.Message
                });
            }
        }

        [HttpGet("active-users")]
        public async Task<IActionResult> GetActiveUsers()
        {
            try
            {
                var report = await _analyticsService.GetFullAnalyticsReport();
                return Ok(new
                {
                    TotalUsers = report.TotalUniqueVisitors,
                    ActiveUsers = report.ReturningVisitors // أو أي مقياس آخر
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }



    }
}
