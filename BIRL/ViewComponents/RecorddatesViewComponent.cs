namespace BIRL.ViewComponents;

public class RecorddatesViewComponent : ViewComponent
{
    public DateTime _CreateDate;
    public DateTime _ModDate;
    public IViewComponentResult Invoke(DateTime CreateDate, DateTime ModDate)
    {
        _CreateDate = CreateDate;
        _ModDate = ModDate;

        return View(this);
    }

}
