using Unity.VisualScripting;
using UnityEngine;
using Renci.SshNet;
using System.Threading.Tasks;
using UnityEditor.PackageManager;
using Org.BouncyCastle.Crypto;
using System;

public class SSHTest : MonoBehaviour
{
    public static SSHTest Instance { get; private set; }

    [SerializeField] private string host = "127.0.0.1";
    [SerializeField] private string password;
    [SerializeField] private int port = 2222;
    [SerializeField] private string username = "dev";

    public static SshClient Client { get; private set; }

    public static async Task<string> RunCommand(string command)
    {
        return await Task.Run(() =>
        {
            if (Client == null || !Client.IsConnected)
            {
                throw new Exception("No connection");
            }
            using var result = Client.RunCommand(command);
            return result.Result;
        });
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void OnEnable()
    {
        try
        {
            string result = await Task.Run(() =>
                {
                    Client = new SshClient(
                        host,
                        port,
                        username,
                        password
                    );
                    Client.Connect();
                    var command = RunCommand("whoami");
                    string output = command.Result;
                    return output;
                }
            );
            Debug.Log(result);
        }
        catch (Exception e)
        {
            Debug.LogError($"SSH Error: {e}");
        }
    }

    async void OnDisable()
    {
        Client?.Dispose();
        Client = null;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}