using Microsoft.AspNetCore.Mvc;
using WebApplication9.Controllers;
using Xunit;

namespace WebApplication9
{
    public class ProductControllerUnitTests
    {
        [Fact]
        public void GetAll_ReturnsOk()
        {
            var controller = new ProductController();

            var result = controller.GetAll();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        [Fact]
        public void GetById_ExistingId_ReturnsOk()
        {
            var controller = new ProductController();

            var result = controller.GetById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var product = Assert.IsType<ProductDto>(ok.Value);
            Assert.Equal(1, product.Id);
        }

        [Fact]
        public void GetById_NonExistingId_ReturnsNotFound()
        {
            var controller = new ProductController();

            var result = controller.GetById(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Create_ValidProduct_ReturnsCreated()
        {
            var controller = new ProductController();
            var newProduct = new ProductDto { Name = "Клавіатура", Price = 1500 };

            var result = controller.Create(newProduct);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var product = Assert.IsType<ProductDto>(created.Value);
            Assert.Equal("Клавіатура", product.Name);
        }

        [Fact]
        public void Create_InvalidProduct_ReturnsBadRequest()
        {
            var controller = new ProductController();
            var badProduct = new ProductDto { Name = "", Price = -10 };

            var result = controller.Create(badProduct);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void Update_ExistingProduct_ReturnsOk()
        {
            var controller = new ProductController();
            var updated = new ProductDto { Name = "Ноутбук ", Price = 33400 };

            var result = controller.Update(1, updated);

            var ok = Assert.IsType<OkObjectResult>(result);
            var product = Assert.IsType<ProductDto>(ok.Value);
            Assert.Equal("Ноутбук", product.Name);
        }

        [Fact]
        public void Delete_ExistingId_ReturnsNoContent()
        {
            var controller = new ProductController();

            var result = controller.Delete(2);

            Assert.IsType<NoContentResult>(result);
        }
    }
}