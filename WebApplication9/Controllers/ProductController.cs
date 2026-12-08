using Microsoft.AspNetCore.Mvc;

namespace WebApplication9.Controllers
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static readonly List<ProductDto> _products = new()
        {
            new ProductDto { Id = 1, Name = "Ноутбук", Price = 25000 },
            new ProductDto { Id = 2, Name = "Мишка", Price = 800 }
        };


        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_products);
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }


        [HttpPost]
        public IActionResult Create([FromBody] ProductDto product)
        {
            if (string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0)
                return BadRequest("Некоректні дані ");

            product.Id = _products.Count + 1;
            _products.Add(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductDto updatedProduct)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(updatedProduct.Name) || updatedProduct.Price <= 0)
                return BadRequest("Некоректні дані ");

            existing.Name = updatedProduct.Name;
            existing.Price = updatedProduct.Price;
            return Ok(existing);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing == null)
                return NotFound();

            _products.Remove(existing);
            return NoContent();
        }
    }
}