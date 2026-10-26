using System;
using UnityEngine;
using UnityEngine.UI;

namespace NeonQuarter
{
    /// <summary>Owns runtime atlas slices and shared button chrome for one HUD lifetime.</summary>
    public sealed class GarageArtwork : IDisposable
    {
        private readonly Sprite[] parts = new Sprite[9];
        private readonly Sprite chrome;
        public Sprite Lamp { get; private set; }
        public GarageArtwork()
        {
            var atlas = Resources.Load<Sprite>("Art/parts-atlas");
            if (atlas == null) throw new InvalidOperationException("Missing Art/parts-atlas. Let Unity finish importing the artwork.");
            float width = atlas.rect.width / 3, height = atlas.rect.height / 3;
            for (int i = 0; i < parts.Length; i++)
                parts[i] = Sprite.Create(atlas.texture,
                    new Rect(atlas.rect.x + i % 3 * width, atlas.rect.y + (2 - i / 3) * height, width, height),
                    new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
            const int size = 32;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                int corner = Mathf.Min(x, size - 1 - x) + Mathf.Min(y, size - 1 - y);
                pixels[y * size + x] = corner < 5 ? new Color32(0,0,0,0) : new Color32(255,255,255,255);
            }
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false)
                { name="Chamfered UI",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);texture.Apply(false,true);
            chrome=Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),100,0,
                SpriteMeshType.FullRect,new Vector4(7,7,7,7));
            var circle=new Color32[32*32];
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                float dx=x-15.5f,dy=y-15.5f;
                circle[y*32+x]=dx*dx+dy*dy<225?new Color32(255,255,255,255):new Color32(0,0,0,0);
            }
            var lampTexture=new Texture2D(32,32,TextureFormat.RGBA32,false){name="Tree lamp",filterMode=FilterMode.Bilinear};
            lampTexture.SetPixels32(circle);lampTexture.Apply(false,true);
            Lamp=Sprite.Create(lampTexture,new Rect(0,0,32,32),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
        }
        public void Style(Image image)
        { image.sprite=chrome;image.type=Image.Type.Sliced; }
        public Image Icon(Transform parent,int index,Vector2 min,Vector2 max)
        {
            var go=new GameObject("Part artwork "+index,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
            go.transform.SetParent(parent,false);var rt=(RectTransform)go.transform;
            rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=rt.offsetMax=Vector2.zero;
            var image=go.GetComponent<Image>();image.sprite=parts[Mathf.Clamp(index,0,8)];
            image.preserveAspect=true;image.raycastTarget=false;return image;
        }
        private static void Release(UnityEngine.Object owned)
        {
            if(owned==null)return;
            if(Application.isPlaying)UnityEngine.Object.Destroy(owned);
            else UnityEngine.Object.DestroyImmediate(owned);
        }
        public void Dispose()
        {
            foreach(var sprite in parts)if(sprite!=null)Release(sprite);
            if(Lamp!=null){Release(Lamp.texture);Release(Lamp);Lamp=null;}
            if(chrome!=null){Release(chrome.texture);Release(chrome);}
        }
    }
}
