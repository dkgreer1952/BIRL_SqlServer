using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Book
{
    public Book()
    {
        BooksAuthorsLinks = new HashSet<BooksAuthorsLink>();
        BooksGenreLinks = new HashSet<BooksGenreLink>();
        BooksListsLinks = new HashSet<BooksListsLink>();
    }

    public int BookId { get; set; }

    [Required]
    public string Title { get; set; }
    public string Edition { get; set; }

    [Display(Name = "First Published")]
    public string FirstPublished { get; set; }
    public string Published { get; set; }
    public string Hardcover { get; set; }
    public string Paperback { get; set; }
    public string Kindle { get; set; }
    public string Nook { get; set; }
    public DateTime? Acquired { get; set; }
    public DateTime? Read { get; set; }

    /*Sample valid ISBN formats:
     * ISBN 978-0-596-52068-7
     * ISBN-13: 978-0-596-52068-7
     * 978-3-16-148410-0
     * ISBN-10 0-8129-7593-6
     * 978-0-525-52049-8
     * 978 0 596 52068 7
     * 9780596520687
     * 0-596-52068-9
     * 0-9752298-0-X
     * 9971-5-0210-0

    @"^
    (?:ISBN(?:-1[03])?:?\ )?           #Optional ISBN/ISBN-10/ISBN-13 identifier.
    (?=                                #Basic format pre-checks (lookahead):
            [0-9X]{10}$                #Require 10 digits/Xs (no separators).
        |                              #Or:
            (?=(?:[0-9]+[-\ ]){3})     #Require 3 separators
            [-\ 0-9X]{13}$             #out of 13 characters total.
        |                              #Or:
            97[89][0-9]{10}$            #978/979 plus 10 digits (13 total).
        |                              #Or:
            (?=(?:[0-9]+[-\ ]){4})     #Require 4 separators
            [-\ 0-9]{17}$              #out of 17 characters total.
    )                                  #End format pre-checks.
    (?:97[89][-\ ]?)?                  #Optional ISBN-13 prefix.
    [0-9]{1,5}[-\ ]?                   #1-5 digit group identifier.
    [0-9]+[-\ ]?[0-9]+[-\ ]?           #Publisher and title identifiers.
    [0-9X]                             #Check digit.
    $";
    */

    [RegularExpression(@"^(?:ISBN(?:-1[03])?:?\ )?(?=[0-9X]{10}$|(?=(?:[0-9]+[-\ ]){3})[-\ 0-9X]{13}$|97[89][0-9]{10}$|(?=(?:[0-9]+[-\ ]){4})[-\ 0-9]{17}$)(?:97[89][-\ ]?)?[0-9]{1,5}[-\ ]?[0-9]+[-\ ]?[0-9]+[-\ ]?[0-9X]$", ErrorMessage = "Invalid ISBN format")]
    public string Isbn { get; set; }
    public string Comments { get; set; }
    public string Description { get; set; }
    public string ThumbnailUrl { get; set; }
    public string PreviewUrl { get; set; }
    public string OwnerId { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? ModDate { get; set; }

    public virtual ICollection<BooksAuthorsLink> BooksAuthorsLinks { get; set; }
    public virtual ICollection<BooksGenreLink> BooksGenreLinks { get; set; }
    public virtual ICollection<BooksListsLink> BooksListsLinks { get; set; }
}
