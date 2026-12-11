using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

public class UserRequest
{
    [XmlAttribute("jid")] public string Jid { get; set; }
}