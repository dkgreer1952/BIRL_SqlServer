using Microsoft.AspNetCore.Diagnostics;

namespace BIRL.Pages.Errors
{
    public class _404Model : PageModel
    {
        public _404Model(ILogger<_404Model> logger)
        {
            _logger = logger;
        }

        private readonly ILogger _logger;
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
