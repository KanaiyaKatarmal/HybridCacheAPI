using Microsoft.AspNetCore.Mvc;

namespace HybridCacheAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly HybridCacheService _service;

        public ProductController(HybridCacheService service)
        {
            _service = service;
        }

        [HttpGet("cache-aside/{id}")]
        public async Task<IActionResult> GetCacheAside(int id)
        {
            var product = await _service.GetProductCacheAsideAsync(id);
            return product is not null ? Ok(product) : NotFound();
        }

        [HttpGet("read-through/{id}")]
        public async Task<IActionResult> GetReadThrough(int id)
        {
            var product = await _service.GetProductReadThroughAsync(id);
            return product is not null ? Ok(product) : NotFound();
        }

        [HttpPost("write-around")]
        public async Task<IActionResult> UpdateWriteAround([FromBody] Product product)
        {
            await _service.UpdateProductWriteAroundAsync(product);
            return Ok(product);
        }

        [HttpPost("write-back")]
        public async Task<IActionResult> UpdateWriteBack([FromBody] Product product)
        {
            await _service.UpdateProductWriteBackAsync(product);
            return Ok(product);
        }

        [HttpPost("write-through")]
        public async Task<IActionResult> UpdateWriteThrough([FromBody] Product product)
        {
            await _service.UpdateProductWriteThroughAsync(product);
            return Ok(product);
        }
    }
}
