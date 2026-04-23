using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ProductApi.Data;
using ProductApi.Models;

namespace ProductApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private const string AllProductsCacheKey = "all_products";

        public ProductController(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // GET: api/product
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (!_cache.TryGetValue(AllProductsCacheKey, out List<Product>? products))
            {
                products = await _context.Products.ToListAsync();
                _cache.Set(AllProductsCacheKey, products, TimeSpan.FromMinutes(5));
            }
            return Ok(products);
        }

        // GET: api/product/search?name=abc&page=1&pageSize=20
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { Message = "Vui lòng nhập tên cần tìm." });

            var keyword = name.Trim();
            var cacheKey = $"search_{keyword.ToLower()}_{page}_{pageSize}";

            if (!_cache.TryGetValue(cacheKey, out List<Product>? results))
            {
                // Dùng Full-Text CONTAINS thay vì LIKE '%...%'
                results = await _context.Products
                    .FromSqlRaw(
                        "SELECT * FROM Products WHERE CONTAINS(Name, {0}) ORDER BY Id OFFSET {1} ROWS FETCH NEXT {2} ROWS ONLY",
                        $"\"{keyword}*\"",
                        (page - 1) * pageSize,
                        pageSize
                    )
                    .ToListAsync();

                _cache.Set(cacheKey, results, TimeSpan.FromMinutes(2));
            }

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Data = results
            });
        }

        // GET: api/product/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cacheKey = $"product_{id}";
            if (!_cache.TryGetValue(cacheKey, out Product? product))
            {
                product = await _context.Products.FindAsync(id);
                if (product == null) return NotFound();
                _cache.Set(cacheKey, product, TimeSpan.FromMinutes(5));
            }
            return Ok(product);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            _cache.Remove(AllProductsCacheKey);
            return Ok(product);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product updated)
        {
            if (id != updated.Id) return BadRequest();
            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            _cache.Remove(AllProductsCacheKey);
            _cache.Remove($"product_{id}");
            return Ok(updated);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            _cache.Remove(AllProductsCacheKey);
            _cache.Remove($"product_{id}");
            return Ok();
        }
    }
}