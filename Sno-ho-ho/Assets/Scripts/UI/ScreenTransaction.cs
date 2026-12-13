using UnityEngine;
using System;
using System.Collections;

[RequireComponent(typeof(RectTransform))]
public class ScreenTransaction : MonoBehaviour
{
    public static ScreenTransaction Instance { get; private set; }

    [SerializeField] float completionThreshold = 0.1f;
    [SerializeField] float speed = 5f;
    RectTransform rectTransform;
    Coroutine transitionRoutine;

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(Instance.gameObject);
        }
        Instance = this;

        rectTransform = GetComponent<RectTransform>();
    }

    public void Transition(Vector3 targetPosition, Action callback = null)
    {
        if(transitionRoutine != null) StopCoroutine(transitionRoutine);
        transitionRoutine = StartCoroutine(TransitionRoutine(targetPosition, callback));
    }

    IEnumerator TransitionRoutine(Vector3 targetPosition, Action callback)
    {
        while((rectTransform.localPosition - targetPosition).magnitude > completionThreshold)
        {
            rectTransform.localPosition = Vector3.MoveTowards(rectTransform.localPosition, targetPosition, speed * Time.deltaTime);
            yield return null;
        }

        rectTransform.localPosition = targetPosition;
        callback?.Invoke();
    }
}
