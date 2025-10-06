using static System.Net.WebRequestMethods;

namespace NationalParkWebApp
{
    public class SD
    {
        public static string APIBaseUrl = "http://localhost:5167/";
        public static string NationalParkAPIPath=APIBaseUrl + "api/NationalPark";
        public static string TrailAPIPath = APIBaseUrl + "api/trail";
    }
}
