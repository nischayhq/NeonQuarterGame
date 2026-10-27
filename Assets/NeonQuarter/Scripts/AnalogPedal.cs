using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
namespace NeonQuarter
{
    public sealed class AnalogPedal : OnScreenControl, IPointerDownHandler, IPointerUpHandler, IDragHandler, ICancelHandler
    {
        [InputControl(layout = "Axis"), SerializeField] private string axisPath;
        protected override string controlPathInternal { get => axisPath; set => axisPath = value; }
        private int pointer = int.MinValue;
        private float pressY;
        public float Value {get;private set;}
        public void OnPointerDown(PointerEventData data)
        {
            if(pointer != int.MinValue) return;
            var rt=(RectTransform)transform;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt,data.position,data.pressEventCamera,out var local))return;
            pointer=data.pointerId;pressY=local.y;Value=1f;
            if(control!=null)SendValueToControl(Value);
        }
        public void OnDrag(PointerEventData data) { if(pointer == data.pointerId) Read(data); }
        public void OnPointerUp(PointerEventData data)
        {
            if(pointer != data.pointerId) return;
            Release();
        }
        protected override void OnEnable() { pointer = int.MinValue; base.OnEnable(); }
        protected override void OnDisable() { Release();base.OnDisable(); }
        public void OnCancel(BaseEventData data){Release();}
        private void OnApplicationPause(bool value){if(value)Release();}
        private void OnApplicationFocus(bool value){if(!value)Release();}
        public void Release(){pointer=int.MinValue;Value=0;if(control!=null)SendValueToControl(0f);}
        private void Read(PointerEventData data)
        {
            var rt = (RectTransform)transform;
            if(rt.rect.height<=0){Release();return;}
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rt,data.position,data.pressEventCamera,out var local))
                {Value=Mathf.Clamp01(1f+(local.y-pressY)/rt.rect.height);if(control!=null)SendValueToControl(Value);}
        }
    }
}

