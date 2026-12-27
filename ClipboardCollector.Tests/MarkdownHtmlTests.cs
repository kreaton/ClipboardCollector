namespace ClipboardCollector.Tests;

public class MarkdownHtmlTests
{
    [Fact]
    public void Copied_html_is_shown_as_text_and_never_runs()
    {
        var html = MarkdownHtml.ToHtml("<script>alert(1)</script>\n\nhi <img src=x onerror=alert(1)>", "t", forPrint: false);
        Assert.DoesNotContain("<script", html);
        Assert.DoesNotContain("<img", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Fact]
    public void The_title_is_encoded() =>
        Assert.Contains("<title>a &lt;b&gt; &amp; c</title>", MarkdownHtml.ToHtml("", "a <b> & c", forPrint: false));

    [Fact]
    public void Single_line_breaks_are_kept() =>
        Assert.Contains("<br", MarkdownHtml.ToHtml("one\ntwo", "t", forPrint: false));

    [Fact]
    public void Only_the_preview_follows_the_dark_theme()
    {
        Assert.Contains("prefers-color-scheme: dark", MarkdownHtml.ToHtml("x", "t", forPrint: false));
        Assert.DoesNotContain("prefers-color-scheme: dark", MarkdownHtml.ToHtml("x", "t", forPrint: true));
    }
}
