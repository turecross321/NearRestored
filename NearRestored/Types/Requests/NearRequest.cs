using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

[XmlRoot(ElementName = "near")]
public class NearRequest
{
    [XmlAttribute("platform")] public required string Platform { get; set; }
    [XmlAttribute("sv")] public required string LanguageVersion { get; set; } // todo: this probably only works with swedish. probably just remove this
    
    [XmlElement("ticket")] public string? NpTicket { get; set; }
    [XmlElement("ticketjid")] public string? NpTicketJid { get; set; }
}