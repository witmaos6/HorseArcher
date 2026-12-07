using UnityEngine;
using UnityEngine.InputSystem;

public class ArrowPointer : MonoBehaviour
{
    private Camera cam;

    [SerializeField] Transform parent;
    [SerializeField] float angleOffset = 0f;

    [Header("ArrowLogic")]
    [SerializeField] SpriteRenderer fillRenderer;
    [SerializeField] SkillID skillId;

    private Material fillMaterial;
    private static readonly int FillId = Shader.PropertyToID("_Fill");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int DirectionId = Shader.PropertyToID("_Direction");

    CharacterSkillManager skillManager;
    float currentCooldownPercent = 0f;
    float chargeRatio = 0f;
    bool isOnCooldown = false;
    bool isOnCharge = false;

    CooldownStateFeature cooldownFeatureState;
    ChargeStateFeature chargeFeatureState;

    private void Awake()
    {
        fillMaterial = fillRenderer.material;
    }
    private void Start()
    {
        cam = Camera.main;

        skillManager = GetComponentInParent<CharacterSkillManager>();
        
    }

    void LateUpdate()
    {
        Move();

        SetCooldownPercent();
        SetChargePercent();
        SetPointer();
    }

    void Move()
    {
        if (Mouse.current != null && cam != null)
        {
            Vector3 mouseScreenPos = Mouse.current.position.ReadValue();

            float distanceFromCamera = Mathf.Abs(cam.transform.position.z);
            mouseScreenPos.z = distanceFromCamera;

            Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mouseScreenPos);
            mouseWorldPos.z = 0f;
            transform.localPosition = transform.parent.InverseTransformPoint(mouseWorldPos);

            Vector3 direction = transform.position - parent.position;
            if(direction.sqrMagnitude > 0f)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle + angleOffset);
            }
        }
        else
        {
            cam = Camera.main;
        }
    }

    void SetCooldownPercent()
    {
        if (skillManager == null)
            return;

        if(cooldownFeatureState == null)
        {
            if (!skillManager.TryGetFeatureState(skillId, out cooldownFeatureState))
                return;
        }

        currentCooldownPercent = Mathf.Clamp(cooldownFeatureState.CurrentCooldown / cooldownFeatureState.Duration, 0f, 1f);
        isOnCooldown = cooldownFeatureState.IsOnCooldown;
    }

    void SetChargePercent()
    {
        if (skillManager == null)
            return;

        if(chargeFeatureState == null)
        {
            if (!skillManager.TryGetFeatureState(skillId, out chargeFeatureState))
                return;
        }

        chargeRatio = Mathf.Clamp(chargeFeatureState.CurrentCharge / chargeFeatureState.MaxCharge, 0f, 1f);
        isOnCharge = chargeFeatureState.IsCharging;
    }

    void SetPointer()
    {
        Color color = Color.white;
        float fill = 1f;
        bool bottomToTop = true;

        if(isOnCharge)
        {
            if (chargeRatio < 1f)
            {
                fill = chargeRatio;
                color = Color.yellow;
            }
            else
            {
                color = Color.red;
            }
        }
        else if(isOnCooldown)
        {
            if (currentCooldownPercent > 0f)
            {
                fill = 1f - currentCooldownPercent;
                color = Color.black;
                bottomToTop = false;
            }
            else
            {
                color = Color.white;
            }
        }

        fillMaterial.SetFloat(FillId, fill);
        fillMaterial.SetFloat(DirectionId, bottomToTop ? 0f : 1f);
        fillMaterial.SetColor(ColorId, color);
    }

    private void OnDestroy()
    {
        if(fillMaterial != null)
            Destroy(fillMaterial);
    }
}
