using DatabaseMastery.TransportMongoDb.Dtos.OfferDtos;
using DatabaseMastery.TransportMongoDb.Services.OfferService;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseMastery.TransportMongoDb.Controllers
{
    public class OfferController : Controller
    {
        private readonly IOfferService  _offerCollection;

        public OfferController(IOfferService offerCollection)
        {
            _offerCollection = offerCollection;
        }
        
        public async Task<IActionResult> OfferList()
        {
            var value =await  _offerCollection.GetAllOfferAsync();
            return View(value);
        }
        
        [HttpGet]
        public IActionResult CreateOffer()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOffer(CreateOfferDto createOfferDto)
        {
            await _offerCollection.CreateOfferAsync(createOfferDto);
            return RedirectToAction("OfferList");
        }
        
        [HttpGet]
        public async Task<IActionResult> UpdateOffer(string  Id)
        {
            var value = await _offerCollection.GetOfferByIdAsync(Id);
            return View(value);
        }
        
        [HttpPost]
        public async Task<IActionResult> UpdateOffer(UpdateOfferDto updateOfferDto)
        {
            await _offerCollection.UpdateOfferAsync(updateOfferDto);
            return RedirectToAction("OfferList");
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteOffer(string Id)
        {
            await _offerCollection.DeleteOfferAsync(Id);
            return RedirectToAction("OfferList");
        }

    }
}
