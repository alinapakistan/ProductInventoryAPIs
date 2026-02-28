using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductInventoryAPI.Models;
using System.Linq;

namespace ProductInventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // Static list with default products
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 150000, StockQuantity = 5, IsAvailable = true },
            new Product { Id = 2, Name = "Headphones", Category = "Electronics", Price = 5000, StockQuantity = 10, IsAvailable = true },
            new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 8000, StockQuantity = 0, IsAvailable = false }
        };

        // GET: /api/products
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            return Ok(products);
        }

        // GET: /api/products/{id}
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // POST: /api/products
        [HttpPost]
        public IActionResult AddProduct([FromBody] Product newProduct)
        {
            if (newProduct == null)
                return BadRequest();

            // Auto increment Id
            int nextId = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
            newProduct.Id = nextId;

            // Stock logic
            newProduct.IsAvailable = newProduct.StockQuantity > 0;

            products.Add(newProduct);

            return CreatedAtAction(nameof(GetProductById), new { id = newProduct.Id }, newProduct);
        }

        // GET: /api/products/category/{category}
        [HttpGet("category/{category}")]
        public IActionResult GetProductsByCategory(string category)
        {
            var filtered = products.Where(p => p.Category.ToLower() == category.ToLower()).ToList();

            if (!filtered.Any())
                return NotFound();

            return Ok(filtered);
        }

        // GET: /api/products/available
        [HttpGet("available")]
        public IActionResult GetAvailableProducts()
        {
            var availableProducts = products.Where(p => p.IsAvailable).ToList();

            if (!availableProducts.Any())
                return NotFound();

            return Ok(availableProducts);
        }

        // BONUS: PUT /api/products/updatestock/{id}
        [HttpPut("updatestock/{id}")]
        public IActionResult UpdateStock(int id, [FromBody] int change)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            product.StockQuantity += change;
            if (product.StockQuantity < 0)
                product.StockQuantity = 0;

            product.IsAvailable = product.StockQuantity > 0;

            return Ok(product);
        }

        // BONUS: DELETE /api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            products.Remove(product);

            return NoContent();
        }
    }
}