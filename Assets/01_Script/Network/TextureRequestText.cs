using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TextureRequestText : MonoBehaviour
{
    //url : is address that has data we wanted
    [SerializeField] private string _url = "https://www.google.com";
    [SerializeField] private RawImage _rawImage;

    private void Start()
    {
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        //HTTP is Protocol about Request -> Response

        //create request object for send to above address
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);

        //send request(waiting for response)
        yield return request.SendWebRequest();

        //check reason about fail
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Cannot take data : {request.result}, Error : {request.error}");
            yield break;
        }

        //check data taken from response
        Debug.Log(request.downloadHandler.text);
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);
        _rawImage.SetNativeSize();
    }
}
