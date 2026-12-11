using Bunkum.Core;
using Bunkum.Core.Endpoints;
using NearRestored.Types.Responses;

namespace NearRestored.Endpoints.VitaApi;

public class StatusEndpoints: EndpointGroup
{
    [NearApiEndpoint("status")]
    public StatusResponse NearResponse(RequestContext context) => new();
}