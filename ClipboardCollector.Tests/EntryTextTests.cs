namespace ClipboardCollector.Tests;

public class EntryTextTests
{
    private static readonly string NL = Environment.NewLine;

    [Theory]
    [InlineData("")]
    [InlineData("  \r\n ")]
    public void The_first_entry_has_no_separator(string current) =>
        Assert.Equal("hello" + NL, EntryText.ToAppend(current, "hello"));

    [Theory]
    [InlineData("one")]
    [InlineData("one\r\n")]
    [InlineData("one\r\n\r\n")]
    public void Entries_are_separated_by_a_rule_with_a_blank_line_above(string current) =>
        Assert.Equal($"one{NL}{NL}---{NL}{NL}two{NL}", current + EntryText.ToAppend(current, "two"));

    [Fact]
    public void A_rule_that_is_already_there_is_not_repeated() =>
        Assert.Equal(NL + NL + "two" + NL, EntryText.ToAppend("one\r\n\r\n---", "two"));

    [Fact]
    public void Line_endings_become_the_same_and_trailing_space_goes() =>
        Assert.Equal($"a{NL}b{NL}c{NL}", EntryText.ToAppend("", "a\nb\r\nc \n\n"));

    [Fact]
    public void The_separator_never_turns_the_entry_above_into_a_heading()
    {
        var text = EntryText.ToAppend("", "one");
        text += EntryText.ToAppend(text, "two");
        var html = MarkdownHtml.ToHtml(text, "t", forPrint: false);
        Assert.DoesNotContain("<h2", html);
        Assert.Contains("<hr", html);
    }
}
