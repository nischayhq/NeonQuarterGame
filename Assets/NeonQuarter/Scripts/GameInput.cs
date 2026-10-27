using UnityEngine;
using UnityEngine.InputSystem;
namespace NeonQuarter
{
    public sealed class GameInput : MonoBehaviour
    {
        private InputActionAsset actions;
        private InputAction throttle, brake, clutch, nos, up, down, pause;
        private int shift;
        private bool pausePressed;
        public float Throttle => throttle == null ? 0 : throttle.ReadValue<float>();
        public float Brake => brake == null ? 0 : brake.ReadValue<float>();
        public float Clutch => clutch == null ? 0 : clutch.ReadValue<float>();
        public bool Nos => nos != null && nos.IsPressed();
        public void Configure(InputActionAsset source)
        {
            actions = Instantiate(source);
            throttle = actions.FindAction("Drive/Throttle", true); brake = actions.FindAction("Drive/Brake", true);
            brake.AddBinding("<Gamepad>/leftStick/y");
            clutch = actions.FindAction("Drive/Clutch", true); nos = actions.FindAction("Drive/Nos", true);
            up = actions.FindAction("Drive/ShiftUp", true); down = actions.FindAction("Drive/ShiftDown", true);
            pause = actions.FindAction("Drive/Pause", true);
            up.performed += Up; down.performed += Down; pause.performed += Pause;
            if (isActiveAndEnabled) actions.Enable();
        }
        private void Up(InputAction.CallbackContext _) => shift = 1;
        private void Down(InputAction.CallbackContext _) => shift = -1;
        private void Pause(InputAction.CallbackContext _) => pausePressed = true;
        public int ConsumeShift() { int v = shift; shift = 0; return v; }
        public bool ConsumePause() { bool v = pausePressed; pausePressed = false; return v; }
        public void SetDriving(bool enabled)
        {
            if (actions == null) return;
            if (enabled) actions.Enable(); else actions.Disable();
            shift = 0;
        }
        private void OnEnable() { if (actions != null) actions.Enable(); }
        private void OnDisable() { if (actions != null) actions.Disable(); shift = 0; pausePressed = false; }
        private void OnDestroy()
        {
            if (actions == null) return;
            up.performed -= Up; down.performed -= Down; pause.performed -= Pause;
            actions.Disable(); Destroy(actions);
        }
    }
}
