using UnityEngine;
using RemoteViewing.Vnc;
using System.Threading.Tasks;
//https://github.com/lemutec/RemoteViewing/blob/vine/RemoteViewing/Vnc/VncFramebuffer.cs
public class VNCTest : MonoBehaviour
{
    public VncClient client = new VncClient();

    async void Start()
    {
        VncClientConnectOptions options = new VncClientConnectOptions();
        
        await Task.Run(
            () =>
            {
                try
                {
                    client.Connect("127.0.0.1", 5900, options);
                    Debug.Log("Connected!");
                    VncFramebuffer screen = client.Framebuffer;
                    Debug.Log($"Pixel count: {screen.GetPixels().Length}");
                }
                catch (System.Exception e)
                {
                    Debug.Log($"Connection not established: {e.Message}");
                }
            }
        );
    }

    private Color DecodePixel(int pixel)
    {
        Color pColor = new Color();
        pColor.r = ((pixel >> 16) & 0xFF) / 255f;
        pColor.g = ((pixel >> 8) & 0xFF) / 255f;
        pColor.b = ((pixel) & 0xFF) / 255f;
        pColor.a = 1f;
        return pColor;
    }
}