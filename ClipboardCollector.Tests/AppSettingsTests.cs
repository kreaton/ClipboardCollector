namespace ClipboardCollector.Tests;

public sealed class AppSettingsTests : IDisposable
{
    private readonly TempFolder _temp = new();
    public void Dispose() => _temp.Dispose();

    [Fact]
    public void Saved_settings_come_back()
    {
        var file = _temp.File(@"new folder\settings.json");
        new AppSettings { AutoCapture = false, ShowPreview = true, Left = -5.5, LastSaveDirectory = @"C:\x" }.Save(file);

        var loaded = AppSettings.Load(file);
        Assert.False(loaded.AutoCapture);
        Assert.True(loaded.ShowPreview);
        Assert.Equal(-5.5, loaded.Left);
        Assert.Null(loaded.Top);
        Assert.Equal(@"C:\x", loaded.LastSaveDirectory);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("{ not json")]
    [InlineData("null")]
    public void A_missing_or_damaged_file_gives_the_defaults(string? content)
    {
        var file = _temp.File("settings.json");
        if (content != null) File.WriteAllText(file, content);

        var loaded = AppSettings.Load(file);
        Assert.True(loaded.AutoCapture);
        Assert.Equal(820, loaded.Width);
    }
}
