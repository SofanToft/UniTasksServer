namespace Server.Models;

public class MedicalConversion
{
    public string FromUnit { get; set; } = string.Empty;
    public string ToUnit { get; set; } = string.Empty;
    public double Value { get; set; }
    public double Result { get; set; }
    public string Formula { get; set; } = string.Empty;
}
