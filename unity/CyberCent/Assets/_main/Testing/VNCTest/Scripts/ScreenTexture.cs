using UnityEngine;

public class ScreenTexture : MonoBehaviour
{
    public Texture2D Texture { get; private set; }
    public static ScreenTexture Instance { get; private set; }

    [SerializeField] VNCTest vnctest;

    [SerializeField] private GameObject targetObject;
    [SerializeField] private Material targetMaterial;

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
        targetObject.GetComponent<MeshRenderer>().material = targetMaterial;
    }

    void Update()
    {
        Debug.Log("In Update");
        UpdateTexture(vnctest?.client?.Framebuffer?.GetPixels());
    }

    public void UpdateTexture(int[] screenPixels)
    {
        if (!Texture || screenPixels == null) return;
        for (int row = 0; row < 800; row++)
        {
            for (int col = 0; col < 1280; col++)
            {
                int index = row * 1280 + col;

                Texture.SetPixel(col, 799 - row, DecodePixel(screenPixels[index]));
            }
        }
        Texture.Apply();
        Debug.Log("Updated");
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