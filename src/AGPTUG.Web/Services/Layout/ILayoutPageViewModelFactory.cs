using AGPTUG.Web.Models.View;

namespace AGPTUG.Web.Services.Layout;

public interface ILayoutPageViewModelFactory
{
    Task<LayoutPageViewModel> CreateAsync();
}