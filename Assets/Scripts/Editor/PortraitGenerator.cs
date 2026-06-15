using System.IO;
using UnityEditor;
using UnityEngine;
using ThePrince.Events;

namespace ThePrince.EditorTools
{
    /// <summary>
    /// Gera retratos 2D procedurais ("miniatura heráldica": busto em silhueta sobre
    /// gradiente na cor do personagem, com moldura dourada) para a caixa de diálogo.
    /// O PNG só é criado se não existir — o usuário pode substituí-lo por arte final
    /// sem que o builder o sobrescreva.
    /// </summary>
    internal static class PortraitGenerator
    {
        private const string PortraitFolder = "Assets/Art/Portraits";
        private const int Width = 256;
        private const int Height = 320;

        internal static Sprite EnsurePortrait(CharacterDefinitionSO character)
        {
            if (character == null || string.IsNullOrEmpty(character.characterId))
            {
                return null;
            }

            BuilderUtils.EnsureFolder(PortraitFolder);
            string path = $"{PortraitFolder}/PORTRAIT_{character.characterId}.png";

            if (!File.Exists(path))
            {
                File.WriteAllBytes(path, DrawPortrait(character.capsuleColor).EncodeToPNG());
                AssetDatabase.ImportAsset(path);
                ConfigureImporter(path);
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void ConfigureImporter(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static Texture2D DrawPortrait(Color baseColor)
        {
            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            var pixels = new Color[Width * Height];

            Color bgBottom = new Color(0.086f, 0.078f, 0.090f);            // PanelBg
            Color bgTop = Color.Lerp(bgBottom, baseColor, 0.40f);
            Color body = baseColor * 0.65f;
            body.a = 1f;
            Color rim = baseColor * 1.25f;
            rim.a = 1f;
            Color gold = new Color(0.690f, 0.553f, 0.341f);
            Color goldDark = gold * 0.45f;
            goldDark.a = 1f;

            Vector2 center = new Vector2(Width * 0.5f, Height * 0.5f);
            float maxDistance = center.magnitude;

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    // Fundo: gradiente vertical + vinheta radial.
                    Color color = Color.Lerp(bgBottom, bgTop, (float)y / Height);
                    float vignette = Mathf.SmoothStep(0f, 1f, Vector2.Distance(new Vector2(x, y), center) / maxDistance);
                    color = Color.Lerp(color, bgBottom * 0.65f, vignette * 0.35f);

                    // Busto em silhueta com rim light (silhueta deslocada para baixo-direita).
                    if (InsideBust(x, y))
                    {
                        color = InsideBust(x + 6, y - 6) ? body : rim;

                        // Gola: losango dourado no peito.
                        if (Mathf.Abs(x - 128) + Mathf.Abs(y - 120) < 14)
                        {
                            color = gold;
                        }
                    }

                    // Moldura: borda dourada, linha interna escura e cantoneiras.
                    bool border = x < 6 || x >= Width - 6 || y < 6 || y >= Height - 6;
                    bool innerLine = !border && (x < 8 || x >= Width - 8 || y < 8 || y >= Height - 8);
                    if (border || IsCornerDiamond(x, y))
                    {
                        color = gold;
                    }
                    else if (innerLine)
                    {
                        color = goldDark;
                    }

                    pixels[y * Width + x] = color;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private static bool InsideBust(int x, int y)
        {
            // Cabeça: círculo.
            float headDx = x - 128f;
            float headDy = y - 205f;
            if (headDx * headDx + headDy * headDy < 50f * 50f)
            {
                return true;
            }

            // Ombros/manto: meia-elipse que desce até o torso.
            float shoulderDx = (x - 128f) / 95f;
            float shoulderDy = (y - 160f) / 90f;
            if (y < 160 && y > 20 && shoulderDx * shoulderDx + shoulderDy * shoulderDy < 1f)
            {
                return true;
            }

            // Torso: bloco até a base do quadro.
            return y > 8 && y <= 82 && Mathf.Abs(x - 128f) < 95f;
        }

        private static bool IsCornerDiamond(int x, int y)
        {
            foreach (Vector2Int corner in new[]
                     {
                         new Vector2Int(18, 18), new Vector2Int(Width - 18, 18),
                         new Vector2Int(18, Height - 18), new Vector2Int(Width - 18, Height - 18)
                     })
            {
                if (Mathf.Abs(x - corner.x) + Mathf.Abs(y - corner.y) < 8)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
