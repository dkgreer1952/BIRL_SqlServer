using BIRL.Logger;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Pages.Errors
{
    public class _404Model : PageModel
    {
        public _404Model(IDBLogger logger)
        {
            _logger = logger;
            _logger.Category = typeof(_404Model).ToString();
        }

        private readonly IDBLogger _logger;
        public string RequestUrl { get; set; }

        public void OnGet()
        {
            var feature =
     HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            RequestUrl = feature?.OriginalPath;

            _logger.LogError(404, "Page not found: {page}", RequestUrl);
        }
    }
}
