using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Analytics
{
    /// <summary>
    /// يمثل زيارة صفحة معينة
    /// </summary>
    public class PageVisitDTO
    {
        public string Path { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int VisitCount { get; set; }
        public double BounceRate { get; set; }
    }
}
