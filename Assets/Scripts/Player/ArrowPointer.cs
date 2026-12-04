using UnityEngine;
using UnityEngine.InputSystem;

public class ArrowPointer : MonoBehaviour
{
    private Camera cam;

    [SerializeField] Transform parent;
    [SerializeField] float angleOffset = 0f;

    [Header("ArrowLogic")]
    [SerializeField] SpriteRenderer fillRenderer;
    [SerializeField] SkillID cooldownSkillID;

    private Material fillMaterial;
    private static readonly int FillId = Shader.PropertyToID("_Fill");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    CharacterSkillManager skillManager;
    float currentCooldownPercent = 0f;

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

        if (!skillManager.TryGetCooldown(cooldownSkillID, out float currentCooldown, out float totalCooldown))
            return;

        currentCooldownPercent = Mathf.Max(0f, currentCooldown / totalCooldown);

        if(currentCooldownPercent <= 0f)
        {
            SetPointer(1f, Color.white);
        }
        else
        {
            SetPointer(1f, Color.black);
        }
    }

    void SetChargePercent()
    {
        //if(chargeRatio < 1f)
        //{
        //    SetPointer(chargeRatio, Color.yellow);
        //}
        //else
        //{
        //    SetPointer(chargeRatio, Color.red);
        //}
    }

    void SetPointer(float fill, Color color)
    {
        fillMaterial.SetFloat(FillId, fill);
        fillMaterial.SetColor(ColorId, color);
    }

    private void OnDestroy()
    {
        if(fillMaterial != null)
            Destroy(fillMaterial);
    }
}
