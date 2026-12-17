using System;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

// Static Class that Send request at Game API
// And return ServerResponse
public class ServerApi
{
    // Address of Server
    private const string BaseUrl = "http://localhost:8000";//"http://127.0.0.1:8000"

    // UniTask is that library that task tuned at unity
    // - use struct instead of class -> do not allocate memory heap
    // - exist several async function for unity event cycle
    public async static UniTask<ServerResponse> GetAsync(string path, string accessToken = null)
    {
        // 1. Make Final Url by combining address and path
        string finalUrl = BaseUrl + path;

        // 2. Make GET request
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            // 3. Send request made above (must wait because async function)
            try
            {
                await request.SendWebRequest();
            }
            catch (Exception e)
            {
                Debug.LogError($"failed server request : {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public async static UniTask<ServerResponse> PostAsync(string path, string json, string accessToken = null)
    {
        // 1. Make Final Url by combining address and path
        string finalUrl = BaseUrl + path;

        // 2. Make POST request
        using (UnityWebRequest request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            // 3. Send request made above (must wait because async function)
            try
            {
                await request.SendWebRequest();
            }
            catch (Exception e)
            {
                Debug.LogError($"failed server request : {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}