using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
namespace NeonQuarter
{
    public sealed class AnalogPedal : OnScreenControl, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [InputControl(layout = "Axis"), SerializeField] private string axisPath;
        protected override string controlPathInternal { get => axisPath; set => axisPath = value; }
        private int pointer = int.MinValue;
        public void OnPointerDown(PointerEventData data)
        {
            if(pointer != int.MinValue) return;
            pointer = data.pointerId; Read(data);
        }
        public void OnDrag(PointerEventData data) { if(pointer == data.pointerId) Read(data); }
        public void OnPointerUp(PointerEventData data)
        {
            if(pointer != data.pointerId) return;
            pointer = int.MinValue; SendValueToControl(0f);
        }
        protected override void OnEnable() { pointer = int.MinValue; base.OnEnable(); }
        protected override void OnDisable() { pointer = int.MinValue; base.OnDisable(); }
        private void Read(PointerEventData data)
        {
            var rt = (RectTransform)transform;
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rt,data.position,data.pressEventCamera,out var local))
                SendValueToControl(Mathf.Clamp01((local.y - rt.rect.yMin) / rt.rect.height));
        }
    }
}
