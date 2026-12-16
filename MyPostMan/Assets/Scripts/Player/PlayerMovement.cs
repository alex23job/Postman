using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference slideAction;
    [SerializeField] private InputActionReference pullAction;
    [SerializeField] private Transform modelTransform; // Ссылка на дочерний объект с пингвином

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float slideSpeed = 8f;
    [SerializeField] private float jumpForce = 4f;
    //[SerializeField] private float edgeCheckDistance = 0.5f; // Как далеко вперед светить лучом
    //[SerializeField] private float edgeCheckHeight = 0.1f; // На какой высоте от пола светить
    [SerializeField] private LayerMask groundLayer;

    [Header("Colliders")]
    [SerializeField] private CapsuleCollider standCollider;

    [SerializeField] private Transform postRoom;

    [SerializeField] private GameObject postBox;
    private bool isPostBox = false;

    private Rigidbody rb;
    private Animator animator;
    private Vector2 inputVector;
    private bool isGrounded;
    private float multSpeed = 1f;
    private Vector3 villagePos;

    public bool IsPostBox {  get { return isPostBox; } }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>(); // Включаем действия ввода
        if (moveAction != null) moveAction.action.Enable();
        if (jumpAction != null) jumpAction.action.Enable();
        if (slideAction != null) slideAction.action.Enable();
        if (pullAction != null) pullAction.action.Enable();

        standCollider = GetComponent<CapsuleCollider>(); // Убедитесь, что ссылка есть
        //// Сохраняем оригиналы при старте
        //originalColliderHeight = standCollider.height;
        //originalColliderCenter = standCollider.center;
        //if (slideCollider != null) slideCollider.enabled = false;
    }

    private void Start()
    {
        villagePos = transform.position;
    }

    private void Update()
    {
        HandleInput();
        HandleAnimation();

        // Проверка на землю (лучше делать через Raycast, а не Collision, для отзывчивости)
        CheckGround();
        //CheckForEdge();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    public void ResetVillagePos()
    {
        transform.position = villagePos;
    }

    public void MoveToPostRoom()
    {
        transform.position = postRoom.position;
    }

    public void SetMultSpeed(float mult)
    {
        multSpeed = mult;
    }

    public void SetPostBox(bool isBox)
    {
        isPostBox = isBox;
        postBox.SetActive(isBox);
        animator.SetBool("IsBox", isPostBox);

    }
    private void HandleInput()
    {
        if (moveAction != null) inputVector = moveAction.action.ReadValue<Vector2>();
        // Прыжок
        if (jumpAction != null && jumpAction.action.triggered && isGrounded)
        {
            //print("jumpAction");
            rb.AddForce(Vector3.up * jumpForce * multSpeed, ForceMode.VelocityChange);
            animator.SetTrigger("Jump");
        }

        if (pullAction != null && pullAction.action.triggered && isGrounded)
        {
            print("pullAction");
            animator.SetTrigger("Pull");
        }

        //// Скольжение (переключение состояния)
        //if (slideAction != null && slideAction.action.triggered)
        //{
        //    //print("slideAction");
        //    isSliding = !isSliding;
        //    // Переключение коллайдеров
        //    //standCollider.enabled = !isSliding;
        //    slideCollider.enabled = isSliding;
        //    // Мгновенная смена высоты центра масс для физики
        //    if (isSliding)
        //    {
        //        standCollider.height = standCollider.height * 0.6f;
        //        standCollider.center = new Vector3(standCollider.center.x, standCollider.height / 2f, standCollider.center.z);
        //        rb.centerOfMass = new Vector3(0, 0.1f, 0); // Падаем брюхом на землю
        //    }
        //    else
        //    {
        //        standCollider.height = originalColliderHeight;
        //        standCollider.center = originalColliderCenter;
        //        rb.centerOfMass = new Vector3(0, 0.5f, 0);  // Обычный центр
        //    }
        //}
    }

    private void HandleMovement()
    {
        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;
        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();

        // Создаем вектор движения относительно камеры (если нужно) или мира
        Vector3 dir = new Vector3(inputVector.x, 0, inputVector.y);
        //Vector3 moveDir = (cameraRight * inputVector.x) + (cameraForward * inputVector.y);
        Vector3 moveDir = modelTransform.TransformDirection(new Vector3(inputVector.x, 0, inputVector.y));
        if (moveDir.magnitude > 1f)
        {
            moveDir.Normalize();
        }

        // Если пингвин скользит, он не может резко повернуть — инерция
        float currentSpeed = /*isSliding ? slideSpeed :*/ walkSpeed * multSpeed;

        //if (isSliding)
        //{
        //    // Получаем текущую скорость пингвина по направлению его "носа"
        //    //float currentForwardSpeed = Vector3.Dot(rb.linearVelocity, modelTransform.forward);
        //    // Если игрок жмет "назад" (S), а пингвин все еще едет вперед
        //    if (dir.z < 0/* && currentForwardSpeed > 0.1f*/)
        //    {
        //        // Мы не меняем moveDir, мы просто сильно снижаем целевую скорость
        //        // Это создаст сильный противовес (торможение)
        //        currentSpeed = slideSpeed * 0.05f; // Или даже 0, чтобы быстрее встать
        //    }
        //}

        // Применяем силу, чтобы Rigidbody плавно разгонялся
        Vector3 targetVelocity = moveDir * currentSpeed;
        // Разница между тем, куда мы хотим, и тем, куда мы летим сейчас
        Vector3 velocityChange = targetVelocity - new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        // Ограничиваем силу, чтобы не было "прилипания" при резком развороте
        rb.AddForce(velocityChange, ForceMode.VelocityChange);
        // Поворот модели в сторону движения
        //if (moveDir != Vector3.zero && !isSliding)
        if (dir.x != 0/*dir != Vector3.zero*/)
        {
            float speedRotation = /*isSliding ? 90f :*/ 180f;
            if (dir.z < 0) moveDir = Vector3.zero - moveDir;
            Quaternion toRotation = Quaternion.LookRotation(moveDir, Vector3.up);
            modelTransform.rotation = Quaternion.RotateTowards(modelTransform.rotation, toRotation, speedRotation * Time.fixedDeltaTime);
        }
    }

    private void HandleAnimation()
    {
        // Скорость для Blend Tree (берем модуль скорости по горизонтали)
        float speed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;
        animator.SetFloat("Speed", speed);
        //if (isNearEdge && !isSliding && speed > 0)
        //{
        //    //rb.AddForce(transform.forward * 0.2f + Vector3.up * 0.2f, ForceMode.VelocityChange);
        //    //animator.SetTrigger("JumpDown");
        //    isNearEdge = false;
        //    //return;
        //}
        //animator.SetBool("IsSliding", isSliding);
        //animator.SetFloat("SlidingRotation", inputVector.x);
    }

    private void CheckGround()
    {
        // Raycast вниз от центра коллайдера
        float extraHeight = 0.1f;
        RaycastHit hit;
        bool wasGrounded = isGrounded;
        isGrounded = Physics.Raycast(standCollider.bounds.center, Vector3.down, out hit, standCollider.bounds.extents.y + extraHeight, groundLayer);
        // Если только что приземлились, можно добавить "шлепок" или пыль
        if (!wasGrounded && isGrounded)
        {
            // AudioManager.Play("PenguinLand");
        }
    }
}
