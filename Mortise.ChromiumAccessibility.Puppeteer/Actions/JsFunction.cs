using Mortise.BrowserAccessibility;
using Tenon.Serialization.Abstractions;
using Tenon.Serialization.Json;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public sealed class JsFunction() : IFunction
{
    private readonly ISerializer _serializer = new SystemTextJsonSerializer();

    public string Name { get; set; }

    public dynamic Parameter { get; set; }

    public override string ToString()
    {
        var hasParameter = !string.IsNullOrEmpty(Parameter?.ToString());
        return hasParameter
            ? "async()=>{const pluginResult =await tenon_call_plugin(\"" + Name +
              "\"," + _serializer.SerializeObject(Parameter) + ");return pluginResult;}"
            : "async()=>{const pluginResult =await tenon_call_plugin(\"" + Name +
              "\");return pluginResult;}";
    }
}