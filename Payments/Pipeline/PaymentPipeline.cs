namespace SolidOrderProcessor.Payments.Pipeline;
public class PaymentPipeline : IPaymentPipeline
{
    private readonly List<IPaymentStep> _steps;
    public PaymentPipeline(IEnumerable<IPaymentStep> steps)
    {
        _steps = steps.ToList();
    }
    public Task ExecuteAsync(decimal amount)
    {
        return ExecuteStepAsync(0, amount);
    }
    private Task ExecuteStepAsync(int index, decimal amount)
    {
        if (index >= _steps.Count)
        {
            return Task.CompletedTask;
        }
        return _steps[index].HandleAsync(amount,() => ExecuteStepAsync(index + 1, amount));
    }
}