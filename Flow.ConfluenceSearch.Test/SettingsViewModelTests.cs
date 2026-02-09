using Flow.ConfluenceSearch.Settings;
using Shouldly;

namespace Flow.ConfluenceSearch.Test;

public class SettingsViewModelTests
{
    [Fact]
    public void DefaultSpaces_RemovesEmptyAndTrimWhitespace()
    {
        var settings = new PluginSettings();
        var viewModel = new SettingsViewModel(settings);

        viewModel.DefaultSpaces = " SPACE1, ,SPACE2 ,,  SPACE3 ";

        settings.DefaultSpaces.ShouldBe(["SPACE1", "SPACE2", "SPACE3"]);
    }
}
