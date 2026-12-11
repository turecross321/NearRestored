using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

[XmlRoot("near")]
public class ContentStatisticsRequest
{
    [XmlElement("position")] public required PositionRequest Position { get; set; }
    [XmlElement("list")] public required ListSettings ListSettings { get; set; }
}