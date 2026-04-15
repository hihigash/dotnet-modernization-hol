using System;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LegacyReportApp.Tests.Views
{
    [TestClass]
    public class RazorViewSafetyTest
    {
        [TestMethod]
        public void ReportViews_DoNotUseImplicitNullConditionalOutputExpressions()
        {
            var repoRoot = FindRepositoryRoot();
            var viewsRoot = Path.Combine(repoRoot.FullName, "LegacyReportApp", "Views");
            var riskyPattern = new Regex(@"@(Model|item|est|inv)\.[^<\r\n]*\?\.\w+", RegexOptions.CultureInvariant);

            foreach (var viewPath in Directory.GetFiles(viewsRoot, "*.cshtml", SearchOption.AllDirectories))
            {
                var content = File.ReadAllText(viewPath);
                var match = riskyPattern.Match(content);

                Assert.IsFalse(
                    match.Success,
                    $"Implicit null-conditional Razor output found in {viewPath}: {match.Value}");
            }
        }

        private static DirectoryInfo FindRepositoryRoot()
        {
            var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "LegacyReportApp.sln")))
            {
                directory = directory.Parent;
            }

            if (directory == null)
            {
                throw new DirectoryNotFoundException("Repository root containing LegacyReportApp.sln was not found.");
            }

            return directory;
        }
    }
}
