#r "Newtonsoft.Json"

using System.Net;
using Newtonsoft.Json;

public static async Task<IActionResult> Run(HttpRequest req, ILogger log)
{
    log.LogInformation("C# HTTP trigger function processed a request.");

    string name = req.Query["name"];

    if (string.IsNullOrEmpty(name))
    {
        // Try to get name from request body
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        dynamic data = JsonConvert.DeserializeObject(requestBody);
        name = data?.name;
    }

    string responseMessage = string.IsNullOrEmpty(name)
        ? "Please pass a name in the query string or in the request body"
        : $"Hello, {name}! This HTTP-triggered function executed successfully.";

    return new OkObjectResult(responseMessage);
}
