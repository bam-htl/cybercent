using UnityEngine;
using RemoteViewing.Vnc;
using System.Threading.Tasks;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
//https://github.com/lemutec/RemoteViewing/blob/vine/RemoteViewing/Vnc/VncFramebuffer.cs
public class VNCTest1 : MonoBehaviour
{
    public VncClient client = new VncClient();

    [SerializeField] InputActionReference keyboardInput;
    [SerializeField] private MeshRenderer monitorRenderer;
    private Texture2D vmTexture;
    private VncFramebuffer screen;
    void OnEnable()
    {
        keyboardInput.action.Enable();
    }

    void OnDisable()
    {
        keyboardInput.action.Disable();
    }

    async void Start()
    {
        VncClientConnectOptions options = new VncClientConnectOptions();

        await Task.Run(
            async () =>
            {
                try
                {
                    client.Connect("127.0.0.1", 5900, options);
                    Debug.Log("Connected!");
                    screen = client.Framebuffer;

                    vmTexture = new Texture2D(
                        screen.Width,
                        screen.Height,
                        TextureFormat.RGB24,
                        false
                    );

                    monitorRenderer.material.mainTexture = vmTexture;;

                }
                catch (System.Exception e)
                {
                    Debug.Log($"Connection not established: {e.Message}");
                }
            }
        );
        
    }

    void Update()
    {
        int input;
        foreach (var key in Keyboard.current.allKeys)
        {
            int keySym = ToKeySym(key.keyCode);

            if (key.wasPressedThisFrame)
            {
                client.SendKeyEvent(keySym, true);
            }

            if (key.wasReleasedThisFrame)
            {
                client.SendKeyEvent(keySym, false);
            }
        }
    }

    private Color32 DecodePixel(int pixel)
    {
        Color pColor = new Color();
        pColor.r = ((pixel >> 16) & 0xFF) / 255f;
        pColor.g = ((pixel >> 8) & 0xFF) / 255f;
        pColor.b = ((pixel) & 0xFF) / 255f;
        pColor.a = 1f;
        return pColor;
    }

    private int ToKeySym(Key key)
    {
        return key switch
        {
            // Letters
            Key.A => 'a',
            Key.B => 'b',
            Key.C => 'c',
            Key.D => 'd',
            Key.E => 'e',
            Key.F => 'f',
            Key.G => 'g',
            Key.H => 'h',
            Key.I => 'i',
            Key.J => 'j',
            Key.K => 'k',
            Key.L => 'l',
            Key.M => 'm',
            Key.N => 'n',
            Key.O => 'o',
            Key.P => 'p',
            Key.Q => 'q',
            Key.R => 'r',
            Key.S => 's',
            Key.T => 't',
            Key.U => 'u',
            Key.V => 'v',
            Key.W => 'w',
            Key.X => 'x',
            Key.Y => 'y',
            Key.Z => 'z',

            // Numbers
            Key.Digit0 => '0',
            Key.Digit1 => '1',
            Key.Digit2 => '2',
            Key.Digit3 => '3',
            Key.Digit4 => '4',
            Key.Digit5 => '5',
            Key.Digit6 => '6',
            Key.Digit7 => '7',
            Key.Digit8 => '8',
            Key.Digit9 => '9',

            // Symbols
            Key.Space => ' ',
            Key.Minus => '-',
            Key.Equals => '=',
            Key.LeftBracket => '[',
            Key.RightBracket => ']',
            Key.Backslash => '\\',
            Key.Semicolon => ';',
            Key.Quote => '\'',
            Key.Backquote => '`',
            Key.Comma => ',',
            Key.Period => '.',
            Key.Slash => '/',

            // Special keys
            Key.Enter => 0xFF0D,
            Key.Backspace => 0xFF08,
            Key.Tab => 0xFF09,
            Key.Escape => 0xFF1B,
            Key.Delete => 0xFFFF,
            Key.Insert => 0xFF63,

            // Navigation
            Key.Home => 0xFF50,
            Key.LeftArrow => 0xFF51,
            Key.UpArrow => 0xFF52,
            Key.RightArrow => 0xFF53,
            Key.DownArrow => 0xFF54,
            Key.PageUp => 0xFF55,
            Key.PageDown => 0xFF56,
            Key.End => 0xFF57,

            // Modifiers
            Key.LeftShift => 0xFFE1,
            Key.RightShift => 0xFFE2,
            Key.LeftCtrl => 0xFFE3,
            Key.RightCtrl => 0xFFE4,
            Key.CapsLock => 0xFFE5,
            Key.LeftAlt => 0xFFE9,
            Key.RightAlt => 0xFFEA,
            Key.LeftMeta => 0xFFEB,
            Key.RightMeta => 0xFFEC,

            // Function keys
            Key.F1 => 0xFFBE,
            Key.F2 => 0xFFBF,
            Key.F3 => 0xFFC0,
            Key.F4 => 0xFFC1,
            Key.F5 => 0xFFC2,
            Key.F6 => 0xFFC3,
            Key.F7 => 0xFFC4,
            Key.F8 => 0xFFC5,
            Key.F9 => 0xFFC6,
            Key.F10 => 0xFFC7,
            Key.F11 => 0xFFC8,
            Key.F12 => 0xFFC9,

            // Numpad
            Key.Numpad0 => 0xFFB0,
            Key.Numpad1 => 0xFFB1,
            Key.Numpad2 => 0xFFB2,
            Key.Numpad3 => 0xFFB3,
            Key.Numpad4 => 0xFFB4,
            Key.Numpad5 => 0xFFB5,
            Key.Numpad6 => 0xFFB6,
            Key.Numpad7 => 0xFFB7,
            Key.Numpad8 => 0xFFB8,
            Key.Numpad9 => 0xFFB9,
            Key.NumpadEnter => 0xFF8D,
            Key.NumpadMultiply => 0xFFAA,
            Key.NumpadPlus => 0xFFAB,
            Key.NumpadMinus => 0xFFAD,
            Key.NumpadPeriod => 0xFFAE,
            Key.NumpadDivide => 0xFFAF,
            Key.NumpadEquals => 0xFFBD,
            Key.NumLock => 0xFF7F,

            // Other
            Key.PrintScreen => 0xFF61,
            Key.ScrollLock => 0xFF14,
            Key.Pause => 0xFF13,

            // Unsupported keys
            _ => 0
        };
    }
}