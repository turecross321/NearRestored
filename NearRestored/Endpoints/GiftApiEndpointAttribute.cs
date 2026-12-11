using Bunkum.Protocols.Http;

namespace NearRestored.Endpoints;

public class GiftApiEndpointAttribute: HttpEndpointAttribute
{
    private const string BaseRoute = "/gift/";
    
    public GiftApiEndpointAttribute(string route, HttpMethods method = HttpMethods.Get, string contentType = Bunkum.Listener.Protocol.ContentType.Xml) : base(BaseRoute + route, method, contentType)
    {
    }

    public GiftApiEndpointAttribute(string route, string contentType) : base(BaseRoute + route, contentType)
    {
    }

    public GiftApiEndpointAttribute(string route, string contentType, HttpMethods method) : base(BaseRoute + route, contentType, method)
    {
    }
}