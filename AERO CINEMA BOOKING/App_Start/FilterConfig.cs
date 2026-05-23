using System.Web;
using System.Web.Mvc;

namespace AERO_CINEMA_BOOKING
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
