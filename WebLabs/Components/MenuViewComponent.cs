using Microsoft.AspNetCore.Mvc;
using WebLabs.Models;

namespace WebLabs.Components
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly List<MenuItem> _menuItems = new List<MenuItem>
        {
            new MenuItem { Controller = "Home", Action = "Index", Text = "Lab 2" },
            new MenuItem { Controller = "Product", Action = "Index", Text = "Каталог" },
            new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
        };

        public IViewComponentResult Invoke()
        {
            var controller = ViewContext.RouteData.Values["controller"]?.ToString();
            var area = ViewContext.RouteData.Values["area"]?.ToString();

            foreach (var item in _menuItems)
            {
                var matchController = !string.IsNullOrEmpty(item.Controller) &&
                    string.Equals(controller, item.Controller, StringComparison.OrdinalIgnoreCase);
                var matchArea = !string.IsNullOrEmpty(item.Area) &&
                    string.Equals(area, item.Area, StringComparison.OrdinalIgnoreCase);

                item.Active = (matchController || matchArea) ? "active" : "";
            }

            return View(_menuItems);
        }
    }
}
