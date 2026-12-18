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

    /// <summary>
    /// Sample ODC server action that reads and creates a file through the File Storage SDK
    /// </summary>
    /// <param name="textFile">A UTF-8 text file</param>
    /// <returns>A new text file with the content converted to upper case</returns>
    [OSAction(
        Description = "Returns a copy of a text file with its content in upper case",
        ReturnName = "UpperCaseFile",
        ReturnType = OSDataType.File)]
    IOSFile ToUpperCase(
        [OSParameter(
            DataType = OSDataType.File,
            Description = "UTF-8 text file to convert")]
        IOSFile textFile);
}
