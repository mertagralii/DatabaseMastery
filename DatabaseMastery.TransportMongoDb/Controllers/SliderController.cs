using DatabaseMastery.TransportMongoDb.Dtos.SliderDtos;
using DatabaseMastery.TransportMongoDb.Services.SliderServices;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseMastery.TransportMongoDb.Controllers
{
    public class SliderController : Controller
    {
        private readonly ISliderService  _sliderCollection;

        public SliderController(ISliderService sliderService)
        {
            _sliderCollection = sliderService;
        }
        public async Task<IActionResult> SliderList()
        {
            var value =await  _sliderCollection.GetAllSliderAsync();
            return View(value);
        }

        [HttpGet]
        public IActionResult CreateSlider()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSlider(CreateSliderDto createSliderDto)
        {
            await _sliderCollection.CreateSliderAsync(createSliderDto);
            return RedirectToAction("SliderList");
        }
        
        [HttpGet]
        public async Task<IActionResult> UpdateSlider(string  Id)
        {
            var value = await _sliderCollection.GetSliderByIdAsync(Id);
            return View(value);
        }
        
        [HttpPost]
        public async Task<IActionResult> UpdateSlider(UpdateSliderDto updateSliderDto)
        {
            await _sliderCollection.UpdateSliderAsync(updateSliderDto);
            return RedirectToAction("SliderList");
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteSlider(string Id)
        {
            await _sliderCollection.DeleteSliderAsync(Id);
            return RedirectToAction("SliderList");
        }

    }
}
