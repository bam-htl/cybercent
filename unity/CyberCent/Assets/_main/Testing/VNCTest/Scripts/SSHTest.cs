using UnityEngine;
using Renci.SshNet;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using NUnit.Framework.Interfaces;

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
            if(Client == null || !Client.IsConnected)
            {
                throw new Exception("No connection");
            }
            using var result = Client.RunCommand(command);
            if (result.ExitStatus != 0)
            {
                throw new Exception($"SSH: Command failed: {result.Error}");
            }
            return result.Result;
        });
    }

    public static async Task<List<string>> RunCommands(List<string> commands)
    {
        List<string> result = new List<string>();
        foreach (var command in commands)
        {
            result.Add(await RunCommand(command));
        }
        return result;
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
            await Task.Run(async () =>
                {
                    Client = new SshClient(
                        host,
                        port,
                        username,
                        password
                    );
                    Client.Connect();
                    var command = RunCommand("whoami");
                }
            );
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