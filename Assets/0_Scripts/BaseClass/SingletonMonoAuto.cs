using UnityEngine;

namespace _0_Scripts.BaseClass
{
    public class SingletonMonoAuto<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject gameObject = new GameObject(typeof(T).Name);
                    gameObject.name = typeof(T).ToString();
                    _instance = gameObject.AddComponent<T>();
                    DontDestroyOnLoad(gameObject);
                }
                return _instance;
            }
        }
    }
}