using UnityEngine;

public class AccountRequest
{
    public string email;
    public string password;

    public AccountRequest(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}

public class AccountRequestTest : MonoBehaviour
{
    private async void Start()
    {
        AccountRequest requestData = new AccountRequest("dd@dd.com", "qweasdzxc");
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);

        if (response.IsSuccess)
        {
            Debug.Log(response.Body);
        }
        else
        {
            Debug.Log($"failed! error code : {response.StatusCode}, message : {response.Body}");
        }
    }
}