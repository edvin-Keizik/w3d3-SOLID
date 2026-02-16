using SOLID.BusinessLogic.Pipeline;
using SOLID.BusinessLogic.Pipeline.Steps;
using SOLID.Contracts;

public static class PaymentPipelineFactory
{
    public static PaymentPipeline Create(IPaymentStrategy strategy, IOrderValidator validator, IOrderEventPublisher eventPublisher)
    {
        var pipeline = new PaymentPipeline();

        pipeline.AddStep(new PaymentValidationStep(validator));
        pipeline.AddStep(new PaymentExecutionStep(strategy));
        pipeline.AddStep(new PaymentAuditStep());
        pipeline.AddStep(new PaymentNotifierStep(eventPublisher));

        return pipeline;
    }
}