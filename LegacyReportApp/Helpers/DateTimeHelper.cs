using System;

namespace LegacyReportApp.Helpers
{
    /// <summary>
    /// 日付関連のヘルパークラス
    /// </summary>
    public static class DateTimeHelper
    {
        /// <summary>
        /// 和暦に変換する
        /// </summary>
        public static string ToJapaneseEra(DateTime date)
        {
            var culture = new System.Globalization.CultureInfo("ja-JP");
            culture.DateTimeFormat.Calendar = new System.Globalization.JapaneseCalendar();
            return date.ToString("ggy年M月d日", culture);
        }

        /// <summary>
        /// 営業日を計算（土日を除く）
        /// </summary>
        public static DateTime AddBusinessDays(DateTime date, int days)
        {
            var result = date;
            var addedDays = 0;
            var direction = days >= 0 ? 1 : -1;
            var absDays = Math.Abs(days);

            while (addedDays < absDays)
            {
                result = result.AddDays(direction);
                if (result.DayOfWeek != DayOfWeek.Saturday && result.DayOfWeek != DayOfWeek.Sunday)
                {
                    addedDays++;
                }
            }

            return result;
        }

        /// <summary>
        /// 月末日を取得
        /// </summary>
        public static DateTime GetEndOfMonth(DateTime date)
        {
            return new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
        }

        /// <summary>
        /// 年度を取得（4月始まり）
        /// </summary>
        public static int GetFiscalYear(DateTime date)
        {
            return date.Month >= 4 ? date.Year : date.Year - 1;
        }

        /// <summary>
        /// 期間の表示文字列を生成
        /// </summary>
        public static string FormatPeriod(DateTime from, DateTime to)
        {
            if (from.Year == to.Year && from.Month == to.Month)
            {
                return $"{from:yyyy年M月d日} ～ {to:d日}";
            }
            else if (from.Year == to.Year)
            {
                return $"{from:yyyy年M月d日} ～ {to:M月d日}";
            }
            else
            {
                return $"{from:yyyy年M月d日} ～ {to:yyyy年M月d日}";
            }
        }
    }
}
