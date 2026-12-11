using System.Collections.Concurrent;
using System.Xml.Serialization;
using Bunkum.Core.Responses.Serialization;
using Bunkum.Listener.Protocol;

namespace NearRestored;

public class NearXmlSerializer: BunkumXmlSerializer
{
    static NearXmlSerializer()
    {
        Namespaces.Add("", "");
    }
    
    private static readonly XmlSerializerNamespaces Namespaces = new();
    private static readonly ConcurrentDictionary<Type, XmlSerializer> SerializerCache = new();
    
    private static XmlSerializer GetOrCreateSerializer(Type type)
    {
        if (SerializerCache.TryGetValue(type, out XmlSerializer? serializer))
            return serializer;
        
        serializer = new XmlSerializer(type);
        SerializerCache.TryAdd(type, serializer);
        
        return serializer;
    }
    
    /// <inherit-doc/>
    public string[] ContentTypes { get; } =
    {
        ContentType.Xml,
    };
    
    /// <inherit-doc/>
    public byte[] Serialize(object data)
    {
        using MemoryStream stream = new();
        using BunkumXmlTextWriter writer = new(stream);

        XmlSerializer serializer = GetOrCreateSerializer(data.GetType());
        serializer.Serialize(writer, data, Namespaces);

        return stream.ToArray();
    }
}