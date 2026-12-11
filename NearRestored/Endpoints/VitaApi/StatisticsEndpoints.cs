using Bunkum.Core;
using Bunkum.Core.Endpoints;
using Bunkum.Protocols.Http;
using NearRestored.Types.Requests;
using NearRestored.Types.Responses;

namespace NearRestored.Endpoints.VitaApi;

public class StatisticsEndpoints: EndpointGroup
{
    [NearApiEndpoint("sec/get_local_contents_statistics", HttpMethods.Post)]
    public EmptyResponse GetContentStatistics(RequestContext context, ContentStatisticsRequest body)
    {
        return new EmptyResponse();
    }
}