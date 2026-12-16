using UnityEngine;

public class ScreenTexture : MonoBehaviour
{
    public Texture2D Texture { get; private set; }
    public static ScreenTexture Instance { get; private set; }
    private int[] VNCPixels;
    Color32[] VNCColors;

    [SerializeField] VNCTest vnctest;

    [SerializeField] private GameObject targetObject;
    [SerializeField] private Material targetMaterial;

    private bool framebufferChanged = false;
    void SubscribeToFramebuffer()
    {
        if (vnctest == null || vnctest.client == null) return;
        vnctest.client.FramebufferChanged += OnFramebufferChanged;
    }

    void OnFramebufferChanged(object sender, RemoteViewing.Vnc.FramebufferChangedEventArgs e)
    {
        this.framebufferChanged = true;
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
        if (!framebufferChanged) return;
        framebufferChanged = false;
        var framebuffer = vnctest?.client?.Framebuffer;
        if (framebuffer == null) return;
        VNCPixels = framebuffer.GetPixels();
        UpdateTexture();
    }

    public void UpdateTexture()
    {
        if (!Texture || this.VNCPixels == null) return;
        for (int i = 0; i < VNCPixels.Length; i++)
        {
            VNCColors[i] = DecodePixel(VNCPixels[i]);
        }
        Texture.SetPixels32(VNCColors);
        Texture.Apply();
    }

    private Color32 DecodePixel(int pixel)
    {
        Color32 fColor = new Color32();
        fColor.r = (byte)((pixel >> 16) & 0xFF);
        fColor.g = (byte)((pixel >> 8) & 0xFF);
        fColor.b = (byte)((pixel) & 0xFF);
        fColor.a = (byte)1;
        return fColor;
    }
}