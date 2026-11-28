namespace MarkUnit.Examples.SampleShop.Web
{
    public abstract class ControllerBase
    {
        protected string View(object model)
        {
            return model?.ToString() ?? string.Empty;
        }
    }
}
