using Refit;

namespace AdviceSlip.Lib.Services;

public record LibretTranslateRequest(string Q, string Source, string Target);

public record LibretTranslateResponse(string TranslatedText);

public interface ILibreTranslateExternalService
{
    [Post("/translate")]
    public Task<LibretTranslateResponse> TranslateAsync(LibretTranslateRequest request);
}