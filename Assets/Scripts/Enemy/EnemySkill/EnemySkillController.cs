using System.Collections.Generic;
using UnityEngine;

enum EnemyState
{
    Alive,
    Skill,
    Dead,
}

[RequireComponent(typeof(CharacterSkillManager))]
public class EnemySkillController : MonoBehaviour
{
    [SerializeField] TransformRequestEvent playerTransformRequest;
    private Transform playerTransform;

    [SerializeField] EnemySkillSet enemySkillSet;
    [SerializeField] HashSet<GameEvent> ResponseEvent;

    CharacterSkillManager characterSkillManager;

    List<EnemySkillEntry> attackSkillIdList = new List<EnemySkillEntry>();

    EnemyState enemyState = EnemyState.Alive;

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
    }

    void Update()
    {
        if (playerTransform != null)
        {
            CheckAttackList();
        }
    }

    void CheckAttackList()
    {
        attackSkillIdList.Clear();

        float totalWeights = 0f;

        foreach (EnemySkillEntry attackSkillEntry in enemySkillSet.Get(EnemySkillType.Attack))
        {
            if (attackSkillEntry.CanActivate(transform, playerTransform, out EnemySkillEntry canSkillEntry))
            {
                SkillID skillID = canSkillEntry.skillEntry.SkillID;

                if(characterSkillManager.CanActivateSkill(skillID))
                {
                    attackSkillIdList.Add(canSkillEntry);
                    totalWeights += canSkillEntry.weight;
                }
            }
        }
        
        if(attackSkillIdList.Count > 0 && enemyState == EnemyState.Alive)
        {
            RandomAttack(totalWeights);
        }
    }

    void RandomAttack(float totalWeights)
    {
        float random = Random.Range(0, totalWeights);
        float currWeight = 0f;
        SkillID activateSkillId = -1;

        foreach (EnemySkillEntry attackSkillEntry in attackSkillIdList)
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
            characterSkillManager.TryActivateSkill(activateSkillId);
        }
    }
}
