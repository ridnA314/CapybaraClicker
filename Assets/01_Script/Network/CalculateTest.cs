using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class CalculateTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://127.0.0.1:8000/calculate";
    [SerializeField] private string _operation = "add"; // add, sub, mul, div
    [SerializeField] private int _number1 = 30;
    [SerializeField] private int _number2 = 20;

    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        //HTTP is Protocol about Request -> Response
        string finalUrl = $"{_url}/{_operation}?number1={_number1}&number2={_number2}";

        //create request object for send to above address
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);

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