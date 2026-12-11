using Bunkum.Core;
using NearRestored;

BunkumConsole.AllocateConsole();

using NearServer server = new();
server.Start();

await Task.Delay(-1);