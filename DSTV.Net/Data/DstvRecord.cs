using DSTV.Net.Contracts;
using DSTV.Net.Enums;
using System.Globalization;
using System.Text;

namespace DSTV.Net.Data;

/// <summary>
///     The DSTV structure contents.
/// </summary>
public record DstvRecord : IDstv
{
    /// <summary>
    ///     All the elements in the structure.
    /// </summary>
    public IEnumerable<DstvElement> Elements { get; init; } = new List<DstvElement>();

    public string ToSvg()
    {
        var tmpCulture = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-GB");
            return
                @$"<svg viewbox=""0 0 {Header?.Length} {Header?.ProfileHeight}"" width=""{Header?.Length}"" height=""{Header?.ProfileHeight}"" xmlns=""http://www.w3.org/2000/svg"">{string.Concat(Elements.OrderByDescending(d => d is Contour).Select(d => d.ToSvg()))}</svg>";
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = tmpCulture;
        }
    }

    /// <summary>
    ///     All the (basic) header information.
    /// </summary>
    public IDstvHeader? Header { get; init; }

    public string ToNc()
    {
        var sb = new StringBuilder();
        sb.AppendLine(Constants.StartOfFile);
        sb.Append(Header?.ToNc());

        var locatedTypesElements = Elements
            .OfType<LocatedElement>()
            .OrderBy(e => e.XCoord)
            .GroupBy(e => e.GetType())
            .ToDictionary(
                g => g.Key,
                g => g.GroupBy(e => e.FlCode, StringComparer.Ordinal)
                      .ToDictionary(gc => gc.Key, gc => gc.ToList(), StringComparer.Ordinal)
            );

        // Update this part to support other type of elements
        foreach ( (var type, var locatedElements) in locatedTypesElements)
        {
            foreach (var key in new[] { "o", "v", "u", "h" })
            {
                if (locatedElements.TryGetValue(key, out var oElements))
                {
                    sb.AppendLine(ContourType.BO.ToString());
                    foreach (var element in oElements)
                    {
                        sb.AppendLine(element.ToNc());
                    }
                }
            }
        }

        sb.Append(Constants.EndOfFile);
        return sb.ToString();
    }
}