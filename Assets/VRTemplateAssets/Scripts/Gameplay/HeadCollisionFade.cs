using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class HeadCollisionFade : MonoBehaviour
{
    [Header("Затемнение")]
    [SerializeField] private float fadeSpeed = 8f;
    [SerializeField] private float maxAlpha = 1f;
    [SerializeField] private Color fadeColor = Color.black;
    [SerializeField] private Vector3 fadeQuadLocalPosition = new Vector3(0f, 0f, 0.02f);
    [SerializeField] private Vector3 fadeQuadLocalScale = new Vector3(0.5f, 0.5f, 0.5f);

    [Header("Фильтр столкновений")]
    [SerializeField] private bool ignoreTriggerColliders = true;
    [SerializeField] private bool ignoreGrabInteractables = true;

    private readonly HashSet<Collider> blockingColliders = new HashSet<Collider>();
    private Material fadeMaterial;
    private float currentAlpha;
    private Transform xrOriginRoot;

    private void Awake()
    {
        xrOriginRoot = transform.root;
        EnsureFadeRenderer();
        SetAlpha(0f);
    }

    private void Update()
    {
        // Чистим уничтоженные/выключенные коллайдеры.
        blockingColliders.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);

        float targetAlpha = blockingColliders.Count > 0 ? maxAlpha : 0f;
        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);
        SetAlpha(currentAlpha);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (ShouldBlock(other))
            blockingColliders.Add(other);
    }

    private void OnTriggerStay(Collider other)
    {
        if (ShouldBlock(other))
            blockingColliders.Add(other);
        else
            blockingColliders.Remove(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other != null)
            blockingColliders.Remove(other);
    }

    private bool ShouldBlock(Collider other)
    {
        if (other == null)
            return false;

        if (ignoreTriggerColliders && other.isTrigger)
            return false;

        // Не реагируем на коллайдеры самого XR Origin / камеры.
        if (xrOriginRoot != null && other.transform.IsChildOf(xrOriginRoot))
            return false;

        if (ignoreGrabInteractables)
        {
            // Игнорируем интерактивные предметы, чтобы экран не чернел,
            // когда игрок подносит ключ/ножницы/банан близко к лицу.
            if (other.GetComponentInParent<XRGrabInteractable>() != null)
                return false;
            if (other.attachedRigidbody != null && other.attachedRigidbody.GetComponentInParent<XRGrabInteractable>() != null)
                return false;
        }

        return true;
    }

    private void EnsureFadeRenderer()
    {
        Transform existing = transform.Find("HeadFadeQuad");
        GameObject quad;
        if (existing != null)
        {
            quad = existing.gameObject;
        }
        else
        {
            quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "HeadFadeQuad";
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = fadeQuadLocalPosition;
            quad.transform.localRotation = Quaternion.identity;
            quad.transform.localScale = fadeQuadLocalScale;

            // Коллайдер квадрата не нужен.
            Collider quadCollider = quad.GetComponent<Collider>();
            if (quadCollider != null)
                Destroy(quadCollider);
        }

        MeshRenderer renderer = quad.GetComponent<MeshRenderer>();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
            shader = Shader.Find("Unlit/Color");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        fadeMaterial = new Material(shader);
        fadeMaterial.name = "HeadFade_Runtime";
        ApplyColorToMaterial(0f);
        renderer.material = fadeMaterial;
    }

    private void SetAlpha(float alpha)
    {
        currentAlpha = Mathf.Clamp01(alpha);
        if (fadeMaterial == null)
            return;

        ApplyColorToMaterial(currentAlpha);

        // Когда полностью прозрачно, можно выключить рендер квадрата.
        Renderer r = GetComponentInChildren<MeshRenderer>();
        if (r != null && r.gameObject.name == "HeadFadeQuad")
            r.enabled = currentAlpha > 0.001f;
    }

    private void ApplyColorToMaterial(float alpha)
    {
        Color c = fadeColor;
        c.a = alpha;
        if (fadeMaterial.HasProperty("_BaseColor"))
            fadeMaterial.SetColor("_BaseColor", c);
        if (fadeMaterial.HasProperty("_Color"))
            fadeMaterial.SetColor("_Color", c);

        // Для URP Unlit делаем прозрачный режим на всякий случай.
        if (fadeMaterial.HasProperty("_Surface"))
            fadeMaterial.SetFloat("_Surface", 1f); // Transparent
        if (fadeMaterial.HasProperty("_ZWrite"))
            fadeMaterial.SetFloat("_ZWrite", 0f);
        if (fadeMaterial.HasProperty("_SrcBlend"))
            fadeMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (fadeMaterial.HasProperty("_DstBlend"))
            fadeMaterial.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        fadeMaterial.renderQueue = (int)RenderQueue.Transparent;
    }
}
