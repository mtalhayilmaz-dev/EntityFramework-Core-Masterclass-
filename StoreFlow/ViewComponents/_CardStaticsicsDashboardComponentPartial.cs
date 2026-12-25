using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;

namespace StoreFlow.ViewComponents
{
    public class _CardStaticsicsDashboardComponentPartial : ViewComponent
    {
        private readonly StoreContext _storeContext;

        public _CardStaticsicsDashboardComponentPartial(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.TotalCountCustomer = _storeContext.Customers.Count();
            ViewBag.TotalCategoryCount = _storeContext.Categories.Count();
            ViewBag.TotalProductCount = _storeContext.Products.Count();
            ViewBag.AvgCustomerBalance = _storeContext.Customers.Average(x => x.CustomerBalance).ToString("0.00TL");
            ViewBag.TotalOrderCount = _storeContext.Orders.Count();
            ViewBag.sumOrderProductCount = _storeContext.Orders.Sum(x => x.OrderCount);
            return View();
        }

    }
}
