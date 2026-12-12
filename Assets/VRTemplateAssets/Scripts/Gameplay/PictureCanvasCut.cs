using UnityEngine;

public class PictureCanvasCut : MonoBehaviour
{
    [Header("Холст")]
    [SerializeField] private Renderer canvasRenderer;
    [SerializeField] private Texture tornTexture;
    [SerializeField] private string texturePropertyName = "baseColorTexture";
    [SerializeField] private bool hideCanvasAfterCut = true;

    [Header("Код за холстом")]
    [SerializeField] private GameObject codeObject;

    [Header("Состояние")]
    [SerializeField] private bool isCut;

    private void Awake()
    {
        if (canvasRenderer == null)
            canvasRenderer = GetComponent<Renderer>();

        // Код скрыт, пока холст целый.
        if (codeObject != null)
            codeObject.SetActive(isCut);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCut)
            return;

        // Реагируем только на ножницы (любой коллайдер ножниц, в т.ч. кончик-триггер).
        ScissorsCutter cutter = other.GetComponent<ScissorsCutter>();
        if (cutter == null)
            cutter = other.GetComponentInParent<ScissorsCutter>();
        if (cutter == null)
            return;

        CutCanvas();
    }

    private void CutCanvas()
    {
        isCut = true;

        if (canvasRenderer != null)
        {
            if (tornTexture != null)
            {
                // Создаём экземпляр материала для этого объекта, чтобы не менять общий материал ассета.
                Material mat = canvasRenderer.material;

                if (!string.IsNullOrEmpty(texturePropertyName) && mat.HasProperty(texturePropertyName))
                {
                    mat.SetTexture(texturePropertyName, tornTexture);
                }
                else if (mat.HasProperty("baseColorTexture"))
                {
                    mat.SetTexture("baseColorTexture", tornTexture);
                }
                else if (mat.HasProperty("_BaseMap"))
                {
                    mat.SetTexture("_BaseMap", tornTexture);
                }
                else
                {
                    mat.mainTexture = tornTexture;
                }
            }

            if (hideCanvasAfterCut)
                canvasRenderer.enabled = false;
        }

        if (codeObject != null)
            codeObject.SetActive(true);
    }
}

