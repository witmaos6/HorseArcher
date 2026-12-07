using UnityEngine;

public class LifetimeComponent : MonoBehaviour
{
    enum Type
    { 
        TimeBase = 0,
        TravelDistance = 1,
        Both = 2,
    }

    // 오브젝트 풀링 도입 시 수정 필요

    [Header("Lifetime")]
    [SerializeField] Type type = Type.TimeBase;
    [SerializeField] float destroyTime = 1.0f;
    [SerializeField] float destroyDistsance = 1.0f;

    bool isDestroy = false;
    Vector3 beginPos = Vector3.zero;
    float currentTime = 0f;

    void Start()
    {
        beginPos = transform.position;
    }

    private void Update()
    {
        if(type == Type.Both)
        {
            CheckTime();
            CheckDistance();
        }
        else if(type == Type.TimeBase)
        {
            CheckTime();
        }
        else if(type == Type.TravelDistance)
        {
            CheckDistance();
        }
    }

    void CheckTime()
    {
        currentTime += Time.deltaTime;
        if (currentTime >= destroyTime)
        {
            if(isDestroy == false)
            {
                isDestroy = true;
                Destroy(gameObject);
            }
        }
    }

    void CheckDistance()
    {
        float distance = Vector3.Distance(beginPos, transform.position);
        if(distance >= destroyDistsance)
        {
            if(isDestroy == false)
            {
                isDestroy = true;
                Destroy(gameObject);
            }
        }
    }

    public void SetDestroyDistance(float distance)
    {
        destroyDistsance = distance;
    }
}
