using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Lists
{
    public int ListId { get; set; }

    public string ListName { get; set; }

    public string Description { get; set; }

    public string ListUrl { get; set; }

    public string OwnerId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime Moddate { get; set; }

    public string Status { get; set; }

    public virtual ICollection<BooksListsLink> BooksListsLink { get; set; } = new List<BooksListsLink>();
}
