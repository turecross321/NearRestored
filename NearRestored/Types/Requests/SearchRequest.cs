using System.Xml.Serialization;

namespace NearRestored.Types.Requests;

public class SearchRequest
{
    [XmlElement("max")] public int Take { get; set; }
    [XmlElement("range")] public int Range { get; set; }
}