using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UnicornJungle
{
    /// <summary>
    /// One place for "is the player pressing?" that works with both the new Input System
    /// and the old Input Manager, on touch screens, mouse and keyboard (Space / Up arrow).
    /// </summary>
    public static class InputHelper
    {
        static bool wasDown;
        static int lastFrame = -1;
        static bool down, pressed, released;

        static void Refresh()
        {
            if (lastFrame == Time.frameCount) return;
            lastFrame = Time.frameCount;
            bool now = RawHeld();
            pressed = now && !wasDown;
            released = !now && wasDown;
            down = now;
            wasDown = now;
        }

        public static bool Held { get { Refresh(); return down; } }
        public static bool Pressed { get { Refresh(); return pressed; } }
        public static bool Released { get { Refresh(); return released; } }

        static bool RawHeld()
        {
#if ENABLE_INPUT_SYSTEM
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed) return true;
            if (Mouse.current != null && Mouse.current.leftButton.isPressed) return true;
            if (Keyboard.current != null && (Keyboard.current.spaceKey.isPressed || Keyboard.current.upArrowKey.isPressed)) return true;
            return false;
#else
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                return t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled;
            }
            return Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow);
#endif
        }

        /// <summary>Pressed this frame, but not on top of a UI button (like Pause).</summary>
        public static bool PressedInGame
        {
            get
            {
                if (!Pressed) return false;
                var es = UnityEngine.EventSystems.EventSystem.current;
                if (es == null) return true;
#if ENABLE_INPUT_SYSTEM
                return !es.IsPointerOverGameObject();
#else
                if (Input.touchCount > 0) return !es.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
                return !es.IsPointerOverGameObject();
#endif
            }
        }

        public static bool BackPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }
    }
}
