using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

[XmlRoot("near")]
public class UploadPlayLogRequest: NearRequest
{
    [XmlArray("positions")] [XmlArrayItem("position")] public required PositionRequest[] Positions { get; set; }
    [XmlArray("contents")] [XmlArrayItem("content")] public required ContentRequest[] Contents { get; set; }
}