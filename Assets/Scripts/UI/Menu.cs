using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    string sceneGame = "arnaud";
    Button butCont;
    Button butNew;
    Button butQuit;

    void Start()
    {
        butCont = transform.GetChild(0).GetComponent<Button>();
        butNew = transform.GetChild(1).GetComponent<Button>();
        butQuit = transform.GetChild(2).GetComponent<Button>();

        butQuit.onClick.AddListener(Quit);
        butCont.onClick.AddListener(() => SceneGame(true));
        butNew.onClick.AddListener(() => SceneGame(false));

        if (!SaveManager.Instance.GetExist()) butCont.interactable = false;
    }

    void SceneGame(bool cont)
    {
        SaveManager.Instance.SetContinu(cont); //continue à false lorsqu'on lance une new game
        SceneManager.LoadSceneAsync(sceneGame);
    }

    void Quit()
    {
        // #if UNITY_EDITOR va s'exécuter uniquement si le jeu est lancé dans l'éditeur; ce morceau de code sera ignoré automatiquement lors du build
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Enlève le play mode
        #endif

        // Ferme le jeu
        Application.Quit();
    }
}
