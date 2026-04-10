using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Data;
using ProductCatalog.DTOs;


namespace ProductCatalog.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDBContext _context;
        public ProductsController(AppDBContext context)
        {
            _context = context;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProducts(int id)
        {
            try
            {
                var product = await _context.Products.Where(p => p.ProductId == id)
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        PricePerItem = p.PricePerItem,
                        AverageCustomerRating = p.AverageCustomerRating
                    }).FirstOrDefaultAsync();
                if (product == null)
                {
                    return NotFound($"Product with Id {id} not found");
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here as needed
                return StatusCode(StatusCodes.Status500InternalServerError, ex.ToString());
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _context.Products.OrderByDescending(p => p.AverageCustomerRating).Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    PricePerItem = p.PricePerItem,
                    AverageCustomerRating = p.AverageCustomerRating
                }).ToListAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here as needed
                return StatusCode(StatusCodes.Status500InternalServerError, ex.ToString());
            }
        }

        [HttpGet("{id}/attributes")]
        public async Task<IActionResult> GetProductAttributes(int id)
        {
            try
            {
                var product = await _context.Products.Include(p => p.ProductAttributes).FirstOrDefaultAsync(p => p.ProductId == id);
                if (product == null)
                {
                    return NotFound($"Product with Id {id} not found");
                }
                var attributes = product.ProductAttributes.Select(pa => new
                {
                    pa.AttributeName,
                    pa.AttributeValue
                }).ToList();
                return Ok(attributes);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here as needed
                return StatusCode(StatusCodes.Status500InternalServerError, ex.ToString());
            }
        }
    }
}
