using System;
using System.Collections.Specialized;
using System.Configuration;
using log4net;

namespace LegacyReportApp.Helpers
{
    /// <summary>
    /// ConfigurationManager を使用する設定ヘルパー（レガシーパターン）
    /// Upgrade Agent が IConfiguration (DI) に変換する対象
    /// </summary>
    public static class ConfigHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ConfigHelper));

        /// <summary>
        /// AppSettings から文字列を取得
        /// </summary>
        public static string GetAppSetting(string key, string defaultValue = null)
        {
            var value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrEmpty(value))
            {
                Logger.WarnFormat("AppSettings '{0}' が見つかりません。デフォルト値 '{1}' を使用します。", key, defaultValue);
                return defaultValue;
            }
            return value;
        }

        /// <summary>
        /// AppSettings から整数を取得
        /// </summary>
        public static int GetAppSettingInt(string key, int defaultValue = 0)
        {
            var value = ConfigurationManager.AppSettings[key];
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            Logger.WarnFormat("AppSettings '{0}' を整数に変換できません。デフォルト値 {1} を使用します。", key, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// AppSettings から decimal を取得
        /// </summary>
        public static decimal GetAppSettingDecimal(string key, decimal defaultValue = 0)
        {
            var value = ConfigurationManager.AppSettings[key];
            if (decimal.TryParse(value, out decimal result))
            {
                return result;
            }
            return defaultValue;
        }

        /// <summary>
        /// 接続文字列を取得
        /// </summary>
        public static string GetConnectionString(string name = "AppDbContext")
        {
            var connectionString = ConfigurationManager.ConnectionStrings[name];
            if (connectionString == null)
            {
                throw new ConfigurationErrorsException($"接続文字列 '{name}' が Web.config に定義されていません。");
            }
            return connectionString.ConnectionString;
        }

        /// <summary>
        /// カスタム設定セクションから値を取得
        /// </summary>
        public static string GetReportSetting(string key, string defaultValue = null)
        {
            try
            {
                var section = ConfigurationManager.GetSection("reportSettings") as NameValueCollection;
                if (section != null)
                {
                    return section[key] ?? defaultValue;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("reportSettings セクションの読み取りに失敗しました。", ex);
            }
            return defaultValue;
        }

        /// <summary>
        /// デフォルト税率を取得
        /// </summary>
        public static decimal GetDefaultTaxRate()
        {
            return GetAppSettingDecimal("DefaultTaxRate", 0.10m);
        }

        /// <summary>
        /// ページサイズを取得
        /// </summary>
        public static int GetPageSize()
        {
            return GetAppSettingInt("PageSize", 20);
        }

        /// <summary>
        /// アプリケーション名を取得
        /// </summary>
        public static string GetAppName()
        {
            return GetAppSetting("AppName", "帳票管理システム");
        }

        /// <summary>
        /// 会社名を取得
        /// </summary>
        public static string GetCompanyName()
        {
            return GetAppSetting("CompanyName", "サンプル株式会社");
        }
    }
}
