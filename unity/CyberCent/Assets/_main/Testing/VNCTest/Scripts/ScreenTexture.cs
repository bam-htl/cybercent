using System.Collections.Generic;
using RemoteViewing.Vnc;
using UnityEngine;

public class ScreenTexture : MonoBehaviour
{
    public Texture2D Texture { get; private set; }
    public static ScreenTexture Instance { get; private set; }
    private int[] VNCPixels;
    Color32[] VNCColors;
    List<VncRectangle> rectangles;

    [SerializeField] VNCTest vnctest;

    [SerializeField] private GameObject targetObject;
    [SerializeField] private Material targetMaterial;
    private readonly object rectangleLock = new object();

    void SubscribeToFramebuffer()
    {
        if (vnctest == null || vnctest.client == null) return;
        vnctest.client.FramebufferChanged += OnFramebufferChanged;
    }

    void OnFramebufferChanged(object sender, RemoteViewing.Vnc.FramebufferChangedEventArgs e)
    {
        lock (rectangleLock)
        {
            for (int i = 0; i < e.RectangleCount; i++)
            {
                rectangles.Add(e.GetRectangle(i));
            }
        }

    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
        }

        DontDestroyOnLoad(gameObject);

        Texture = new Texture2D(1280, 800);
        VNCPixels = new int[Texture.width * Texture.height];
        VNCColors = new Color32[Texture.width * Texture.height];
        rectangles = new List<VncRectangle>();
    }

    void OnDestroy()
    {
        Debug.Log("Destroying");
        if (Instance == this)
        {
            Destroy(Texture);
            Instance = null;
        }
    }

    void Start()
    {
        targetMaterial.mainTexture = Texture;
        // flip screen material
        targetMaterial.mainTextureScale = new Vector2(-1f, 1f);
        targetMaterial.mainTextureOffset = new Vector2(1f, 0f);
        targetObject.GetComponent<MeshRenderer>().material = targetMaterial;
        SubscribeToFramebuffer();
    }

    void Update()
    {
        var framebuffer = vnctest?.client?.Framebuffer;
        if (framebuffer == null) return;

        VncRectangle[] batch;
        lock (rectangleLock)
        {
            if (rectangles.Count == 0) return;
            batch = rectangles.ToArray();
            rectangles.Clear();
        }
        VNCPixels = framebuffer.GetPixels();
        UpdateTexture(batch);
    }

    public void UpdateTexture(VncRectangle[] batch)
    {
        if (!Texture || this.VNCPixels == null) return;
        foreach (var rectangle in batch)
        {
            int x = rectangle.X;
            int y = rectangle.Y;
            int width = rectangle.Width;
            int height = rectangle.Height;

            for (int j = y; j < y + height; j++)
            {
                for (int i = x; i < x + width; i++)
                {
                    int pixelIndex = j * Texture.width + i;
                    VNCColors[pixelIndex] = DecodePixel(VNCPixels[pixelIndex]);
                }
            }
        }
        Texture.SetPixels32(VNCColors);
        Texture.Apply(false);
    }

    private Color32 DecodePixel(int pixel)
    {
        Color32 fColor = new Color32();
        fColor.r = (byte)((pixel >> 16) & 0xFF);
        fColor.g = (byte)((pixel >> 8) & 0xFF);
        fColor.b = (byte)((pixel) & 0xFF);
        fColor.a = (byte)255;
        return fColor;
    }
}