using DentalClinic.Web.Data;

namespace DentalClinic.Web.Pages.Admin;

/// <summary>Lists as staff write them in one text box: a line for each item, and "|" between its parts.</summary>
public static class Lines
{
  public static string Write(IEnumerable<string> items) => string.Join('\n', items);

  public static string Write(IEnumerable<Line> items) => Write(items.Select(i => $"{i.Title} | {i.Text}"));

  public static string Write(IEnumerable<CompareRow> rows) =>
    Write(rows.Select(r => $"{r.Label} | {r.Implant} | {r.Bridge} | {r.PartialDenture}"));

  public static List<string> Read(string? text) =>
    [.. (text ?? "").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)];

  /// <summary>Null when a line doesn't have both parts.</summary>
  public static List<Line>? ReadPairs(string? text) => ReadParts(text, 2)?.ConvertAll(p => new Line(p[0], p[1]));

  public static List<CompareRow>? ReadRows(string? text) => ReadParts(text, 4)?.ConvertAll(p => new CompareRow(p[0], p[1], p[2], p[3]));

  private static List<string[]>? ReadParts(string? text, int count)
  {
    var lines = Read(text).ConvertAll(line => line.Split('|', count, StringSplitOptions.TrimEntries));
    return lines.TrueForAll(parts => parts.Length == count && !parts.Contains("")) ? lines : null;
  }
}
