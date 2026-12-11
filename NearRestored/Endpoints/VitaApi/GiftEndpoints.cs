using Bunkum.Core;
using Bunkum.Core.Endpoints;
using Bunkum.Protocols.Http;
using NearRestored.Types.Requests;
using NearRestored.Types.Responses;

namespace NearRestored.Endpoints.VitaApi;

public class GiftEndpoints: EndpointGroup
{
    [GiftApiEndpoint("func/get_multi_gift_list", HttpMethods.Post)]
    public EmptyResponse GetGiftList(RequestContext context, GiftListRequest body)
    {
        return new EmptyResponse();
    }

    [GiftApiEndpoint("sec/put_gift", HttpMethods.Post)]
    public EmptyResponse UploadGift(RequestContext context, byte[] body)
    {
        // todo: actually deserialize request body. problem is that it contains an xml document AND a png
        
        return new EmptyResponse();
    }
}