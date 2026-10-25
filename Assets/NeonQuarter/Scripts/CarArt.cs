using System;
using System.Collections.Generic;
using UnityEngine;
namespace NeonQuarter
{
    /// <summary>Cached pixel variants for the three authored side-view silhouettes.</summary>
    public sealed class CarArt : IDisposable
    {
        private readonly Dictionary<int,Sprite> variants=new Dictionary<int,Sprite>();
        private readonly Sprite[] originals;
        public CarArt(Sprite[] sprites){originals=sprites;}
        public Sprite Get(int car,int paint,int wheels,int kit)
        {
            int key=car*1000+paint*100+wheels*10+kit;
            if(variants.TryGetValue(key,out var cached))return cached;
            Sprite source=originals[car];Texture2D original=source.texture;
            if(!original.isReadable)throw new InvalidOperationException("Car textures must be readable. Wait for automatic artwork repair and restart Play Mode.");
            int width=original.width,height=original.height;Color32[] pixels=original.GetPixels32();Color tint=GarageManager.Palette[paint];
            // Source-specific wheel centers; normalized coordinates use a bottom-left origin.
            float rear=car==1?.23f:car==2?.24f:.23f,front=car==1?.80f:car==2?.76f:.77f;
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                int i=y*width+x;Color c=pixels[i];
                float u=(float)x/width,v=(float)y/height;
                if(kit>0&&u>.32f&&u<.67f&&v>.08f&&v<.12f)
                {pixels[i]=kit==1?new Color(.09f,.12f,.15f,1):new Color(.75f,.55f,.18f,1);continue;}
                if(c.a<.5f)continue;
                bool wheel=v<.43f&&(Mathf.Abs(u-rear)<.082f||Mathf.Abs(u-front)<.082f);
                bool glass=v>.53f&&v<.90f&&u>.24f&&u<.72f;
                float high=Mathf.Max(c.r,Mathf.Max(c.g,c.b)),low=Mathf.Min(c.r,Mathf.Min(c.g,c.b));
                bool neutral=high-low<.13f;
                if(wheel)
                {
                    if(wheels>0&&neutral&&high>.34f)
                    {Color metal=wheels==1?new Color(.95f,.97f,1):new Color(1,.70f,.30f);pixels[i]=new Color(c.r*metal.r,c.g*metal.g,c.b*metal.b,c.a);}
                }
                else if(!glass&&neutral&&high>.25f)
                    pixels[i]=new Color(c.r*tint.r,c.g*tint.g,c.b*tint.b,c.a);
                // Street side-skirt accent and track contrast trim, never paint tyres or windows.
                if(kit>0&&!wheel&&u>.32f&&u<.67f&&v>.12f&&v<.18f)
                    pixels[i]=kit==1?new Color(.12f,.15f,.18f,c.a):new Color(.92f,.72f,.28f,c.a);
                if(kit==2&&!wheel&&u>.08f&&u<.92f&&v>.41f&&v<.45f&&!glass)
                    pixels[i]=new Color(.11f,.13f,.16f,c.a);
            }
            var texture=new Texture2D(width,height,TextureFormat.RGBA32,false){name="Car variant "+key,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            texture.SetPixels32(pixels);texture.Apply(false,true);
            var sprite=Sprite.Create(texture,new Rect(0,0,width,height),new Vector2(.5f,.5f),source.pixelsPerUnit,0,SpriteMeshType.FullRect);
            sprite.name=texture.name;variants.Add(key,sprite);return sprite;
        }
        public void Dispose()
        {
            foreach(var sprite in variants.Values){UnityEngine.Object.Destroy(sprite.texture);UnityEngine.Object.Destroy(sprite);}variants.Clear();
        }
    }
}
