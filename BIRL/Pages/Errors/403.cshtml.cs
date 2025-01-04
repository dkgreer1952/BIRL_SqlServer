using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Pages.Errors
{
    public class _403Model : PageModel
    {
        public _403Model(ILogger<_404Model> logger)
        {
            _logger = logger;
        }

        private readonly ILogger _logger;
        public string RequestUrl { get; set; }
        public void OnGet()
        {
            var feature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            RequestUrl = feature?.OriginalPath;

            _logger.LogError(403, "User: {user} attempted access to: {url}", User.Identity.Name.ToUpper(), RequestUrl);

        }
    }
}
