using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

public class GiftRequest
{
    [XmlAttribute("slot")] public required int Slot { get; set; }
    [XmlAttribute("npcommid")] public required string NpComId { get; set; }
    [XmlAttribute("giftid")] public required int GiftId { get; set; }
    [XmlAttribute("titleid")] public required string TitleId { get; set; }
    [XmlAttribute("iconsize")] public required int IconSize { get; set; }
    [XmlAttribute("datasize")] public required int DataSize { get; set; }
    [XmlAttribute("limited")] public required bool Limited { get; set; }
    [XmlAttribute("qty")] public required int Qty { get; set; } // todo: absolutely no idea what this is
    [XmlAttribute("expire")] public required DateTimeOffset ExpiryDate { get; set; }
    
    [XmlElement("condition")] public required string Condition { get; set; }
    [XmlElement("info")] public required string Info { get; set; }
}