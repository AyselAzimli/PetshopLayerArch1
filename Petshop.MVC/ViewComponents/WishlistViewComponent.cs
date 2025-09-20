using Microsoft.AspNetCore.Mvc;
using Petshop.BLL.Services;

namespace Petshop.MVC.ViewComponents
{
    public class WishlistViewComponent : ViewComponent
    {
        private readonly WishlistManager _wishlistManager;

        public WishlistViewComponent(WishlistManager wishlistManager)
        {
            _wishlistManager = wishlistManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var wishlist = await _wishlistManager.GetWishlistAsync();
            return View(wishlist);
        }
    }
}
