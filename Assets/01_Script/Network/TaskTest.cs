using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TaskTest : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        //Debug.Log("1.Take Order");
        //MakeCoffee();
        //Debug.Log("3.Take Next Order");
        Debug.Log("Welcome to Starbucks");
    }

    private void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));
        if (Pointer.current.press.wasPressedThisFrame)
        {
            //MakeCoffee(); // 동기 : 해당 작업 완료 후에 이후 절차 진행
            StartCoroutine(MakeCoffee_Coroutine());

            //When use async such that Coroutine
            //- High Time Complexity
            //- Resource loading such that Changing Scene
            //- IO Process
            //- Network Communication (Verify, Taking/Sending Data, Logic)

            //Limit of Coroutine
            //1. Cannot return
            //2. Can occur many Callback -> execution can be difficulty
            //3. Coroutine only can be use in class that inherited Monobehaviour 
        }
    }

    private void MakeCoffee()
    {
        long sum = 0;
        for (long i = 0; i < 10000000000; i++)
        {
            sum += i;
        }

        Debug.Log("2.Completed Making Coffee!");
    }

    private IEnumerator MakeCoffee_Coroutine()
    {
        long sum = 0;
        for (long i = 0; i < 1000; i++)
        {
            sum += i;
        }

        yield return new WaitForSeconds(2f);

        Debug.Log("2.Completed Making Coffee!");
    }
}
