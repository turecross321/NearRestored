using System.Xml.Serialization;
using NearRestored.Types.Enums;

namespace NearRestored.Types;

public class ListSettings
{
    [XmlAttribute("max")] public required int Take { get; set; }
    [XmlAttribute("sort")] public required OrderType OrderType { get; set; }
    [XmlAttribute("start")] public required int Skip { get; set; }
    [XmlAttribute("type")] public required NearContentType ContentType { get; set; }
}