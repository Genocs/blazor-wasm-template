namespace Genocs.BlazorWasm.Template.Infrastructure.ApiClient;

public interface IApiService
{
    /// <summary>
    /// Uses asynchronous buffering for browser-backed HTTP response streams.
    /// </summary>
    bool ReadResponseAsString { get; set; }
}