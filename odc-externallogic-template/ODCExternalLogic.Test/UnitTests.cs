namespace ODCExternalLogicNs.Test;

public class ExternalLogicTests
{
    private readonly IExternalLogic _actions = new ExternalLogic();

    [Test]
    public void Echo_Returns_Successful()
    {
        string message = "Pingback";
        var result = _actions.Echo(message);
        Assert.That(result, Is.EqualTo(message));
    }
}
