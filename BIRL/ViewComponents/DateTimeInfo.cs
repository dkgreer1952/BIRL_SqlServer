namespace BIRL.ViewComponents
{
    public class DateTimeInfo : ViewComponent
    {
        public DateTime? _createDate;
        public DateTime? _modDate;

        public DateTimeInfo()
        {
        }

        public IViewComponentResult Invoke(DateTime? createDate, DateTime? modDate)
        {
            _createDate = createDate;
            _modDate = modDate;

            return View(this);
        }
    }
}
