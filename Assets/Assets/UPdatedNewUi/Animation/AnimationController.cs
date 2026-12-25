using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    public static AnimationController instance;

    [Header("DATA TYPES")]
    public float startValue;
    public float endValue;
    public float endTime;
    public float delayTime;
    public Ease easeType;

    

    private void Awake()
    {
        instance = this;
    }
    public void Start()
    {
        transform.DOLocalMoveX(startValue, 0f);
        ObjectMovementTowardsX();
    }

    public void ObjectMovementTowardsX()
    {
        transform.DOLocalMoveX(endValue, endTime).SetEase(easeType).SetLoops(-1);
        
    }
    private void OnDisable()
    {
        //transform.DOLocalMoveX(startValue, 0f);
    }


}

