namespace BIRL.ViewComponents;

public class SavecancelViewComponent : ViewComponent
{
    public int _SaveTabIndex;
    public int _CancelTabIndex;
    public IViewComponentResult Invoke(int Savetabindex, int Canceltabindex)
    {
        _SaveTabIndex = Savetabindex;
        _CancelTabIndex = Canceltabindex;

        return View(this);
    }
}