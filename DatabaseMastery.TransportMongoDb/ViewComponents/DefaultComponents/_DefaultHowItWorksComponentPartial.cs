using DatabaseMastery.TransportMongoDb.Services.HowItWorksStepServices;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseMastery.TransportMongoDb.ViewComponents.DefaultComponents;

public class _DefaultHowItWorksComponentPartial : ViewComponent
{
    private readonly IHowItWorksStepService _howItWorksStepService;

    public _DefaultHowItWorksComponentPartial(IHowItWorksStepService howItWorksStepService)
    {
        _howItWorksStepService = howItWorksStepService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var values = await _howItWorksStepService.GetAllHowItWorksStepAsync();
        return View(values);
    }
}
