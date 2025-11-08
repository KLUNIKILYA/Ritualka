using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ritualka.Data;
using Ritualka.Models;
using System.Linq; // Ёта хуйн€ нужна дл€ GroupBy

namespace Ritualka.Pages
{
    public class ServicesModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public ServicesModel(ApplicationDbContext context) { _context = context; }

        // “еперь у нас будет не просто список, а массив √–”ѕѕ товаров
        public IGrouping<ProductCategory, Product>[] ProductsByCategory { get; set; }

        public async Task OnGetAsync()
        {
            // 1. ¬ытаскиваем ¬—≈ товары, сразу сортиру€ по категории, чтобы было красиво.
            var allProducts = await _context.Products.OrderBy(p => p.Category).ToListAsync();

            // 2. √–”ѕѕ»–”≈ћ, ЅЋяƒ№! Ёта маги€ LINQ сама разложит все по полочкам.
            ProductsByCategory = allProducts.GroupBy(p => p.Category).ToArray();
        }
    }
}