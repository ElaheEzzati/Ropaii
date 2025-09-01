using UnityEngine;

public class PersistentMusic : MonoBehaviour
{
    private static bool musicExists = false;

    void Awake()
    {
        if (!musicExists)
        {
            DontDestroyOnLoad(gameObject);
            musicExists = true;
        }
        else
        {
            Destroy(gameObject); // جلوگیری از پخش همزمان چند موسیقی
        }
    }
}