
using Google.Apis.AnalyticsData.v1beta;
using Google.Apis.AnalyticsData.v1beta.Data;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Shared.DTOs.Analytics;
using System.Globalization;

namespace AdminDashboardAPI.Services
{
    public class GoogleAnalyticsService
    {
        private readonly AnalyticsDataService _service;
        private readonly string _propertyId;

        public GoogleAnalyticsService(IConfiguration config)
        {
            // تحميل بيانات الاعتماد
            var credentialsPath = config["GoogleAnalytics:CredentialsPath"];
            if (string.IsNullOrEmpty(credentialsPath))
            {
                throw new ArgumentNullException(nameof(credentialsPath), "Google Analytics credentials path is not configured.");
            }

            var credential = GoogleCredential.FromFile(credentialsPath)
                .CreateScoped(AnalyticsDataService.Scope.AnalyticsReadonly);

            // تهيئة الخدمة
            _service = new AnalyticsDataService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "My Analytics Dashboard"
            });

            _propertyId = config["GoogleAnalytics:PropertyId"] ?? throw new ArgumentNullException(nameof(_propertyId), "Google Analytics property ID is not configured.");
        }

        public async Task<RunReportResponse> GetActiveUsersLast7Days()
        {
            var request = new RunReportRequest
            {
                Property = _propertyId,
                DateRanges = new List<DateRange> { new() { StartDate = "7daysAgo", EndDate = "today" } },
                Dimensions = new List<Dimension> { new() { Name = "date" } },
                Metrics = new List<Metric> { new() { Name = "activeUsers" } }
            };

            return await _service.Properties.RunReport(request, _propertyId).ExecuteAsync();
        }




        public async Task<WebAnalyticsDTO> GetFullAnalyticsReport()
        {
            var analytics = new WebAnalyticsDTO
            {
                // تهيئة جميع الخصائص لتجنب NullReferenceException
                TopPages = new List<PageVisitDTO>(),
                Geography = new GeographicalDistributionDTO
                {
                    Governorates = new List<GovernorateStats>(),
                    Cities = new List<CityStats>()
                },
                Temporal = new TemporalDistributionDTO(),
                TrafficSources = new TrafficSourcesDTO(),

            };

            try
            {
                var tasks = new[]
                {
                    GetActiveUsersData(analytics),
                    GetReturningVisitors(analytics),
                    GetPageViewsData(analytics),
                    GetGeographicalData(analytics),
                    GetTrafficSources(analytics)

                 };

                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                // إضافة تسجيل الخطأ هنا
                Console.WriteLine($"Error fetching analytics: {ex}");
                throw; // إعادة إلقاء الاستثناء للتحكم فيه في الكونترولر
            }

            CalculateDerivedMetrics(analytics);
            return analytics;
        }

        private async Task GetActiveUsersData(WebAnalyticsDTO analytics)
        {
            var response = await _service.Properties.RunReport(new RunReportRequest
            {
                Property = _propertyId,
                DateRanges = new List<DateRange> { new() { StartDate = "7daysAgo", EndDate = "today" } },
                Metrics = new List<Metric> { new() { Name = "activeUsers" } }
            }, _propertyId).ExecuteAsync();

            analytics.TotalUniqueVisitors = response.Rows?
                .FirstOrDefault()?
                .MetricValues?
                .FirstOrDefault()?
                .Value?
                .ToInt32() ?? 0; // استخدام التحقق من null
        }

        private async Task GetReturningVisitors(WebAnalyticsDTO analytics)
        {
            var response = await _service.Properties.RunReport(new RunReportRequest
            {
                Property = _propertyId,
                DateRanges = new List<DateRange> { new() { StartDate = "30daysAgo", EndDate = "today" } },
                Metrics = new List<Metric> { new() { Name = "sessionsPerUser" } }
            }, _propertyId).ExecuteAsync();

            analytics.ReturningVisitors = response.Rows?
                .FirstOrDefault()?
                .MetricValues?
                .FirstOrDefault()?
                .Value?
                .ToInt32() ?? 0;
        }

        private async Task GetPageViewsData(WebAnalyticsDTO analytics)
        {
            var response = await _service.Properties.RunReport(new RunReportRequest
            {
                Property = _propertyId,
                DateRanges = new List<DateRange> { new() { StartDate = "7daysAgo", EndDate = "today" } },
                Dimensions = new List<Dimension> { new() { Name = "pagePath" }, new() { Name = "pageTitle" } },
                Metrics = new List<Metric> { new() { Name = "screenPageViews" }, new() { Name = "bounceRate" } },
                OrderBys = new List<OrderBy> { new() { Metric = new() { MetricName = "screenPageViews" }, Desc = true } }
            }, _propertyId).ExecuteAsync();

            analytics.TopPages = response.Rows?
                .Select(row => new PageVisitDTO
                {
                    Path = row.DimensionValues?[0].Value ?? "N/A",
                    Title = row.DimensionValues?[1].Value ?? "N/A",
                    VisitCount = row.MetricValues?[0].Value.ToInt32() ?? 0,
                    BounceRate = row.MetricValues?[1].Value.ToDouble() ?? 0
                })
                .ToList() ?? new List<PageVisitDTO>();
        }

        private async Task GetGeographicalData(WebAnalyticsDTO analytics)
        {
            var response = await _service.Properties.RunReport(new RunReportRequest
            {
                Property = _propertyId,
                DateRanges = new List<DateRange> { new() { StartDate = "30daysAgo", EndDate = "today" } },
                Dimensions = new List<Dimension> { new() { Name = "region" }, new() { Name = "city" } },
                Metrics = new List<Metric> { new() { Name = "activeUsers" } }
            }, _propertyId).ExecuteAsync();

            analytics.Geography.Governorates = response.Rows?
                .GroupBy(r => r.DimensionValues?[0].Value)
                .Select(g => new GovernorateStats
                {
                    Name = g.Key ?? "Unknown",
                    Visitors = g.Sum(x => x.MetricValues?[0].Value.ToInt32() ?? 0)
                })
                .ToList() ?? new List<GovernorateStats>();

            analytics.Geography.Cities = response.Rows?
                .Select(r => new CityStats
                {
                    Name = r.DimensionValues?[1].Value ?? "Unknown",
                    Governorate = r.DimensionValues?[0].Value ?? "Unknown",
                    Visitors = r.MetricValues?[0].Value.ToInt32() ?? 0
                })
                .ToList() ?? new List<CityStats>();
        }

        private async Task GetTrafficSources(WebAnalyticsDTO analytics)
        {
            var response = await _service.Properties.RunReport(new RunReportRequest
            {
                Property = _propertyId,
                DateRanges = new List<DateRange> { new() { StartDate = "30daysAgo", EndDate = "today" } },
                Dimensions = new List<Dimension> { new() { Name = "sessionSource" } },
                Metrics = new List<Metric> { new() { Name = "sessions" } }
            }, _propertyId).ExecuteAsync();

            var rows = response.Rows ?? new List<Row>(); // Fixed type mismatch and removed 'RowData'

            analytics.TrafficSources = new TrafficSourcesDTO
            {
                Direct = rows.FirstOrDefault(r => r.DimensionValues?[0].Value == "(direct)")?.MetricValues?[0].Value.ToInt32() ?? 0,
                OrganicSearch = rows.FirstOrDefault(r => r.DimensionValues?[0].Value == "organic")?.MetricValues?[0].Value.ToInt32() ?? 0,
                SocialMedia = rows.Where(r => r.DimensionValues?[0].Value?.Contains("social") == true).Sum(r => r.MetricValues?[0].Value.ToInt32() ?? 0),
                Referral = rows.FirstOrDefault(r => r.DimensionValues?[0].Value == "referral")?.MetricValues?[0].Value.ToInt32() ?? 0,
                Email = rows.FirstOrDefault(r => r.DimensionValues?[0].Value == "email")?.MetricValues?[0].Value.ToInt32() ?? 0,
                Other = rows.Where(r =>
                    !new[] { "(direct)", "organic", "referral", "email" }.Contains(r.DimensionValues?[0].Value))
                    .Sum(r => r.MetricValues?[0].Value.ToInt32() ?? 0)
            };
        }

        private void CalculateDerivedMetrics(WebAnalyticsDTO analytics)
        {
            // حساب متوسط مدة الجلسة (مثال)
            analytics.AverageSessionDuration = TimeSpan.FromSeconds(
                analytics.TopPages.Sum(p => p.VisitCount) * 45 // مثال: 45 ثانية لكل زيارة
            );

            // يمكن إضافة حسابات أخرى هنا
        }
    }
    // Extension method للتحويل الآمن
    public static class StringExtensions
    {
        public static int ToInt32(this string value)
        {
            if (int.TryParse(value, out int result))
                return result;

            return 0; // قيمة افتراضية عند الفشل
        }

        public static double ToDouble(this string value)
        {
            if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                return result;

            return 0.0;
        }
    }

}
