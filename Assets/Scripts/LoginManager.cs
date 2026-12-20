
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;

    public string usernameBenar = "admin";
    public string passwordBenar = "12345";

    public void Login()
    {
        if (usernameInput.text == usernameBenar &&
            passwordInput.text == passwordBenar)
        {
            Debug.Log("Login Berhasil!");
            SceneManager.LoadScene("SCENE 1");
        }
        else
        {
            Debug.Log("Username atau Password Salah!");
        }
    }
}
