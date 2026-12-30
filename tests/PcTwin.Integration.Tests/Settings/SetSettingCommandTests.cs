using PcTwin.Storage.Settings;

namespace PcTwin.Integration.Tests.Settings;

public class SetSettingCommandTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ToArguments_EverySetting_IsUnderstoodByTheService(bool isEnabled)
    {
        foreach (var setting in Enum.GetValues<ServiceSetting>())
        {
            var command = new SetSettingCommand(setting, isEnabled);

            Assert.Equal(command, SetSettingCommand.TryParse(command.ToArguments()));
        }
    }

    [Theory]
    [InlineData("set history")]
    [InlineData("set history ON")]
    [InlineData("set 0 on")]
    [InlineData("set other on")]
    [InlineData("set history on more")]
    [InlineData("get history on")]
    public void TryParse_AnythingElse_IsRefused(string arguments) =>
        Assert.Null(SetSettingCommand.TryParse(arguments.Split(' ')));
}
