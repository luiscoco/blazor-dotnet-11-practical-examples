namespace Example;
public class FeatureFlags(IConfiguration config)
{
    public bool NewCheckout => config.GetValue<bool>("Features:NewCheckout");
}
