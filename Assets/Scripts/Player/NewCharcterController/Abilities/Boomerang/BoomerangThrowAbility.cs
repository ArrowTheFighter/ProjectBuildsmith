using UnityEngine;
using DG.Tweening;

public class BoomerangThrowAbility : PlayerAbility
{

    bool IsThrowing;
    public float damageStrength = 1;
    public AttackType[] attackTypes;
    GameObject boomerang;
    GameObject TargetEffect;
    Transform closestHit;

    Vector3 targetPos;
    Vector3 flyDir;
    bool movingAway;
    public float speed = 40;
    float currentSpeed;
    public float maxDistance = 30;
    public float radiusCheck = 9;
    LayerMask targetableLayers;
    float spinSpeed = 1000;

    public void Start()
    {
        targetableLayers = 1 << 15;
    }

    public override void UpdateAbility()
    {

        if (!IsThrowing)
        {
            if(Camera.main == null || Camera.main.transform == null) return;
            Vector3 checkDir = Camera.main.transform.forward;
            RaycastHit[] TargetCheck = Physics.SphereCastAll(transform.position, radiusCheck, checkDir, maxDistance, targetableLayers);
            if (TargetCheck.Length > 0)
            {
                closestHit = TargetCheck[0].transform;
                float closestDot = Vector3.Dot(checkDir, transform.position - TargetCheck[0].transform.transform.position);
                foreach (RaycastHit hit in TargetCheck)
                {
                    float dotProduct = Vector3.Dot(checkDir,hit.transform.position - transform.position);
                    if(dotProduct > closestDot)
                    {
                        closestDot = dotProduct;
                        closestHit = hit.transform;
                    }
                    // if (Vector3.Distance(hit.transform.position, transform.position) < Vector3.Distance(closestHit.position, transform.position))
                    // {
                    //     closestHit = hit.transform;
                    // }
                }
            }
            else
            {
                closestHit = null;
            }
            if (TargetEffect == null && closestHit != null)
            {
                print("spawning target particle");
                TargetEffect = Instantiate(ScriptRefrenceSingleton.instance.playerParticlesManager.GetTargetParticlePrefab(), closestHit.position, Quaternion.identity);
            }
            else if (TargetEffect != null && closestHit == null)
            {
                print("destroying target particle");
                Destroy(TargetEffect);
            }
            if (TargetEffect != null && closestHit != null)
            {
                if (Physics.Raycast(Camera.main.transform.position, (closestHit.position - Camera.main.transform.position).normalized, out RaycastHit hitInfo, maxDistance * 2, targetableLayers))
                {
                    Vector3 hitPos = hitInfo.point;
                    TargetEffect.transform.position = hitPos - (closestHit.position - Camera.main.transform.position).normalized * 0.25f;
                }
                else
                {
                    TargetEffect.transform.position = closestHit.position;
                 }
            }
            
        }

        if (ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["BasicAttack"].ReadValue<float>() > 0)
        {
            if (!IsThrowing)
            {
                if (!characterMovement.MovementControlledByAbility)
                {
                    IsThrowing = true;
                    if (characterMovement.grounded)
                    {
                        characterMovement.OnBasicAttack?.Invoke();
                        Invoke("Throw", 0.2f);
                    }
                    else
                    {
                        Throw();
                     }
                }
            }

        }

        //if (Time.time > finishThrowDelay) IsThrowing = false;

        if (boomerang != null)
        {
            boomerang.transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
            boomerang.transform.position += flyDir.normalized * currentSpeed * Time.deltaTime;

            if (movingAway)
            {

                if (Vector3.Distance(boomerang.transform.position, targetPos) < 1 || (Vector3.Distance(boomerang.transform.position, transform.position) > maxDistance * 1.5f))
                {
                    DOVirtual.Float(speed, 0, 0.5f, (value) =>
                    {
                        currentSpeed = value;
                    }).OnComplete(() =>
                    {
                        movingAway = false;
                        DOVirtual.Float(0, speed, 0.5f, (value) => { currentSpeed = value; });
                    });
                }
                LayerMask layerMask = ~(1 << 2);
                if (Physics.Raycast(boomerang.transform.position, flyDir, out RaycastHit hitInfo, currentSpeed * Time.deltaTime + 0.1f, layerMask))
                {
                    //Boomerang hit something
                    Debug.Log($"boomerang hit {hitInfo.transform.gameObject.name}", hitInfo.transform.gameObject);
                    if (hitInfo.collider.TryGetComponent(out IDamagable component))
                    {
                        if (hitInfo.collider.transform.tag != "Player")
                        {
                            component.TakeDamage(1, new AttackType[] { AttackType.Simple }, boomerang);

                        }
                    }
                    else if (hitInfo.collider.transform.parent != null && hitInfo.collider.transform.parent.TryGetComponent(out IDamagable parent_component))
                    {
                        if (hitInfo.collider.transform.parent.tag != "Player")
                        {
                            parent_component.TakeDamage(1, new AttackType[] { AttackType.Simple }, boomerang);
                        }
                    }
                    AudioCollection audioCollection = ScriptRefrenceSingleton.instance.playerAudioManager.GetAudioClipByID("BoomerangHit");
                    ScriptRefrenceSingleton.instance.soundFXManager.PlayRandomSoundCollection(boomerang.transform, audioCollection);
                    Instantiate(ScriptRefrenceSingleton.instance.playerParticlesManager.GetParticlePredabByID("BoomerangHit"), boomerang.transform.position, Quaternion.identity);
                    movingAway = false;
                }
            }
            else
            {
                targetPos = transform.position;
                flyDir = targetPos - boomerang.transform.position;
                if (Vector3.Distance(boomerang.transform.position, targetPos) < 1)
                {
                    Destroy(boomerang);
                    IsThrowing = false;
                    ScriptRefrenceSingleton.instance.hotbarManager.ShowActiveItem();
                }
            }

        }

    }

    public void Throw()
    {
        ScriptRefrenceSingleton.instance.hotbarManager.HideActiveItem();
        if (TargetEffect != null)
        {
            Destroy(TargetEffect);
        }
        IsThrowing = true;
        currentSpeed = speed;

        Vector3 dir = Camera.main.transform.forward;
        //dir.y = 0;
        targetPos = transform.position + dir.normalized * maxDistance + Vector3.up * 2.5f;
        if (closestHit != null)
        {
            targetPos = closestHit.position;
        }

        flyDir = targetPos - transform.position;
        boomerang = Instantiate(ScriptRefrenceSingleton.instance.playerParticlesManager.GetParticlePredabByID("Boomerang"), transform.position + dir.normalized, Quaternion.identity);
        movingAway = true;

        AudioCollection boomerangThrowCollection1 = ScriptRefrenceSingleton.instance.playerAudioManager.GetAudioClipByID("BoomerangThrow1");
        AudioCollection boomerangThrowCollection2 = ScriptRefrenceSingleton.instance.playerAudioManager.GetAudioClipByID("BoomerangThrow2");

        ScriptRefrenceSingleton.instance.soundFXManager.PlayRandomSoundCollection(transform, boomerangThrowCollection1, boomerangThrowCollection2);

    }

    public override void FixedUpdateAbility()
    {
        return;
    }

    public override void ResetAbility()
    {
        if (TargetEffect != null)
        {
            DestroyImmediate(TargetEffect);
        }
        if (boomerang != null)
        {
            Destroy(boomerang);
         }
    }

   
}
