using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

[XmlRoot(ElementName = "near")]
public class UploadLocationRequest: NearRequest
{
    [XmlArray("positions")] [XmlArrayItem("position")] public required PositionRequest[] Positions { get; set; }
    [XmlArray("tags")] [XmlArrayItem("tag")] public required string[] Tags { get; set; }
    [XmlElement("info")] public required string Info { get; set; } // todo: genuinely no idea what this is
}