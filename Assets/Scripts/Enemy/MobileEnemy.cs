using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MobileEnemy : BaseEnemy
{
    [Header("Mobile Enemy Stats")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private Animator animator;
    [Header("Slowdown Settings")]
    [SerializeField] private float slowDownMultiplier = 0.5f; // Наскільки сповільнюється
    [SerializeField] private float slowDownDuration = 0.25f; // Скільки триває сповільнення
    [SerializeField] private float speedRestoreRate = 5f; // Швидкість відновлення

    private float currentSpeedMultiplier = 1f;
    private float slowDownTimer = 0f;
    private float baseMoveSpeed;
    private float baseAnimSpeed = 1f;

    protected override void Start()
    {
        base.Start();
        baseMoveSpeed = moveSpeed;
        if (animator != null)
            baseAnimSpeed = animator.speed;
    }

    void Update()
    {
        // Відновлення швидкості після сповільнення
        if (currentSpeedMultiplier < 1f)
        {
            slowDownTimer -= Time.deltaTime;
            if (slowDownTimer <= 0f)
            {
                currentSpeedMultiplier = Mathf.MoveTowards(currentSpeedMultiplier, 1f, speedRestoreRate * Time.deltaTime);
                if (animator != null)
                    animator.speed = Mathf.Lerp(baseAnimSpeed * slowDownMultiplier, baseAnimSpeed, 1f - currentSpeedMultiplier);
            }
        }
        else
        {
            currentSpeedMultiplier = 1f;
            if (animator != null)
                animator.speed = baseAnimSpeed;
        }

        if (target != null)
        {
            animator.SetBool("Run", true);
            // Поворот до цілі (тільки по осі Y)
            Vector3 direction = (target.transform.position - transform.position).normalized;
            direction.y = 0; // Ігноруємо вісь Y, щоб не нахиляти ворога
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
            }

            // Рух тільки вперед по локальній осі Z
            transform.position += transform.forward * baseMoveSpeed * currentSpeedMultiplier * Time.deltaTime;
        }
    }
    public override void TakeDamageAction()
    {
        base.TakeDamageAction();
        // Сповільнення ворога
        currentSpeedMultiplier = slowDownMultiplier;
        slowDownTimer = slowDownDuration;
        if (animator != null)
            animator.speed = baseAnimSpeed * slowDownMultiplier;
        Debug.Log("Here");
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerData>().Damage(damage); // Наносимо шкоду гравцеві
            Destroy(gameObject); // Знищуємо мобільного ворога після зіткнення
        }
    }
}
