using Interface_Program.Interfaces;
using Interface_Program.Model;
using Interface_Program.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Interface_Program.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProduct _manageProduct;
        private readonly JwtTokenService _jwtTokenService;

        public ProductController(IProduct manageProduct, JwtTokenService jwtTokenService)
        {
            _manageProduct = manageProduct;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> saveProduct(Product product)
        {
            try
            {
                var result = await _manageProduct.saveProduct(product);

                if (result.Status == "OK")
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseResult("Fail", ex.Message));
            }
        }

        [Authorize]
        [HttpGet("List")]
        public async Task<IActionResult> listProduct()
        {
            try
            {
                var result = await _manageProduct.listProduct();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseResult("Fail", ex.Message));
            }
        }

        [HttpGet("Detail/{id}")]
        public async Task<IActionResult> detailProduct(int id)
        {
            try
            {
                var result = await _manageProduct.detailProduct(id);
                if (result.Status.ToUpper() == "OK")
                {
                    var product = (Product)result.Result;
                    var token = _jwtTokenService.GenerateToken(product.Id.ToString(), product.Name);
                    return Ok(new
                    {
                        Result = result.Result,
                        Status = "OK",
                        Token = token
                    });
                }
                else
                {
                    return StatusCode(401, result);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseResult("Fail", ex.Message));
            }
        }

    }
}
