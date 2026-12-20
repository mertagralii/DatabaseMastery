using DatabaseMastery.TransportMongoDb.Services.OfferService;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseMastery.TransportMongoDb.ViewComponents.DefaultComponents;

public class _DefaultOfferComponentPartial : ViewComponent
{
    private readonly IOfferService  _offerCollection;

    public _DefaultOfferComponentPartial(IOfferService offerCollection)
    {
        _offerCollection = offerCollection;
    }
    
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var value =await  _offerCollection.GetAllOfferAsync();
        return View(value);
    }
    
}