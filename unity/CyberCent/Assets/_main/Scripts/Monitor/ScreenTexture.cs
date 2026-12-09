
using UnityEngine;

public class ScreenTexture1 : MonoBehaviour
{
    public Texture2D Texture { get; private set; }

    public static ScreenTexture1 Instance { get; private set; }

    [SerializeField] private VNCTest1 vnctest;
    [SerializeField] private GameObject targetObject;
    [SerializeField] private Material targetMaterial;

    private MeshRenderer targetRenderer;
    private Color32[] pixelBuffer;

    private int textureWidth;
    private int textureHeight;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (targetObject == null)
        {
            Debug.LogError("Target Object is missing!");
            return;
        }

        targetRenderer = targetObject.GetComponent<MeshRenderer>();

        if (targetRenderer == null)
        {
            Debug.LogError("Target Object has no MeshRenderer!");
            return;
        }

        if (targetMaterial != null)
        {
            targetRenderer.material = targetMaterial;
        }
    }

    void Update()
    {
        if (vnctest == null || vnctest.client == null)
            return;

        var framebuffer = vnctest.client.Framebuffer;

        if (framebuffer == null)
            return;

        int width = framebuffer.Width;
        int height = framebuffer.Height;

        if (width <= 0 || height <= 0)
            return;

        // Create or resize texture if necessary
        if (Texture == null ||
            textureWidth != width ||
            textureHeight != height)
        {
            CreateTexture(width, height);
        }

        int[] screenPixels = framebuffer.GetPixels();

        UpdateTexture(screenPixels);
    }

    private void CreateTexture(int width, int height)
    {
        if (Texture != null)
            Destroy(Texture);

        textureWidth = width;
        textureHeight = height;

        Texture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        Texture.filterMode = FilterMode.Bilinear;
        Texture.wrapMode = TextureWrapMode.Clamp;

        pixelBuffer = new Color32[width * height];

        if (targetRenderer != null)
        {
            targetRenderer.material.mainTexture = Texture;
        }

        Debug.Log($"VM Texture created: {width}x{height}");
    }

    public void UpdateTexture(int[] screenPixels)
    {
        if (Texture == null || screenPixels == null)
            return;

        int expectedLength = textureWidth * textureHeight;

        if (screenPixels.Length < expectedLength)
            return;

        for (int row = 0; row < textureHeight; row++)
        {
            int sourceRow = row * textureWidth;
            int targetRow = (textureHeight - 1 - row) * textureWidth;

            for (int col = 0; col < textureWidth; col++)
            {
                int sourceIndex = sourceRow + col;
                int targetIndex = targetRow + col;

                pixelBuffer[targetIndex] =
                    DecodePixel(screenPixels[sourceIndex]);
            }
        }

        Texture.SetPixels32(pixelBuffer);
        Texture.Apply(false, false);
    }

    private Color32 DecodePixel(int pixel)
    {
        return new Color32(
            (byte)((pixel >> 16) & 0xFF),
            (byte)((pixel >> 8) & 0xFF),
            (byte)(pixel & 0xFF),
            255
        );
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            if (Texture != null)
                Destroy(Texture);

            Instance = null;
        }
    }
}
