using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;
using UnityEngine.UI;

public enum OperationType
{
    Add,
    Sub,
    Mul,
    Div,
}

public class UI_Calculator : MonoBehaviour
{
    [SerializeField] private string _url = "127.0.0.1:8000/calculate";
    [SerializeField] private TMP_InputField _number1Text;
    [SerializeField] private TMP_InputField _number2Text;
    [SerializeField] private TextMeshProUGUI _resultText;

    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;

    private int _number1;
    private int _number2;

    private void Start()
    {
        if (_addButton != null)
        {
            _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        }

        if (_subButton != null)
        {
            _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        }

        if (_mulButton != null)
        {
            _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        }

        if (_divButton != null)
        {
            _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
        }
    }

    public async void OnOperationButtonClick(OperationType operationType)
    {
        if (!TryGetInputValues()) return;

        string finalUrl = $"{_url}/{operationType.ToString().ToLower()}?number1={_number1}&number2={_number2}";
        string result = await GetCalculate(finalUrl);
        _resultText.text = result;
    }

    private async Task<string> GetCalculate(string url)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        await request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Cannot take text data : {request.result}, Error : {request.error}");
            return null;
        }

        string result = request.downloadHandler.text;
        JObject resultObject = JObject.Parse(result);
        result = "<color=#0F00F0>" + resultObject["result"]?.ToString() + "</color>";

        return result;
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