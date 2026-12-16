using UnityEngine;

/// <summary>
/// Следит за углом открытия двери и один раз показывает экран победы,
/// когда дверь распахнута достаточно широко.
/// Вешается на створку двери (объект с HingeJoint).
/// </summary>
public class EscapeWinTrigger : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private HingeJoint doorHinge;
    [SerializeField] private WinScreen winScreen;

    [Header("Условие победы")]
    [Tooltip("На сколько градусов должна открыться дверь")]
    [SerializeField] private float openAngle = 55f;

    [Tooltip("Сколько секунд дверь должна оставаться открытой")]
    [SerializeField] private float openHold = 0.3f;

    private float startAngle;
    private float openTimer;
    private bool fired;

    private void Awake()
    {
        if (doorHinge == null)
            doorHinge = GetComponent<HingeJoint>();

        startAngle = doorHinge != null ? doorHinge.angle : 0f;
    }

    private void Update()
    {
        if (fired || doorHinge == null || winScreen == null)
            return;

        float opened = Mathf.Abs(Mathf.DeltaAngle(startAngle, doorHinge.angle));

        if (opened < openAngle)
        {
            openTimer = 0f;
            return;
        }

        openTimer += Time.deltaTime;

        if (openTimer < openHold)
            return;

        fired = true;
        winScreen.Show();
    }
}
