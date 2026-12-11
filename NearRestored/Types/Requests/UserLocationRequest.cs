using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

[XmlRoot("near")]
public class UserLocationRequest : NearRequest
{
    [XmlArray("list")] [XmlArrayItem("user")] public required UserRequest[] Users { get; set; }
}