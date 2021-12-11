using System.Linq;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BIRL.Pages
{
    [AllowAnonymous]
    public class IndexModel : BasePageModel
    {

        public int NumBooks;
        public int NumAuthors;
        public int NumLists;
        public int NumGenres;
        public string Environment { get; set; }
        public string Version { get; set; }
        public SelectList DataOwners { get; set; }

        public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        public void OnGet()
        {
            Environment = _settings.Environment;
            Version = _settings.Version;

            if (DataOwner != null)
            {
                if (!DataOwner.Equals("All"))
                {
                    NumBooks = _context.Books.Count(o => o.OwnerId.Equals(DataOwner));
                    NumAuthors = _context.Authors.Count(o => o.OwnerId.Equals(DataOwner));
                    NumLists = _context.Lists.Count(o => o.OwnerId.Equals(DataOwner));
                    NumGenres = _context.Genres.Count(o => o.OwnerId.Equals(DataOwner));
                }
                else
                {
                    NumBooks = _context.Books.Count();
                    NumAuthors = _context.Authors.Count();
                    NumLists = _context.Lists.Count(o => !o.OwnerId.Equals("TEMPLATE"));
                    NumGenres = _context.Genres.Count(o => !o.OwnerId.Equals("TEMPLATE"));
                }
            }
            else
            {
                NumBooks = NumAuthors = NumLists = NumGenres = 0;
            }

            var qryDataOwner = from o in _context.Birlconfig
                               where !o.OwnerId.Equals("ALL") && !o.OwnerId.Equals("TEMPLATE")
                               orderby o.OwnerId
                               select o.OwnerId;

            DataOwners = new SelectList(qryDataOwner.Distinct().ToList());

        }
    }
}
