
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginController : MonoBehaviour
{
    [Header("Input Username dan Password")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;

    [Header("Data Login")]
    public string usernameBenar = "admin";
    public string passwordBenar = "12345";

    [Header("Scene Tujuan")]
    public string namaSceneTujuan = "Scene2";

    public void Login()
    {
        if (usernameInput == null || passwordInput == null)
        {
            Debug.LogError("Input Username atau Password belum dihubungkan!");
            return;
        }

        string username = usernameInput.text;
        string password = passwordInput.text;

        if (username == usernameBenar &&
            password == passwordBenar)
        {
            Debug.Log("Login Berhasil!");

            SceneManager.LoadScene(namaSceneTujuan);
        }
        else
        {
            Debug.Log("Username atau Password Salah!");
        }
    }
}
