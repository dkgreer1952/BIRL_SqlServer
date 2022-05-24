
namespace BIRL.Models
{
    public partial class ErrLog
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string ErrDetails { get; set; }
        public DateTime? ErrDate { get; set; }
    }
}
