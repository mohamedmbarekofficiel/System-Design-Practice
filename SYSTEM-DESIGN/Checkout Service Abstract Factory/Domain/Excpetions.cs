public sealed class UnsupportedRegionException(RegionCode region)
    : Exception($"Region '{region}' is not supported.");

public sealed class UnsupportedPaymentMethodException(RegionCode region, PaymentMethodKind kind)
    : Exception($"Payment method '{kind}' is not available in region '{region}'.");

public sealed class PaymentDeclinedException(string reason) : Exception(reason);