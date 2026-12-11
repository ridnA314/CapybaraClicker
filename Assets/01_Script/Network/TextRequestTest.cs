using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// Goal : Take Text Served from Web(HTTP)
public class TextRequestTest : MonoBehaviour
{
    //url : is address that has data we wanted
    [SerializeField] private string _url = "https://www.google.com";

    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        //HTTP is Protocol about Request -> Response

        //create request object for send to above address
        UnityWebRequest request = UnityWebRequest.Get(_url);

        //send request(waiting for response)
        yield return request.SendWebRequest();

        //check reason about fail
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Cannot take text data : {request.result}, Error : {request.error}");
            yield break;
        }

        //response code about HTTP request
        //400~ : my fault 
        //500~ : your fault
        Debug.Log(request.responseCode);

        //check data taken from response
        Debug.Log(request.downloadHandler.text);
    }
}