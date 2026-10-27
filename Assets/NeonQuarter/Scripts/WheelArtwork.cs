using System;
using UnityEngine;

namespace NeonQuarter
{
    /// <summary>Concentric wheel layers; no body pixels or off-centre source crops rotate.</summary>
    public sealed class WheelArtwork : IDisposable
    {
        public const float Diameter = 22f;
        public Sprite Tyre { get; private set; }
        private readonly Sprite[] rims = new Sprite[3];

        public static Vector2 Center(int car, int axle, int textureHeight)
        {
            float x = axle == 0 ? (car == 1 ? 50.5f : 51.5f) :
                (car == 1 ? 145.5f : car == 2 ? 139.5f : 140.5f);
            return new Vector2(x, textureHeight - (car == 2 ? 31.5f : 32.5f));
        }

        public static bool Contains(int car, int x, int y, int height)
        {
            var pixel = new Vector2(x + .5f, y + .5f);
            const float radius = Diameter * .5f;
            return (pixel - Center(car, 0, height)).sqrMagnitude <= radius * radius ||
                   (pixel - Center(car, 1, height)).sqrMagnitude <= radius * radius;
        }

        public WheelArtwork()
        {
            Tyre = Create(-1);
            for (int i = 0; i < rims.Length; i++) rims[i] = Create(i);
        }

        public Sprite Rim(int style) => rims[Mathf.Clamp(style, 0, rims.Length - 1)];

        private static Sprite Create(int style)
        {
            const int size = 64;
            var pixels = new Color[size * size];
            Color metal = style == 2 ? new Color(.82f, .57f, .24f) :
                style == 1 ? new Color(.80f, .86f, .91f) : new Color(.53f, .60f, .66f);
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float dx = (x + .5f - size / 2f) / (size / 2f);
                float dy = (y + .5f - size / 2f) / (size / 2f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r > 1) continue;
                Color c;
                if (style < 0)
                {
                    // The circular tyre silhouette never rotates, preventing edge shimmer.
                    c = r > .88f ? new Color(.055f, .065f, .075f) :
                        r > .74f ? new Color(.12f, .14f, .16f) : new Color(.035f, .045f, .055f);
                    c.a = Mathf.Clamp01((1 - r) * size / 2);
                }
                else
                {
                    if (r > .73f) continue;
                    float angle = Mathf.Atan2(dy, dx);
                    int spokes = style == 1 ? 10 : 5;
                    float spoke = Mathf.Abs(Mathf.Sin(angle * spokes * .5f));
                    if (r > .63f) c = metal * .9f;
                    else if (r < .16f) c = metal * .6f;
                    else if (spoke < .24f) c = metal;
                    else continue;
                    c.a = Mathf.Clamp01((.73f - r) * size / 2);
                }
                pixels[y * size + x] = c;
            }
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            { name = "Concentric wheel " + style, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels(pixels); texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f),
                size / (Diameter / 16f), 0, SpriteMeshType.FullRect);
        }

        public void Dispose()
        {
            Release(Tyre); Tyre = null;
            for (int i = 0; i < rims.Length; i++) { Release(rims[i]); rims[i] = null; }
        }
        private static void Release(Sprite sprite)
        {
            if (sprite == null) return;
            UnityEngine.Object.Destroy(sprite.texture); UnityEngine.Object.Destroy(sprite);
        }
    }
}
