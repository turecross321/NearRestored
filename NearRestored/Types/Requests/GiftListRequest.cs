using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

[XmlRoot(ElementName = "near")]
public class GiftListRequest: NearRequest
{
    [XmlArray("list")] [XmlArrayItem("user")] public required UserRequest[] Users { get; set; }
}