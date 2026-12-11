using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

public class PositionRequest
{
    [XmlAttribute("date")] public DateTimeOffset Date { get; set; }
    [XmlAttribute("lat")] public float Latitude { get; set; }
    [XmlAttribute("long")] public float Longitude { get; set; }
}