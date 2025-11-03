using Refit;

namespace AdviceSlip.Lib.Services;

public record SlipAdviceResponse(SlipAdviceResponse.AdviceSlip Slip)
{
    
    public record AdviceSlip(int Id, string Advice);
};

public interface IAdviceSlipExternalService
{
    [Get("/advice")]
    Task<SlipAdviceResponse> GetAdviceAsync();
}