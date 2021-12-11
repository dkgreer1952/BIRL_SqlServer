using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BIRL.Pages
{
    public class BasePageModel : PageModel
    {
        protected readonly BIRLContext _context;
        protected readonly IConfiguration _configuration;
        protected readonly AppSettings _settings;
        protected IAuthorizationService AuthorizationService { get; }

        private readonly string _cookie;

        [BindProperty(SupportsGet = true)]
        public string msgBanner { get; set; }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Data Owner:")]
        public string DataOwner { get; set; }
        public string ConfigOwner { get; set; }

        public BasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base()
        {
            _context = context;
            _configuration = configuration;
            _settings = _configuration.GetSection("AppSettings").Get<AppSettings>();
            AuthorizationService = authorizationService;
            _cookie = "BIRL_DataOwner";
        }

        public override Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            string theMethod = context?.HandlerMethod?.MethodInfo?.Name;

            switch (theMethod)
            {
                case "OnGetAsync":
                case "OnGet":
                case "OnPostAsync":
                case "OnPost":
                case "OnPostSearch":
                case "OnPostFilter":
                case "OnPostExport":
                    SetDataOwner();
                    break;
            }

            switch (theMethod)
            {
                case "OnGetAsync":
                case "OnGet":
                    SetDataOwner();
                    LoadBannerMessage();
                    break;
            }

            switch (theMethod)
            {
                case "OnPostAsync":
                case "OnPost":
                case "OnPostSearch":
                case "OnPostFilter":
                case "OnPostExport":
                    SetDataOwner();
                    break;
            }

            return base.OnPageHandlerExecutionAsync(context, next);
        }


        public string ErrorMsg;
        public string ErrorDetailsMsg;
        protected void ReportError(string Message, string Details = "")
        {
            ErrorMsg = Message;
            ErrorDetailsMsg = Details;
        }

        public void SetDataOwner()
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(_settings.DataOwnerExpiration)
            };

            var cDataOwner = Request.Cookies[_cookie];

            if (string.IsNullOrEmpty(DataOwner) && !string.IsNullOrEmpty(User.Identity.Name))
            {
                DataOwner = string.IsNullOrEmpty(cDataOwner) ? User.Identity.Name.ToUpper() : cDataOwner;
                Response.Cookies.Append(_cookie, DataOwner, cookieOptions);

            }
            else if (cDataOwner != null && DataOwner != cDataOwner && DataOwner != null)
            {
                Response.Cookies.Append(_cookie, DataOwner, cookieOptions);
            }
            else if(DataOwner == null) //User logged out.  Expire the cookie.
            {
                Response.Cookies.Append(_cookie, "LoggedOut", new CookieOptions { Expires = DateTime.Now.AddMinutes(-1) });
            }

            if(!string.IsNullOrEmpty(DataOwner))
            {
                ConfigOwner = DataOwner.Equals("All") ? User.Identity.Name.ToUpper() : DataOwner;
            }
        }
        protected void LoadBannerMessage()
        {
            //Set the banner message, if present

            IQueryable<string> qryBanner = from b in _context.Birlconfig
                                           where b.Configcategory.Equals("OPTION") &&
                                           b.ConfigKey.Equals("BANNER")
                                           select b.ConfigValue;

            msgBanner = qryBanner.FirstOrDefault();

        }

    }
}
