using System.Net;
using Bunkum.Core;
using Bunkum.Core.Endpoints;
using Bunkum.Core.Responses;
using Bunkum.Protocols.Http;
using NearRestored.Types.Requests;
using NearRestored.Types.Responses;

namespace NearRestored.Endpoints.VitaApi;

public class LocationEndpoints: EndpointGroup
{
    [NearApiEndpoint("sec/post_location", HttpMethods.Post)]
    public EmptyResponse PostLocation(RequestContext context, UploadLocationRequest body)
    {
        return new EmptyResponse();
    }

    [NearApiEndpoint("sec/get_user_location", HttpMethods.Post)]
    public EmptyResponse GetUserLocation(RequestContext context, UserLocationRequest body)
    {
        return new EmptyResponse();
    }
    
    [NearApiEndpoint("sec/search_neighbor", HttpMethods.Post)]
    public EmptyResponse SearchNeighbor(RequestContext context, NeighborRequest body)
    {
        return new EmptyResponse();
    }
}