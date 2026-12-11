using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;

public enum OperationType
{
    add,
    sub,
    mul,
    div,
}

public class UI_Calculator : MonoBehaviour
{
    [SerializeField] private string _url = "127.0.0.1:8000/calculate";
    [SerializeField] private TMP_InputField _number1Text;
    [SerializeField] private TMP_InputField _number2Text;
    [SerializeField] private TextMeshProUGUI _resultText;

    private int _number1;
    private int _number2;

    public void Calculate(int operationType)
    {
        if (!TryGetInputValues()) return;
        if (Enum.TryParse(operationType.ToString(), out OperationType type))
        {
            string finalUrl = $"{_url}/{type.ToString()}?number1={_number1}&number2={_number2}";
            Debug.Log(finalUrl);
            StartCoroutine(Calculate_Coroutine(finalUrl));
        }
    }

    private IEnumerator Calculate_Coroutine(string url)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Cannot take text data : {request.result}, Error : {request.error}");
            yield break;
        }

        string result = request.downloadHandler.text;
        JObject resultObject = JObject.Parse(result);
        _resultText.text = "<color=#0F00F0>" + resultObject["result"]?.ToString() + "</color>";
    }

    private bool TryGetInputValues()
    {
        if (!int.TryParse(_number1Text.text, out _number1))
        {
            Debug.LogError("Can't parse number 1 value");
            return false;
        }

        if (!int.TryParse(_number2Text.text, out _number2))
        {
            Debug.LogError("Can't parse number 2 value");
            return false;
        }

        return true;
    }
}