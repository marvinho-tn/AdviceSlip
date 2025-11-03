namespace AdviceSlip.Api.Services;

public interface IAdviceSlipService
{
    Task<string> GetSlipAdviceAsync(string translation = "en");
}

public class AdviceSlipService(IAdviceSlipExternalService adviceSlipService, ILibreTranslateExternalService translateService) : IAdviceSlipService
{
    public async Task<string> GetSlipAdviceAsync(string translation = "en")
    {
        var result = await adviceSlipService.GetAdviceAsync();

        if(translation == "en")
            return result.Slip.Advice;
        
        var request = new LibretTranslateRequest(result.Slip.Advice, "en", translation);

        return (await translateService.TranslateAsync(request)).TranslatedText;
    }
}