namespace AGPTUG.Web.Services.Layout;

public interface ILayoutPageViewModelFactory
{
    Task<LayoutPageViewModel> CreateForCurrentRequestAsync();
}