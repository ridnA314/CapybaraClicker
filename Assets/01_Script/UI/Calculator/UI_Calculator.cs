using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

//json that returned by Calculate/add <-> serialized class object
public class CalculateResult
{
    public float result;
}

public class UI_Calculator : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div,
    }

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
        try
        {
            if (!TryGetInputValues()) return;

            string finalUrl = $"{_url}/{operationType.ToString().ToLower()}?number1={_number1}&number2={_number2}";
            Debug.Log(finalUrl);
            string result = await GetCalculate(finalUrl);
            _resultText.text = result;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"{e.Message}");
            // ReSharper disable once AsyncVoidThrowException
            throw;
        }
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

        CalculateResult resultObject = JsonUtility.FromJson<CalculateResult>(request.downloadHandler.text);
        string result = "<color=#0F00F0>" + resultObject.result + "</color>";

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