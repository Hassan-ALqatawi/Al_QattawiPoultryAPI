using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Analytics
{ 
     /// <summary>
     /// نموذج تحليلات الاستخدام الشامل للموقع
     /// </summary>
    public class WebAnalyticsDTO
    {
        /// <summary>
        /// إجمالي عدد الزوار الفريدين
        /// </summary>
        public int TotalUniqueVisitors { get; set; }

        /// <summary>
        /// عدد الزوار الذين أتموا إجراءً (تحويل)
        /// </summary>
        public int ConvertingVisitors { get; set; }

        /// <summary>
        /// عدد الزوار العائدين
        /// </summary>
        public int ReturningVisitors { get; set; }

        /// <summary>
        /// متوسط مدة الجلسة
        /// </summary>
        public TimeSpan AverageSessionDuration { get; set; }

        /// <summary>
        /// الصفحات الأكثر زيارة
        /// </summary>
        public List<PageVisitDTO> TopPages { get; set; } = new();

        /// <summary>
        /// التوزيع الجغرافي
        /// </summary>
        public GeographicalDistributionDTO Geography { get; set; } = new();

        /// <summary>
        /// توزيع الزيارات حسب الوقت
        /// </summary>
        public TemporalDistributionDTO Temporal { get; set; } = new();

        /// <summary>
        /// مصادر الزيارات
        /// </summary>
        public TrafficSourcesDTO TrafficSources { get; set; } = new();

        /// <summary>
        /// معدل التحويل (محسوب تلقائيًا)
        /// </summary>
        public double ConversionRate => TotalUniqueVisitors > 0 ?
            Math.Round((ConvertingVisitors * 100.0) / TotalUniqueVisitors, 2) : 0;

        /// <summary>
        /// معدل العودة (محسوب تلقائيًا)
        /// </summary>
        public double ReturningRate => TotalUniqueVisitors > 0 ?
            Math.Round((ReturningVisitors * 100.0) / TotalUniqueVisitors, 2) : 0;
    }

   

}
