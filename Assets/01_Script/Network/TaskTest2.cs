using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class TaskTest2 : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        Debug.Log("Welcome to Starbucks");
    }

    private async void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));
        if (Pointer.current.press.wasPressedThisFrame)
        {
            // Task: class that show "Something to do by async"
            // Task - non-return task
            // Task<T> - return T task

            //first execution method about task
            //Task<long> task1 = new Task<long>(MakeCoffee);
            //task1.Start();//Execute by Async -> that will complete

            //second execution method about task
            long result = await Task.Run(MakeCoffee);
            Debug.Log("--------------------------");
            Debug.Log(result);

            // Can take data by using callback
            /*
            task1.ContinueWith((t) =>
            {
                Debug.Log($"result : {t.Result}");
            });
            */

            //Advance of Task is that can using async function to sync function
        }
    }

    private long MakeCoffee()
    {
        long sum = 0;
        for (long i = 0; i < 10000000000; i++)
        {
            sum += i;
        }

        Debug.Log("2.Completed Making Coffee!");
        Cube.gameObject.SetActive(false);

        return sum;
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