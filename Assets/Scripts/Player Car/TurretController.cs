using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class TurretController : MonoBehaviour
{
    private Vector2 lastTouchPosition;
    private bool canMove;

    [Header("Rotation Settings")]
    [SerializeField] float movementSmooth;    
    public float rotationSpeed = 2f;
    [SerializeField] float maxRotationAngle = 80f;
    public Vector2 currentRotate;
    private float targetRotate;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // Початок перетягування
                lastTouchPosition = touch.position;
                if (!EventSystem.current.IsPointerOverGameObject(0))
                {
                    canMove = true;
                }
            }
            else if (touch.phase == TouchPhase.Moved && canMove)
            {
                // Рух перетягування
                Vector2 deltaPosition = touch.position - lastTouchPosition;
                // Оновлюємо цільовий кут повороту
                targetRotate += deltaPosition.x * rotationSpeed * Time.deltaTime;
                targetRotate = Mathf.Clamp(targetRotate, -maxRotationAngle, maxRotationAngle);
                // Оновлюємо позицію для наступного кадру
                lastTouchPosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                // Завершення перетягування
                canMove = false;
            }
        }
        // Плавно наближаємо поточний кут до цільового
        currentRotate.x = Mathf.Lerp(currentRotate.x, targetRotate, movementSmooth * Time.deltaTime);
        // Застосовуємо поворот до турелі
        transform.rotation = Quaternion.Euler(0, currentRotate.x, 0);
    }
}
