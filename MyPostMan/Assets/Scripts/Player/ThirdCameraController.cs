using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target; // Ссылка на пустышку Player

    [Header("Distance & Zoom")]
    [SerializeField]
    private float currentDistance = 6f;
    [SerializeField] private float minDistance = 3f;
    [SerializeField] private float maxDistance = 12f;
    [SerializeField] private float zoomSpeed = 2f;

    [Header("Input")]
    [SerializeField] private InputActionReference zoomAction; // Наше действие Zoom
    [Header("Rotation")]
    [SerializeField] private float pitch = 20f; // Угол наклона камеры (Y)
    private float yaw; // Угол поворота вокруг оси (X)

    private bool isNotLook = true;

    private Vector3 camVel;

    private void OnEnable()
    {
        if (zoomAction != null) zoomAction.action.Enable();
    }
    private void OnDisable()
    {
        if (zoomAction != null) zoomAction.action.Disable();
    }
    private void Start()
    {
        // Смотрим на пингвина при старте
        yaw = target.eulerAngles.y;
        Invoke("StartLookAt", 3f);
    }

    private void StartLookAt()
    {
        isNotLook = false;
    }

    private void LateUpdate()
    {
        if (isNotLook) return;
        bool hitThisFrame = false;
        // 1. Обработка зума (колесико)
        HandleZoom();
        // 2. Обработка вращения (если захотите добавить зажатую ПКМ)
        // HandleRotation();
        Vector3 shoulder = target.position + Vector3.up * 1.5f;
           
        Vector3 targetForward = target.forward;
        Vector3 desiredPosition = target.position - (targetForward * currentDistance);
        desiredPosition.y = target.position.y + 1.2f + 0.1f * currentDistance; // 2f - примерная высота камеры над землей
        if (Physics.Linecast(shoulder, desiredPosition, out RaycastHit hit, LayerMask.GetMask("Default")))
        {
            desiredPosition = hit.point + hit.normal * 0.2f;
            hitThisFrame = hit.collider != null;
        }
        // 3. Установка позиции
        if (hitThisFrame) transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref camVel, 0.1f);
        else transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * 10f);
        //transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * 10f);
        //Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        //Vector3 position = target.position - (rotation * Vector3.forward * currentDistance);
        //transform.position = position;
        //transform.LookAt(target);
        Vector3 lookAtPoint = target.position + (targetForward * 2f); // Смотрим на 2 метра перед пингвином
        transform.LookAt(lookAtPoint);
    }
    private void HandleZoom()
    {
        // Читаем значение из новой Input System. Оно будет очень маленьким (0.1, -0.1)
        float scrollInput = zoomAction.action.ReadValue<float>();
        if (Mathf.Abs(scrollInput) > 0.01f) // Порог отсечения шума
        { // Умножаем на чувствительность, чтобы зум был заметным
            currentDistance -= scrollInput * zoomSpeed;
            // Ограничиваем дистанцию
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }
    }

    // (Опционально) Вращение камеры мышью
    private void HandleRotation()
    {
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * 0.2f;
            pitch -= delta.y * 0.2f;
            pitch = Mathf.Clamp(pitch, -10, 60); // Не даем камере перевернуться
        }
    }
}
