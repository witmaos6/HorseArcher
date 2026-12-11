using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    Alive = 0,
    Dead = 1,
    Skill = 2
}

[RequireComponent(typeof(CharacterSkillManager))]
public class EnemySkillController : MonoBehaviour
{
    [SerializeField] TransformRequestEvent playerTransformRequest;
    private Transform playerTransform;

    [SerializeField] EnemySkillSet enemySkillSet;
    [SerializeField] List<GameEvent> responseEvent;

    CharacterSkillManager characterSkillManager;

    List<EnemySkillEntry> attackSkillEntryList = new List<EnemySkillEntry>();
    List<EnemySkillEntry> SensorSkillEntryList = new List<EnemySkillEntry>();

    EnemyState enemyState = EnemyState.Alive; // 별도의 State 컴포넌트로 이전할 수 있음
    public EnemyState EnemyState { get { return enemyState; } }
    public void SetState(EnemyState inEnemyState) {  enemyState = inEnemyState; }

    private void Awake()
    {
        characterSkillManager = GetComponent<CharacterSkillManager>();
        GiveSkills();
    }

    void GiveSkills()
    {
        foreach (EnemySkillEntry attackSkillEntry in enemySkillSet.Get(EnemySkillType.Attack))
        {
            characterSkillManager.GiveSkill(attackSkillEntry.skillEntry);
        }
        foreach (EnemySkillEntry responseSkillEntry in enemySkillSet.Get(EnemySkillType.Response))
        {
            characterSkillManager.GiveSkill(responseSkillEntry.skillEntry);
        }
        foreach (EnemySkillEntry sensorSkillEntry in enemySkillSet.Get(EnemySkillType.Sensor))
        {
            characterSkillManager.GiveSkill(sensorSkillEntry.skillEntry);
        }
    }

    void Start()
    {
        if (!GameEventManager.Raise(playerTransformRequest, out Transform outPlayerTransform))
        {
            Debug.Log("playerTransformRequest is null");
        }
        else
        {
            playerTransform = outPlayerTransform;
        }

        BindingResponeSkill();
    }

    void BindingResponeSkill()
    {
        foreach (EnemySkillEntry responseSkillEntry in enemySkillSet.Get(EnemySkillType.Response))
        {
            
        }
    }

    void Update()
    {
        if (playerTransform != null && enemyState == EnemyState.Alive)
        {
            CheckAttackList();
        }
        if(playerTransform != null && enemyState == EnemyState.Alive)
        {
            CheckSensorList();
        }
    }

    void CheckAttackList()
    {
        attackSkillEntryList.Clear();

        float totalWeights = 0f;

        foreach (EnemySkillEntry attackSkillEntry in enemySkillSet.Get(EnemySkillType.Attack))
        {
            if (attackSkillEntry.CanActivate(transform, playerTransform, out EnemySkillEntry canSkillEntry))
            {
                SkillID skillID = canSkillEntry.skillEntry.SkillID;

                if(characterSkillManager.CanActivateSkill(skillID))
                {
                    attackSkillEntryList.Add(canSkillEntry);
                    totalWeights += canSkillEntry.weight;
                }
            }
        }
        
        if(attackSkillEntryList.Count > 0)
        {
            RandomAttack(totalWeights);
        }
    }

    void RandomAttack(float totalWeights)
    {
        float random = Random.Range(0, totalWeights);
        float currWeight = 0f;
        SkillID activateSkillId = -1;

        foreach (EnemySkillEntry attackSkillEntry in attackSkillEntryList)
        {
            currWeight += attackSkillEntry.weight;
            if(random <= currWeight)
            {
                activateSkillId = attackSkillEntry.skillEntry.SkillID;
                break;
            }
        }

        if(activateSkillId >= 0)
        {
            enemyState = EnemyState.Skill;
            characterSkillManager.TryActivateSkill(activateSkillId, SetStateAlive);
        }
    }

    void CheckSensorList()
    {
        SensorSkillEntryList.Clear();

        float totalWeights = 0f;

        foreach (EnemySkillEntry sensorSkillEntry in enemySkillSet.Get(EnemySkillType.Sensor))
        {
            if (sensorSkillEntry.CanActivate(transform, playerTransform, out EnemySkillEntry canSkillEntry))
            {
                SkillID skillID = canSkillEntry.skillEntry.SkillID;

                if (characterSkillManager.CanActivateSkill(skillID))
                {
                    SensorSkillEntryList.Add(canSkillEntry);
                    totalWeights += canSkillEntry.weight;
                }
            }
        }

        if(SensorSkillEntryList.Count > 0)
        {
            RandomSensorSkill(totalWeights);
        }
    }

    void RandomSensorSkill(float totalWeights)
    {
        float random = Random.Range(0, totalWeights);
        float currWeight = 0f;
        SkillID activateSkillId = -1;

        foreach (EnemySkillEntry sensorSkillEntry in SensorSkillEntryList)
        {
            currWeight += sensorSkillEntry.weight;
            if (random <= currWeight)
            {
                activateSkillId = sensorSkillEntry.skillEntry.SkillID;
                break;
            }
        }

        if (activateSkillId >= 0)
        {
            enemyState = EnemyState.Skill;
            characterSkillManager.TryActivateSkill(activateSkillId, SetStateAlive);
        }
    }

    void SetStateAlive()
    {
        enemyState = EnemyState.Alive;
    }
}
