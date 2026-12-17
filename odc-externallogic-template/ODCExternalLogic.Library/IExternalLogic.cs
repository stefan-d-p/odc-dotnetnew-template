using OutSystems.ExternalLibraries.SDK;

namespace ODCExternalLogicNs;

[OSInterface(
    Name = "ODCLibraryName",
    Description = "Sample template action")]
public interface IExternalLogic
{
    /// <summary>
    /// Sample ODC server action
    /// </summary>
    /// <param name="message">Any text that will be echoed back</param>
    /// <returns>The message parameter</returns>
    [OSAction(
        Description = "Echoes back a message",
        ReturnName = "EchoMessage",
        ReturnType = OSDataType.Text)]
    string Echo(
        [OSParameter(
            DataType = OSDataType.Text,
            Description = "Message to echo back")]
        string message);
}
