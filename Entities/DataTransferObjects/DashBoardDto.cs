using System.Collections.Generic;
using static Entities.NonDbModels.DateTimeExtension;

namespace Entities.DataTransferObjects
{
    public class OfficeDashboardSubChart
    {
        public string Period { get; set; }
        public List<SubArray> Data { get; set; }
    }

    public class SubArray
    {
        public string Restaurant { get; set; }
        public decimal Amount { get; set; }
    }

    public class NewDashboardChart
    {
        public string Period { get; set; }
        public decimal Amount { get; set; }
    }

    public class WeekSales
    {
        public int Year { get; set; }
        public DateTime Week { get; set;}
        public decimal TotalSales { get; set; }
    }

    public class OfficeDashboardChart
    {
        public List<OfficeDashboardSubChart> MonthlySales { get; set; }
        public List<OfficeDashboardSubChart> WeeklySales { get; set; }
        public List<OfficeDashboardSubChart> DailySales { get; set; }
        public List<OfficeDashboardSubChart> SalesByCatgory { get; set; }
        public List<WeekSales> SalesByWeek { get; set; }
        public decimal Revenue { get; set; }
    }

    public class NewOfficeDashboardChart
    {
        public List<NewDashboardChart> MonthlySales { get; set; }
        public List<NewDashboardChart> WeeklySales { get; set; }
        public List<NewDashboardChart> DailySales { get; set; }
        public List<List<NewDashboardChart>> SalesByWeek { get; set; }
        public decimal Revenue { get; set; }
    }

    public static class CalendarData
    {
        public static string[] Months = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        public static string[] Weeks = new string[] { "Week 1", "Week 2", "Week 3", "Week 4", "Week 5", "Week 6", "Week 7", "Week 8", "Week 9", "Week 10", "Week 11", "Week 12", "Week 13", "Week 14", "Week 15", "Week 16", "Week 17","Week 18", "Week 19", "Week 20", "Week 21", "Week 22", "Week 23", "Week 24", "Week 25", "Week 26", "Week 27", "Week 28", "Week 29", "Week 30", "Week 31", "Week 32", "Week 33", "Week 34", "Week 35", "Week 36", "Week 37", "Week 38", "Week 39", "Week 40", "Week 41", "Week 42", "Week 43", "Week 44", "Week 45", "Week 46", "Week 47", "Week 48", "Week 49", "Week 50", "Week 51", "Week 52", };
        public static string[] Days = new string[] {"Fri", "Sat", "Sun", "Mon", "Tue", "Wed", "Thu"};
        public static string[] Hours = new string[] { "8AM", "9AM", "10AM", "11AM", "12PM", "1PM", "2PM", "3PM", "4PM", "5PM", "6PM", "7PM", "8PM", "9PM", "10PM", "11PM", "12AM", "1AM", "2AM", "3AM", "4AM", "5AM", "6AM", "7AM" };
        public static string[] ByCat = new string[] { "8AM", "8:15AM","8:30AM","8:45AM","9AM","9:15AM","9:30AM","9:45AM","10AM","10:15AM","10:30AM","10:45AM", "11AM","11:15AM","11:30AM","11:45AM", "12PM","12:15AM", "12:30AM", "12:45PM", "1PM", "1:15PM", "1:30PM", "1:45PM", "2PM", "2:15PM", "2:30PM", "2:45PM", "3PM", "3:15PM", "3:30PM", "3:45PM", "4PM", "4:15PM", "4:30PM", "4:45PM", "5PM", "5:15PM", "5:30PM", "5:45PM", "6PM","6:15PM","6:30PM","6:45PM","7PM","7:15PM","7:30PM","7:45PM","8PM","8:15PM","8:30PM","8:45PM","9PM","9:15PM","9:30PM","9:45PM","10PM","10:15PM","10:30PM","10:45PM","11PM","11:15PM","11:30PM","11:45PM","12AM","12:15AM","12:30AM","12:45AM","1AM","1:15AM","1:30AM","1:45AM","2AM","2:15AM","2:30AM","2:45AM","3AM","3:15AM","3:30AM","3:45AM","4AM","4:15AM","4:30AM","4:45AM","5AM","5:15AM","5:30AM","5:45AM","6AM","6:15AM","6:30AM","6:45AM","7AM" };
    }
}
