using DatabaseMastery.TransportMongoDb.Dtos.BrandDtos;
using DatabaseMastery.TransportMongoDb.Services.BrandServices;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseMastery.TransportMongoDb.Controllers
{
    public class BrandController : Controller
    {
        private readonly IBrandService  _brandCollection;

        public BrandController(IBrandService brandCollection)
        {
            _brandCollection = brandCollection;
        }
        
        public async Task<IActionResult> BrandList()
        {
            var value =await  _brandCollection.GetAllBrandAsync();
            return View(value);
        }

        [HttpGet]
        public IActionResult CreateBrand()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateBrand(CreateBrandDto createBrandDto)
        {
            await _brandCollection.CreateBrandAsync(createBrandDto);
            return RedirectToAction("BrandList");
        }
        
        [HttpGet]
        public async Task<IActionResult> UpdateBrand(string  Id)
        {
            var value = await _brandCollection.GetBrandByIdAsync(Id);
            return View(value);
        }
        
        [HttpPost]
        public async Task<IActionResult> UpdateBrand(UpdateBrandDto updateBrandDto)
        {
            await _brandCollection.UpdateBrandAsync(updateBrandDto);
            return RedirectToAction("BrandList");
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteBrand(string Id)
        {
            await _brandCollection.DeleteBrandAsync(Id);
            return RedirectToAction("BrandList");
        }

    }
}
