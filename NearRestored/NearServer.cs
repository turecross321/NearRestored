using System.Reflection;
using Bunkum.Core;
using Bunkum.Core.Responses.Serialization;
using Bunkum.Protocols.Http;
using NotEnoughLogs;

namespace NearRestored;

public class NearServer : IDisposable
{
    public BunkumHttpServer Server { get; }
    public Logger Logger => Server.Logger;

    public NearServer(BunkumHttpListener? listener = null)
    {
        Server = new BunkumHttpServer();
        if (listener != null)
            Server.UseListener(listener);
        
        Server.DiscoverEndpointsFromAssembly(Assembly.GetExecutingAssembly());
        Server.AddSerializer(new NearXmlSerializer());
    }
    
    /// <summary>
    /// Starts the server. Does not block for you - to do so you must call <c>Task.Delay(-1)</c> 
    /// </summary>
    public virtual void Start()
    {
        Server.Start();
    }

    /// <summary>
    /// Triggers the server to stop accepting new connections and dispose Bunkum's internal objects.
    /// </summary>
    public virtual void Stop()
    {
        Server.Stop();
    }
    
    public void Dispose()
    {
        Logger.Dispose();
        GC.SuppressFinalize(this);
    }
}