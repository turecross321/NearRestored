using System.Xml.Serialization;
using NearRestored.Types.Enums;

namespace NearRestored.Types.Requests;

public class ContentRequest
{
    [XmlAttribute("id")] public required string TitleId { get; set; }
    [XmlAttribute("level")] public required int Level { get; set; }
    [XmlAttribute("type")] public required NearContentType ContentType { get; set; }
}