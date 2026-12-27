namespace ClipboardCollector;

/// <summary>Works out what to add to the collection for a new entry.</summary>
internal static class EntryText
{
    /// <summary>The separator (if the collection isn't empty) and the entry, ready to append to <paramref name="current"/>.</summary>
    public static string ToAppend(string current, string text)
    {
        var prefix = "";
        var trimmed = current.TrimEnd();
        if (trimmed.Length > 0)
        {
            // Separate entries with a Markdown rule. It needs a blank line above, or Markdown
            // would read the "---" as underlining the previous line into a heading.
            var trailing = current.Substring(current.TrimEnd('\r', '\n').Length);
            var newlines = trailing.Count(c => c == '\n');
            prefix = new string('\n', Math.Max(0, 2 - newlines)).Replace("\n", Environment.NewLine);
            if (!trimmed.EndsWith("---"))
                prefix += "---" + Environment.NewLine + Environment.NewLine;
        }

        // Normalise line endings so the TextBox and the saved file agree
        var normalised = text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine).TrimEnd();
        return prefix + normalised + Environment.NewLine;
    }
}