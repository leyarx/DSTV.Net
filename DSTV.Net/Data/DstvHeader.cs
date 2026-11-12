using DSTV.Net.Contracts;
using DSTV.Net.Enums;
using System.Globalization;
using System.Text;

namespace DSTV.Net.Data;

public record DstvHeader : IDstvHeader
{
    public string? OrderIdentification { get; set; }
    public string? DrawingIdentification { get; set; }
    public string? PhaseIdentification { get; set; }
    public string? PieceIdentification { get; set; }
    public string? SteelQuality { get; set; }
    public int QuantityOfPieces { get; set; }
    public string? Profile { get; set; }
    public CodeProfile CodeProfile { get; set; }
    public double Length { get; set; }
    public double? SawLength { get; set; }
    public double ProfileHeight { get; set; }
    public double FlangeWidth { get; set; }
    public double FlangeThickness { get; set; }
    public double WebThickness { get; set; }
    public double Radius { get; set; }
    public double WeightByMeter { get; set; }
    public double PaintingSurfaceByMeter { get; set; }
    public double WebStartCut { get; set; }
    public double WebEndCut { get; set; }
    public double FlangeStartCut { get; set; }
    public double FlangeEndCut { get; set; }
    public string? Text1InfoOnPiece { get; set; }
    public string? Text2InfoOnPiece { get; set; }
    public string? Text3InfoOnPiece { get; set; }
    public string? Text4InfoOnPiece { get; set; }

    public string ToNc()
    {
        var prefix = "  ";
        var culture = Constants.ParserCultureInfo;// CultureInfo.CreateSpecificCulture("en-GB");

        var sb = new StringBuilder();
        sb.AppendLine(prefix + OrderIdentification);
        sb.AppendLine(prefix + DrawingIdentification);
        sb.AppendLine(prefix + PhaseIdentification);
        sb.AppendLine(prefix + PieceIdentification);
        sb.AppendLine(prefix + SteelQuality);
        sb.AppendLine(prefix + QuantityOfPieces);
        sb.AppendLine(prefix + Profile);
        sb.AppendLine(prefix + CodeProfile);

        sb.AppendLine(prefix + Length.ToString("F2", culture) 
            + (SawLength.HasValue 
            ? "," + SawLength.Value.ToString("F2", culture)
            : string.Empty));
        sb.AppendLine(prefix + ProfileHeight.ToString("F2", culture));
        sb.AppendLine(prefix + FlangeWidth.ToString("F2", culture));
        sb.AppendLine(prefix + FlangeThickness.ToString("F2", culture));
        sb.AppendLine(prefix + WebThickness.ToString("F2", culture));
        sb.AppendLine(prefix + Radius.ToString("F2", culture));
        sb.AppendLine(prefix + WeightByMeter.ToString("F2", culture));
        sb.AppendLine(prefix + PaintingSurfaceByMeter.ToString("F2", culture));
        sb.AppendLine(prefix + WebStartCut.ToString("F2", culture));
        sb.AppendLine(prefix + WebEndCut.ToString("F2", culture));
        sb.AppendLine(prefix + FlangeStartCut.ToString("F2", culture));
        sb.AppendLine(prefix + FlangeEndCut.ToString("F2", culture));

        sb.AppendLine(prefix + Text1InfoOnPiece);
        sb.AppendLine(prefix + Text2InfoOnPiece);
        sb.AppendLine(prefix + Text3InfoOnPiece);
        sb.AppendLine(prefix + Text4InfoOnPiece);

        return sb.ToString();
    }
}