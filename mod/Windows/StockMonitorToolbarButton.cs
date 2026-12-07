using ColossalFramework.UI; // UIButton, UIMouseButton, UITextureSprite, UIView
using FinanceOverhaul.Core; // Sparkline, Strings
// UnityEngine: Color32, FilterMode, Input, Mathf, Screen, Texture2D, TextureFormat, Vector2,
//   Vector3
using UnityEngine;

namespace FinanceOverhaul
{
    /// <summary>Stock Monitor: the round button in the top-left mod row that opens the window.</summary>
    public sealed partial class StockMonitorHost
    {
        private void BuildButton()
        {
            UIView view = UIView.GetAView();
            button = (UIButton)view.AddUIComponent(typeof(UIButton));
            button.name = ButtonName;
            button.size = new Vector2(46f, 46f);
            button.normalBgSprite = "RoundBackBig";
            button.hoveredBgSprite = "RoundBackBigHovered";
            button.pressedBgSprite = "RoundBackBigPressed";
            button.focusedBgSprite = "RoundBackBig";
            button.tooltip = Strings.Get("monitor.button.tip");
            button.playAudioEvents = true;
            button.eventClick += (c, p) =>
            {
                // A press that moved the button was a drag, not a click.
                if (p.buttons == UIMouseButton.Left && !movedThisPress)
                {
                    Toggle();
                }
            };
            button.eventMouseDown += (c, p) =>
            {
                // Either mouse button drags it: the left one once the mouse has moved a little
                // (a still press is a click), the right one at once.
                movedThisPress = false;
                if (p.buttons == UIMouseButton.Right)
                {
                    dragging = true;
                    dragMouseButton = 1;
                    lastMouse = Input.mousePosition;
                }
                else if (p.buttons == UIMouseButton.Left)
                {
                    pressed = true;
                    pressedAt = Input.mousePosition;
                }
            };

            buttonIcon = button.AddUIComponent<UITextureSprite>();
            buttonIcon.name = Prefix + "ButtonIcon";
            buttonIcon.size = new Vector2(26f, 26f);
            buttonIcon.relativePosition = new Vector3(10f, 10f);
            buttonIcon.isInteractive = false;
            buttonIcon.texture = IconTexture();

            PlaceButton();
            StyleButton(false);
        }

        // Default: in the top-left mod row, right of the first two buttons.
        private const float DefaultButtonX = 177f;
        private const float DefaultButtonY = 10f;

        /// <summary>The button where the player left it, or at its default place.</summary>
        private void PlaceButton()
        {
            float x = float.IsNaN(Settings.ButtonX) ? DefaultButtonX : Settings.ButtonX;
            float y = float.IsNaN(Settings.ButtonY) ? DefaultButtonY : Settings.ButtonY;
            button.absolutePosition = Clamp(new Vector3(x, y), button.size);
        }

        /// <summary>The settings' "Reset button position": back to the default place.</summary>
        private void ResetButtonPosition()
        {
            Settings.ButtonX = float.NaN;
            Settings.ButtonY = float.NaN;
            Mod.SaveSettings();
            PlaceButton();
            ModLog.Info("monitor: button back at its default position");
        }

        // A left press becomes a drag once the mouse is this far (screen pixels) from where it
        // went down; under it, letting go is a click.
        private const float DragStartPixels = 6f;
        private bool pressed;
        private bool movedThisPress;
        private int dragMouseButton = 1;
        private Vector3 pressedAt;

        private void StyleButton(bool open)
        {
            if (button == null)
            {
                return;
            }

            button.normalBgSprite = open ? "RoundBackBigPressed" : "RoundBackBig";
            button.focusedBgSprite = button.normalBgSprite;
        }

        private void DragButton()
        {
            DragButton(Input.mousePosition, Input.GetMouseButton(0), Input.GetMouseButton(1));
        }

        /// <summary>
        /// Game UI tests: a left press on the button, the mouse moved by that many screen
        /// pixels (y down) and let go, then the click the game sends on release. True when the
        /// button followed the mouse.
        /// </summary>
        internal bool TestDrag(float dx, float dy)
        {
            Vector3 from = button.absolutePosition;
            Vector3 down = Input.mousePosition;
            movedThisPress = false;
            pressed = true;
            pressedAt = down;
            DragButton(down + new Vector3(dx, -dy), true, false);
            DragButton(down + new Vector3(dx, -dy), false, false);
            button.SimulateClick();
            movedThisPress = false; // the next real press starts clean, as a mouse down does
            return button.absolutePosition != from;
        }

        private void DragButton(Vector3 mouse, bool leftHeld, bool rightHeld)
        {
            if (pressed && !dragging)
            {
                if (!leftHeld)
                {
                    pressed = false;
                }
                else if ((mouse - pressedAt).magnitude >= DragStartPixels)
                {
                    pressed = false;
                    dragging = true;
                    movedThisPress = true;
                    dragMouseButton = 0;
                    lastMouse = pressedAt;
                }
            }

            if (!dragging)
            {
                return;
            }

            if (!(dragMouseButton == 0 ? leftHeld : rightHeld))
            {
                dragging = false;
                Settings.ButtonX = button.absolutePosition.x;
                Settings.ButtonY = button.absolutePosition.y;
                Mod.SaveSettings();
                return;
            }

            // Screen pixels → UI units (UI y grows downward).
            Vector3 delta = mouse - lastMouse;
            lastMouse = mouse;
            float scale = UIView.GetAView().GetScreenResolution().y / Mathf.Max(1f, Screen.height);
            button.absolutePosition = Clamp(
                button.absolutePosition + new Vector3(delta.x * scale, -delta.y * scale),
                button.size
            );
        }

        private static Vector3 Clamp(Vector3 p, Vector2 size)
        {
            Vector2 res = UIView.GetAView().GetScreenResolution();
            return new Vector3(
                Mathf.Clamp(p.x, 0f, Mathf.Max(0f, res.x - size.x)),
                Mathf.Clamp(p.y, 0f, Mathf.Max(0f, res.y - size.y))
            );
        }

        private static Texture2D IconTexture()
        {
            const int s = 52;
            byte[] mask = Sparkline.Render(new[] { 2f, 5f, 4f, 7f, 6f, 10f }, s, 36, 5);
            var tex = new Texture2D(s, s, TextureFormat.ARGB32, false);
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[s * s];
            for (int y = 0; y < 36; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    // texture rows go bottom-up; centre the 36-pixel line vertically
                    px[(s - 1 - (y + 8)) * s + x] =
                        mask[y * s + x] == Sparkline.Line ? Gain : FoTheme.Clear;
                }
            }

            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }
    }
}
