namespace BIRL.ViewComponents;

public class SearchdropdownViewComponent : ViewComponent
{
    public string[] _choices;
    public IViewComponentResult Invoke(string[] Choices)
    {
        _choices = Choices;

        return View(this);
    }

}
