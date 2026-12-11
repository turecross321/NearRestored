using Bunkum.Core;
using Bunkum.Core.Endpoints;
using Bunkum.Protocols.Http;
using NearRestored.Types.Requests;
using NearRestored.Types.Responses;

namespace NearRestored.Endpoints.VitaApi;

public class GeoPlayLogEndpoints: EndpointGroup
{
    [NearApiEndpoint("sec/post_geo_play_log", HttpMethods.Post)]
    public EmptyResponse UploadPlayLog(RequestContext context, UploadPlayLogRequest body)
    {
        return new EmptyResponse();
    }
}