using UnityEngine;

// 상속한 컴포넌트를 씬에 하나만 남기고 Instance로 꺼내 쓰게 하는 싱글톤 기반 클래스
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 자신을 없앤다
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 자신을 유일한 인스턴스로 등록한다
        _instance = (T)this;
    }
}
