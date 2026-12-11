using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

[XmlRoot(ElementName = "near")]
public class NeighborRequest: NearRequest
{
    [XmlElement("position")] public required PositionRequest Position { get; set; }
    [XmlElement("search")] public required SearchRequest Search { get; set; }
}