using System.Xml.Serialization;

namespace NearRestored.Types.Responses;

[XmlRoot(ElementName = "near")]
public class StatusResponse
{
    [XmlAttribute("status")] public string Status { get; set; } = "alive";
    [XmlElement("near-fqdn")] public string NearFqdn { get; set; } = "near.ture.fish"; // todo: move to config
    [XmlElement("gift-fqdn")] public string GiftFqdn { get; set; } = "near.ture.fish";
}