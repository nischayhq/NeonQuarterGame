using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
#if !UNITY_6000_0_OR_NEWER
using UnityEngine.Experimental.Rendering.Universal;
#endif
namespace NeonQuarter
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        private void Start()
        {
            Application.targetFrameRate=60; Screen.sleepTimeout=SleepTimeout.NeverSleep;
            Time.fixedDeltaTime=.01f;
            try { Compose(); }
            catch(Exception e) { Debug.LogException(e); ShowError(e); }
        }
        private void Compose()
        {
            var save=new SaveSystem(Application.persistentDataPath);
            var garage=new GarageManager(save);
            if(save.LastWarning!=null)Debug.LogWarning(save.LastWarning);
            var cameraObject=new GameObject("Pixel camera");cameraObject.transform.SetParent(transform);var camera=cameraObject.AddComponent<Camera>();
            cameraObject.tag="MainCamera";camera.transform.position=new Vector3(0,0,-10);
            camera.orthographic=true;camera.orthographicSize=6.75f;camera.backgroundColor=new Color(.035f,.045f,.11f);
            camera.clearFlags=CameraClearFlags.SolidColor;camera.allowHDR=false;camera.allowMSAA=false;
            cameraObject.AddComponent<AudioListener>();
            var pixel=cameraObject.AddComponent<PixelPerfectCamera>();pixel.assetsPPU=16;pixel.refResolutionX=384;pixel.refResolutionY=216;
            pixel.gridSnapping=PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
            var data=cameraObject.AddComponent<UniversalAdditionalCameraData>();data.renderPostProcessing=false;data.SetRenderer(0);
            var eventObject=new GameObject("UI Events",typeof(EventSystem),typeof(InputSystemUIInputModule));
            eventObject.transform.SetParent(transform);
            eventObject.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var controls=Resources.Load<InputActionAsset>("DragControls");
            if(controls==null)throw new InvalidOperationException("DragControls input asset missing.");
            var input=gameObject.AddComponent<GameInput>();input.Configure(controls);
            var player=new GameObject("Player simulation").AddComponent<CarPhysicsController>();
            var rival=new GameObject("Rival simulation").AddComponent<CarPhysicsController>();
            player.transform.SetParent(transform);rival.transform.SetParent(transform);
            var director=gameObject.AddComponent<RaceDirector>();director.Configure(player,rival,input,garage);
            var world=new GameObject("Pixel world").AddComponent<PixelWorld>();
            var material=Resources.Load<Material>("PixelSprite");
            if(material==null)throw new InvalidOperationException("Automatic editor project setup has not completed.");
            world.transform.SetParent(transform);world.Configure(director,garage,material);
            var hud=new GameObject("HUD").AddComponent<GameHud>();hud.transform.SetParent(transform);hud.Configure(director,garage,world);
            gameObject.AddComponent<RaceAudio>().Configure(director,garage);
        }
        private void ShowError(Exception e)
        {
            var canvas=new GameObject("Startup error",typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler));
            canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var text=new GameObject("Message",typeof(RectTransform),typeof(UnityEngine.UI.Text));text.transform.SetParent(canvas.transform,false);
            var rt=(RectTransform)text.transform;rt.anchorMin=new Vector2(.05f,.15f);rt.anchorMax=new Vector2(.95f,.85f);rt.offsetMin=rt.offsetMax=Vector2.zero;
            var label=text.GetComponent<UnityEngine.UI.Text>();label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize=24;label.color=Color.white;label.alignment=TextAnchor.MiddleCenter;
            label.text="NEON QUARTER / STARTUP BLOCKED\n"+e.Message+"\nExisting progress has been preserved.";
        }
    }
}
