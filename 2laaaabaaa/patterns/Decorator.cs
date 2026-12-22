namespace _2laaaabaaa.patterns
{
    public abstract class DeliverySystem
    {
        public abstract decimal Cost { get; }
        public abstract string Description { get; }
    }

    public class CourierDelivery : DeliverySystem
    {
        public override decimal Cost => 300m;
        public override string Description => "Курьерская доставка (2 дня)";
    }

    public class PostDelivery : DeliverySystem
    {
        public override decimal Cost => 150m;
        public override string Description => "Почтовая доставка (7 дней)";
    }

    public abstract class DeliveryDecorator : DeliverySystem
    {
        protected readonly DeliverySystem _wrapped;
        protected DeliveryDecorator(DeliverySystem wrapped) => _wrapped = wrapped;
    }

    public class ExpressDecorator : DeliveryDecorator
    {
        public ExpressDecorator(DeliverySystem w) : base(w) { }
        public override decimal Cost => _wrapped.Cost + 500m;
        public override string Description => _wrapped.Description + " + Экспресс (сегодня)";
    }

    public class InsuranceDecorator : DeliveryDecorator
    {
        public InsuranceDecorator(DeliverySystem w) : base(w) { }
        public override decimal Cost => _wrapped.Cost + 1000m;
        public override string Description => _wrapped.Description + " + Страхование груза";
    }
}