using HRManagement.API.Interfaces;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace HRManagement.API.Service
{
    /// <summary>
    /// Renders HTML using headless Chromium so the PDF matches the salary-slip template.
    /// Chromium is downloaded into PuppeteerSharp's cache the first time this service is used.
    /// </summary>
    public class HtmlToPdfService : IHtmlToPdfService
    {
        private static readonly SemaphoreSlim BrowserDownloadLock = new(1, 1);

        public async Task<byte[]> ConvertAsync(string html)
        {
            var executablePath = await GetBrowserExecutablePathAsync();

            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = true,
                ExecutablePath = executablePath,
                Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
            });

            await using var page = await browser.NewPageAsync();
            await page.SetContentAsync(html);

            return await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                MarginOptions = new MarginOptions
                {
                    Top = "10mm",
                    Right = "10mm",
                    Bottom = "10mm",
                    Left = "10mm"
                }
            });
        }

        private static async Task<string> GetBrowserExecutablePathAsync()
        {
            await BrowserDownloadLock.WaitAsync();

            try
            {
                var browserFetcher = new BrowserFetcher();
                var installedBrowser = browserFetcher.GetInstalledBrowsers().FirstOrDefault();

                if (installedBrowser == null)
                {
                    installedBrowser = await browserFetcher.DownloadAsync();
                }

                return installedBrowser.GetExecutablePath();
            }
            finally
            {
                BrowserDownloadLock.Release();
            }
        }
    }
}
