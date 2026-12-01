using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    private static SaveManager instance = null;
    public static SaveManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<SaveManager>();

                if (instance == null)
                {
                    var go = new GameObject("SaveManager");
                    instance = go.AddComponent<SaveManager>();
                }
            }
            return instance;
        }
    }

    float delaiSave = 10f;
    string exist = "SaveExist";
    string continu = "Continue";
    public static event Action OnLoad;
    public static event Action OnSave;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(Load());
        StartCoroutine(Save());
    }

    public bool GetExist()
    {
        return PlayerPrefs.GetInt(exist, 0) == 0 ? false : true;
    }
    public bool GetContinu()
    {
        return PlayerPrefs.GetInt(continu, 0) == 0 ? false : true;
    }
    void SetExist()
    {
        PlayerPrefs.SetInt(exist, 1);
    }
    public void SetContinu(bool b)
    {
        PlayerPrefs.SetInt(continu, b == true ? 1 : 0);
        SavePlayerPref();
    }

    public int GetValue(string s)
    {
        return PlayerPrefs.GetInt(s, -1);
    }

    public float GetValue(string s, bool isFloat)
    {
        return PlayerPrefs.GetFloat(s, -1);
    }

    public void SetValue(string s, float val)
    {
        PlayerPrefs.SetFloat(s, val);
    }

    public void SetValue(string s, int val)
    {
        PlayerPrefs.SetInt(s, val);
    }

    void SavePlayerPref()
    {
        PlayerPrefs.Save();
    }

    IEnumerator Load()
    {
        yield return new WaitForSeconds(1f);
        if (GetContinu()) OnLoad?.Invoke();
    }

    IEnumerator Save()
    {
        while (true)
        {
            yield return new WaitForSeconds(delaiSave);
            OnSave?.Invoke();
            SetExist();
            SavePlayerPref();
        }
    }
}
