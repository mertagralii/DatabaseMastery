using DatabaseMastery.TransportMongoDb.Dtos.HowItWorksStepDtos;
using DatabaseMastery.TransportMongoDb.Services.HowItWorksStepServices;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseMastery.TransportMongoDb.Controllers
{
    public class HowItWorksStepController : Controller
    {
        private readonly IHowItWorksStepService _howItWorksStepService;

        public HowItWorksStepController(IHowItWorksStepService howItWorksStepService)
        {
            _howItWorksStepService = howItWorksStepService;
        }

        public async Task<IActionResult> HowItWorksStepList()
        {
            var values = await _howItWorksStepService.GetAllHowItWorksStepAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateHowItWorksStep()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHowItWorksStep(CreateHowItWorksStepDto createHowItWorksStepDto)
        {
            await _howItWorksStepService.CreateHowItWorksStepAsync(createHowItWorksStepDto);
            return RedirectToAction("HowItWorksStepList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHowItWorksStep(string id)
        {
            var value = await _howItWorksStepService.GetHowItWorksStepByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHowItWorksStep(UpdateHowItWorksStepDto updateHowItWorksStepDto)
        {
            await _howItWorksStepService.UpdateHowItWorksStepAsync(updateHowItWorksStepDto);
            return RedirectToAction("HowItWorksStepList");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteHowItWorksStep(string id)
        {
            await _howItWorksStepService.DeleteHowItWorksStepAsync(id);
            return RedirectToAction("HowItWorksStepList");
        }
    }
}
