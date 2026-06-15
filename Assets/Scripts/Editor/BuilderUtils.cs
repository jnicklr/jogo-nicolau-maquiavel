using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ThePrince.EditorTools
{
    /// <summary>
    /// Helpers compartilhados pelos builders: medição de bounds (os prefabs do
    /// Modular Castle são binários, com pivôs desconhecidos), posicionamento,
    /// colisão invisível, materiais e construção de UI (uGUI + TMP).
    /// </summary>
    internal static class BuilderUtils
    {
        // Paleta (02_DESIGN_VISUAL.md)
        internal static readonly Color PanelBg = new Color(0.086f, 0.078f, 0.090f, 0.85f);   // #161417
        internal static readonly Color Gold = new Color(0.690f, 0.553f, 0.341f);             // #B08D57
        internal static readonly Color Parchment = new Color(0.851f, 0.776f, 0.639f);        // #D9C6A3
        internal static readonly Color Wine = new Color(0.369f, 0.122f, 0.165f);             // #5E1F2A
        internal static readonly Color WoodDark = new Color(0.227f, 0.165f, 0.129f);         // #3A2A21
        internal static readonly Color ButtonBase = new Color(0.23f, 0.17f, 0.13f, 0.96f);
        internal static readonly Color BodyTextColor = new Color(0.93f, 0.90f, 0.84f);

        // ------------------------------------------------------------------
        // Assets e pastas
        // ------------------------------------------------------------------

        internal static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string name = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, name);
        }

        internal static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        internal static Material CreateOrLoadMaterial(string path, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        // ------------------------------------------------------------------
        // Cena 3D: instanciar, medir, posicionar
        // ------------------------------------------------------------------

        internal static Transform NewChild(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, true);
            return go.transform;
        }

        internal static Transform CreateMarker(string name, Vector3 position, float yRotation, Transform parent)
        {
            var marker = new GameObject(name).transform;
            marker.SetParent(parent, true);
            marker.SetPositionAndRotation(position, Quaternion.Euler(0f, yRotation, 0f));
            return marker;
        }

        internal static GameObject InstantiatePrefab(string path, Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogWarning("[Builder] Prefab não encontrado: " + path);
                return null;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (parent != null)
            {
                instance.transform.SetParent(parent, true);
            }

            return instance;
        }

        internal static Bounds MeasureBounds(GameObject go)
        {
            Bounds bounds = default;
            bool hasBounds = false;
            foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>())
            {
                // Bounds de partículas distorcem a medição.
                if (!(renderer is MeshRenderer) && !(renderer is SkinnedMeshRenderer))
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = renderer.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            if (!hasBounds)
            {
                bounds = new Bounds(go.transform.position, Vector3.one);
            }

            return bounds;
        }

        internal static Bounds ProbeBounds(string path)
        {
            GameObject probe = InstantiatePrefab(path, null);
            if (probe == null)
            {
                return new Bounds(Vector3.zero, new Vector3(4f, 3f, 4f));
            }

            probe.transform.position = Vector3.zero;
            probe.transform.rotation = Quaternion.identity;
            Bounds bounds = MeasureBounds(probe);
            Object.DestroyImmediate(probe);
            return bounds;
        }

        /// <summary>Reposiciona para que o centro XZ dos bounds coincida com o alvo e a base (ou topo) fique em targetY.</summary>
        internal static void MoveSoBounds(GameObject go, Vector3 targetXZ, float targetY, bool alignBottom)
        {
            Bounds bounds = MeasureBounds(go);
            float referenceY = alignBottom ? bounds.min.y : bounds.max.y;
            go.transform.position += new Vector3(targetXZ.x - bounds.center.x, targetY - referenceY, targetXZ.z - bounds.center.z);
        }

        internal static GameObject PlaceGrounded(string path, Vector3 centerXZ, float groundY, float yRotation, Transform parent)
        {
            GameObject go = InstantiatePrefab(path, parent);
            if (go == null)
            {
                return null;
            }

            go.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
            MoveSoBounds(go, centerXZ, groundY, true);
            return go;
        }

        internal static GameObject PlaceTopAt(string path, Vector3 centerXZ, float topY, float yRotation, Transform parent)
        {
            GameObject go = InstantiatePrefab(path, parent);
            if (go == null)
            {
                return null;
            }

            go.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
            MoveSoBounds(go, centerXZ, topY, false);
            return go;
        }

        internal static GameObject PlaceCenterAt(string path, Vector3 worldCenter, float yRotation, Transform parent)
        {
            GameObject go = InstantiatePrefab(path, parent);
            if (go == null)
            {
                return null;
            }

            go.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
            Bounds bounds = MeasureBounds(go);
            go.transform.position += worldCenter - bounds.center;
            return go;
        }

        /// <summary>Coloca uma peça com o eixo longo orientado ao longo de X (alongX) ou Z, com flip opcional de 180°.</summary>
        internal static GameObject PlaceOriented(string path, Vector3 centerXZ, float groundY, bool alongX, bool flip, Transform parent)
        {
            Bounds probe = ProbeBounds(path);
            bool longAxisIsX = probe.size.x >= probe.size.z;
            float yRotation = longAxisIsX == alongX ? 0f : 90f;
            if (flip)
            {
                yRotation += 180f;
            }

            return PlaceGrounded(path, centerXZ, groundY, yRotation, parent);
        }

        /// <summary>
        /// Preenche um trecho reto de parede entre dois pontos, ajustando a escala do
        /// eixo longo para fechar o vão, e opcionalmente cria o collider invisível do trecho.
        /// </summary>
        internal static void BuildWallRun(string path, Vector3 start, Vector3 end, bool flipFacing, Transform parent, bool withCollider)
        {
            Vector3 run = end - start;
            run.y = 0f;
            float runLength = run.magnitude;
            if (runLength < 0.1f)
            {
                return;
            }

            Vector3 direction = run / runLength;
            bool runAlongX = Mathf.Abs(direction.x) >= Mathf.Abs(direction.z);

            Bounds probe = ProbeBounds(path);
            bool longAxisIsX = probe.size.x >= probe.size.z;
            float segmentLength = Mathf.Max(probe.size.x, probe.size.z);
            if (segmentLength < 0.05f)
            {
                return;
            }

            float yRotation = longAxisIsX == runAlongX ? 0f : 90f;
            if (flipFacing)
            {
                yRotation += 180f;
            }

            int count = Mathf.Max(1, Mathf.RoundToInt(runLength / segmentLength));
            float fittedLength = runLength / count;
            float scaleFactor = fittedLength / segmentLength;

            for (int i = 0; i < count; i++)
            {
                Vector3 center = start + direction * (fittedLength * (i + 0.5f));
                GameObject segment = InstantiatePrefab(path, parent);
                if (segment == null)
                {
                    return;
                }

                segment.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
                Vector3 localScale = segment.transform.localScale;
                if (longAxisIsX)
                {
                    localScale.x *= scaleFactor;
                }
                else
                {
                    localScale.z *= scaleFactor;
                }

                segment.transform.localScale = localScale;
                MoveSoBounds(segment, center, 0f, true);
            }

            if (withCollider)
            {
                CreateWallCollider(start, end, 3.2f, 0.7f, parent);
            }
        }

        internal static void BuildCarpetRun(string path, float startZ, float endZ, Transform parent)
        {
            float runLength = endZ - startZ;
            if (runLength < 0.1f)
            {
                return;
            }

            Bounds probe = ProbeBounds(path);
            bool longAxisIsX = probe.size.x >= probe.size.z;
            float yRotation = longAxisIsX ? 90f : 0f; // alinha o eixo longo com Z
            float segmentLength = Mathf.Max(probe.size.x, probe.size.z);
            if (segmentLength < 0.05f)
            {
                return;
            }

            int count = Mathf.Max(1, Mathf.RoundToInt(runLength / segmentLength));
            float fittedLength = runLength / count;
            float scaleFactor = fittedLength / segmentLength;

            for (int i = 0; i < count; i++)
            {
                float centerZ = startZ + fittedLength * (i + 0.5f);
                GameObject segment = InstantiatePrefab(path, parent);
                if (segment == null)
                {
                    return;
                }

                segment.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
                Vector3 localScale = segment.transform.localScale;
                if (longAxisIsX)
                {
                    localScale.x *= scaleFactor;
                }
                else
                {
                    localScale.z *= scaleFactor;
                }

                segment.transform.localScale = localScale;
                // Levemente acima do chão para evitar z-fighting.
                MoveSoBounds(segment, new Vector3(0f, 0f, centerZ), 0.015f, true);
            }
        }

        // ------------------------------------------------------------------
        // Colisão invisível (os prefabs binários podem não ter colliders)
        // ------------------------------------------------------------------

        internal static void CreateWallCollider(Vector3 start, Vector3 end, float height, float thickness, Transform parent)
        {
            Vector3 run = end - start;
            run.y = 0f;
            float length = run.magnitude;
            if (length < 0.05f)
            {
                return;
            }

            var go = new GameObject("WallCollider");
            go.transform.SetParent(parent, true);
            go.transform.position = (start + end) * 0.5f + Vector3.up * (height * 0.5f);
            go.transform.rotation = Quaternion.LookRotation(run / length);
            var box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(thickness, height, length);
        }

        internal static void CreateFloorCollider(Vector3 center, float width, float depth, Transform parent)
        {
            var go = new GameObject("FloorCollider");
            go.transform.SetParent(parent, true);
            go.transform.position = new Vector3(center.x, -0.25f, center.z);
            var box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(width, 0.5f, depth);
        }

        internal static GameObject CreateBox(string name, Vector3 center, Vector3 size, Material material, Transform parent)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, true);
            box.transform.position = center;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            return box;
        }

        internal static void CreateTorchLight(Vector3 position, Transform parent, float range = 8f, float intensity = 1.3f)
        {
            var lightGo = new GameObject("TorchLight", typeof(Light));
            lightGo.transform.SetParent(parent, true);
            lightGo.transform.position = position;
            Light pointLight = lightGo.GetComponent<Light>();
            pointLight.type = LightType.Point;
            pointLight.color = new Color(1f, 0.72f, 0.42f); // âmbar (luz de vela da paleta)
            pointLight.intensity = intensity;
            pointLight.range = range;
            pointLight.shadows = LightShadows.None;
        }

        // ------------------------------------------------------------------
        // Helpers de UI
        // ------------------------------------------------------------------

        internal static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        internal static Image CreatePanel(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            return image;
        }

        internal static void AddGoldOutline(GameObject go)
        {
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(Gold.r, Gold.g, Gold.b, 0.8f);
            outline.effectDistance = new Vector2(2f, -2f);
        }

        /// <summary>
        /// Moldura medieval ornamentada: contorno dourado duplo (externo claro,
        /// interno escuro) + cantoneiras em losango nos quatro cantos.
        /// </summary>
        internal static void AddOrnateFrame(GameObject go)
        {
            AddGoldOutline(go);

            var innerOutline = go.AddComponent<Outline>();
            innerOutline.effectColor = new Color(Gold.r * 0.45f, Gold.g * 0.45f, Gold.b * 0.45f, 0.9f);
            innerOutline.effectDistance = new Vector2(4f, -4f);

            var corners = new[]
            {
                (anchor: new Vector2(0f, 0f), offset: new Vector2(2f, 2f)),
                (anchor: new Vector2(1f, 0f), offset: new Vector2(-2f, 2f)),
                (anchor: new Vector2(0f, 1f), offset: new Vector2(2f, -2f)),
                (anchor: new Vector2(1f, 1f), offset: new Vector2(-2f, -2f))
            };

            foreach (var corner in corners)
            {
                Image diamond = CreatePanel("CornerOrnament", go.transform, Gold);
                diamond.raycastTarget = false;
                // Ornamento posicionado por âncora — não participa de layout groups.
                var layoutElement = diamond.gameObject.AddComponent<LayoutElement>();
                layoutElement.ignoreLayout = true;
                SetRect(diamond.rectTransform, corner.anchor, corner.anchor, new Vector2(0.5f, 0.5f), corner.offset, new Vector2(12f, 12f));
                diamond.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
        }

        internal static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions alignment, FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.fontStyle = style;
            tmp.raycastTarget = false;
            return tmp;
        }

        internal static Button CreateButton(Transform parent, string name, string label, float preferredHeight, out TextMeshProUGUI labelText)
        {
            Image image = CreatePanel(name, parent, ButtonBase);
            var layoutElement = image.gameObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = preferredHeight;
            layoutElement.minHeight = preferredHeight * 0.85f;

            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.85f, 0.85f, 0.85f);
            colors.highlightedColor = new Color(1.0f, 0.92f, 0.72f); // hover dourado
            colors.pressedColor = new Color(0.62f, 0.55f, 0.42f);
            colors.selectedColor = new Color(0.92f, 0.88f, 0.78f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            button.colors = colors;
            AddGoldOutline(image.gameObject);

            labelText = CreateText("Label", image.transform, label, 20f, Parchment, TextAlignmentOptions.Center);
            RectTransform labelRect = labelText.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(14f, 6f);
            labelRect.offsetMax = new Vector2(-14f, -6f);
            return button;
        }
    }
}
