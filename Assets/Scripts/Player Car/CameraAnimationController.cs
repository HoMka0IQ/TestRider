using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CameraAnimationController : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;

    [SerializeField] Transform startPoint;
    [SerializeField] Transform inGamePoint;
    private Coroutine moveCoroutine;
    private void Start()
    {
        cameraTransform.position = startPoint.position;
        cameraTransform.rotation = startPoint.rotation;
    }
    public void PlaceCameraInGamePoint()
    {
        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveCameraToPoint(inGamePoint, 1f));
    }

    private IEnumerator MoveCameraToPoint(Transform target, float duration)
    {
        float elapsed = 0f;
        Vector3 startPos = cameraTransform.position;
        Quaternion startRot = cameraTransform.rotation;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            cameraTransform.position = Vector3.Lerp(startPos, target.position, t);
            cameraTransform.rotation = Quaternion.Slerp(startRot, target.rotation, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        cameraTransform.position = target.position;
        cameraTransform.rotation = target.rotation;



    }
}
