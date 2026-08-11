namespace SolidOrderProcessor.Payments.Pipeline;
public interface IPaymentPipeline 
{
    Task ExecuteAsync(decimal amount);
}
