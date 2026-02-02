using System;
using System.Globalization;

namespace Entities.NonDbModels
{
    public static class DateTimeExtension
    {
        /// <summary>
        /// Get specified start of week date for any date
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="startOfWeek"></param>
        /// <returns></returns>
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek = DayOfWeek.Friday)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.AddDays(-1 * diff).Date;
        }

        public static int DateWeek(this DateTime currentDate, DateTime startDate, DayOfWeek dayOfWeek = DayOfWeek.Friday)
        {
            if (currentDate.IsInSameWeek(startDate,dayOfWeek))
            {
                return 1;
            }

            return ((currentDate - startDate).Days / 7) + 1;
        }

        /// <summary>
        /// Returns bool, if two dates ae in the same week
        /// </summary>
        /// <param name="startDate">Start Date One</param>
        /// <param name="endDate">End Date One</param>
        /// <param name="startWeekDay">Week starts from Day</param>
        /// <returns><see cref="bool"/> true or false</returns>
        public static bool IsInSameWeek(this DateTime date1, DateTime date2, DayOfWeek startWeekDay = DayOfWeek.Friday)
        {
            Calendar cal = new CultureInfo("en-US").Calendar;

            if (date1.Year != date2.Year)
            {
                return false;
            }

            int week1 = cal.GetWeekOfYear(date1, CalendarWeekRule.FirstDay, startWeekDay);
            int week2 = cal.GetWeekOfYear(date2, CalendarWeekRule.FirstDay, startWeekDay);

            return (week1 == week2);
        }

        public class Stat
        {
            public DateTime CreateDate { get; set; }
            public int Count { get; set; }
        }

        public enum DateGroupType
        {
            Day,
            Week,
            Month,
            Quarter,
            Year
        }


        public static int Year(this DateTime date) => date.Year;
        public static int Month(this DateTime date) => date.Month;
        public static int Day(this DateTime date) => date.Day;
    }

    public static class DbContextExtensions
    {
        public static int Year(this DateTime date) => date.Year;
        public static int Month(this DateTime date) => date.Month;
        public static int Day(this DateTime date) => date.Day;
    }
    
}
