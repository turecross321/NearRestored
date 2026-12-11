using Bunkum.Protocols.Http;

namespace NearRestored.Endpoints;

public class NearApiEndpointAttribute: HttpEndpointAttribute
{
    private const string BaseRoute = "/near/";
    
    public NearApiEndpointAttribute(string route, HttpMethods method = HttpMethods.Get, string contentType = Bunkum.Listener.Protocol.ContentType.Xml) : base(BaseRoute + route, method, contentType)
    {
    }

    public NearApiEndpointAttribute(string route, string contentType) : base(BaseRoute + route, contentType)
    {
    }

    public NearApiEndpointAttribute(string route, string contentType, HttpMethods method) : base(BaseRoute + route, contentType, method)
    {
    }
}