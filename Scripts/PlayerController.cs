using UnityEngine;

/// <summary>
/// PlayerController - 第三人称玩家控制器
/// 支持WASD移动、鼠标视角控制和可见的玩家模型
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("移动设置")]
    [Tooltip("移动速度")]
    public float moveSpeed = 5f;
    
    [Tooltip("重力")]
    public float gravity = -9.81f;
    
    [Tooltip("跳跃高度")]
    public float jumpHeight = 1.5f;
    
    [Tooltip("旋转速度")]
    public float rotationSpeed = 10f;

    [Header("视角设置 - 第三人称")]
    [Tooltip("鼠标灵敏度")]
    public float mouseSensitivity = 100f;
    
    [Tooltip("最大垂直视角角度")]
    public float maxLookAngle = 80f;
    
    [Tooltip("相机距离玩家的距离")]
    public float cameraDistance = 4f;
    
    [Tooltip("相机高度偏移")]
    public float cameraHeight = 2f;
    
    [Tooltip("相机最小距离（防止穿墙）")]
    public float minCameraDistance = 1f;

    [Header("地面检测")]
    [Tooltip("地面检测层")]
    public LayerMask groundMask;
    
    [Tooltip("地面检测半径")]
    public float groundDistance = 0.4f;

    [Header("玩家模型")]
    [Tooltip("玩家模型（从Sketchfab下载的人物）")]
    public Transform playerModel;
    
    [Tooltip("模型旋转时的平滑度")]
    public float modelRotationSmoothness = 10f;

    [Header("角色自定义")]
    [Tooltip("最小缩放值")]
    public float minScale = 0.5f;
    
    [Tooltip("最大缩放值")]
    public float maxScale = 2.0f;
    
    [Tooltip("缩放调整速度")]
    public float scaleSpeed = 0.5f;
    
    [Tooltip("自动旋转速度")]
    public float autoRotateSpeed = 30f;

    private CharacterController controller;
    private Vector3 originalScale;
    private bool isAutoRotating = false;
    private float currentRotationY = 0f;
    private Transform cameraTransform;
    private Vector3 velocity;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private bool isGrounded;
    private Vector3 currentMoveDirection;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        
        // 获取主相机
        Camera cam = Camera.main;
        if (cam != null)
        {
            cameraTransform = cam.transform;
            // 第三人称：相机不作为子对象，而是独立跟随
            cameraTransform.SetParent(null);
            Debug.Log("[PlayerController] 相机已找到并设置为独立跟随");
        }
        else
        {
            Debug.LogError("[PlayerController] 错误：找不到主相机！请确保场景中有Camera并设置了MainCamera标签");
        }
        
        // 锁定并隐藏光标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // 初始化旋转
        yRotation = transform.eulerAngles.y;
        
        // 检查Player Model并自动对齐
        if (playerModel != null)
        {
            Debug.Log($"[PlayerController] Player Model已设置: {playerModel.name}");
            // 保存原始缩放
            originalScale = playerModel.localScale;
            // 自动对齐模型到Player中心
            AlignPlayerModel();
            // 应用角色选择时保存的设置
            ApplySelectedSettings();
        }
        else
        {
            Debug.LogWarning("[PlayerController] Player Model未设置，将旋转整个Player物体");
        }
    }

    /// <summary>
    /// 应用角色选择界面保存的设置
    /// </summary>
    void ApplySelectedSettings()
    {
        // 读取保存的缩放和旋转
        float savedScale = PlayerPrefs.GetFloat("SelectedScale", 1f);
        float savedRotationY = PlayerPrefs.GetFloat("SelectedRotation", 0f);
        
        if (playerModel != null)
        {
            // 应用缩放
            playerModel.localScale = originalScale * savedScale;
            Debug.Log($"[PlayerController] 应用角色设置 - 缩放: {savedScale}, 旋转Y: {savedRotationY}");
        }
        
        // 应用旋转（可选：如果需要保持角色选择时的朝向）
        // transform.rotation = Quaternion.Euler(0, savedRotationY, 0);
    }

    /// <summary>
    /// 增大角色大小
    /// </summary>
    public void IncreaseSize()
    {
        if (playerModel == null) return;
        
        Vector3 newScale = playerModel.localScale + Vector3.one * scaleSpeed;
        newScale = Vector3.Min(newScale, Vector3.one * maxScale);
        playerModel.localScale = newScale;
        
        Debug.Log($"[PlayerController] 角色增大: {newScale}");
    }

    /// <summary>
    /// 减小角色大小
    /// </summary>
    public void DecreaseSize()
    {
        if (playerModel == null) return;
        
        Vector3 newScale = playerModel.localScale - Vector3.one * scaleSpeed;
        newScale = Vector3.Max(newScale, Vector3.one * minScale);
        playerModel.localScale = newScale;
        
        Debug.Log($"[PlayerController] 角色减小: {newScale}");
    }

    /// <summary>
    /// 重置角色大小
    /// </summary>
    public void ResetSize()
    {
        if (playerModel == null) return;
        
        playerModel.localScale = originalScale;
        Debug.Log($"[PlayerController] 角色大小重置: {originalScale}");
    }

    /// <summary>
    /// 切换自动旋转状态
    /// </summary>
    public void ToggleAutoRotate()
    {
        isAutoRotating = !isAutoRotating;
        Debug.Log($"[PlayerController] 自动旋转: {(isAutoRotating ? "开启" : "关闭")}");
    }

    /// <summary>
    /// 设置自动旋转状态
    /// </summary>
    public void SetAutoRotate(bool rotate)
    {
        isAutoRotating = rotate;
    }

    /// <summary>
    /// 自动对齐玩家模型到Player中心位置
    /// </summary>
    void AlignPlayerModel()
    {
        if (playerModel == null) return;

        // 检查模型是否是Player的子物体
        if (playerModel.parent != transform)
        {
            Debug.LogWarning("[PlayerController] Player Model不是Player的子物体，无法自动对齐");
            return;
        }

        // 将模型的本地坐标归零，使其与Player重合
        playerModel.localPosition = Vector3.zero;
        
        // 保持模型的Y轴旋转为0（让模型朝向Player的正前方）
        Vector3 currentRotation = playerModel.localEulerAngles;
        playerModel.localRotation = Quaternion.identity;
        
        Debug.Log("[PlayerController] 玩家模型已自动对齐到Player中心");
    }

    void Update()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleMouseLook();
        HandleJump();
        ApplyGravity();
        UpdateCameraPosition();
        HandleAutoRotate();
    }

    /// <summary>
    /// 处理自动旋转
    /// </summary>
    void HandleAutoRotate()
    {
        if (isAutoRotating && playerModel != null)
        {
            currentRotationY += autoRotateSpeed * Time.deltaTime;
            playerModel.localRotation = Quaternion.Euler(0, currentRotationY, 0);
        }
    }

    /// <summary>
    /// 地面检测
    /// </summary>
    void HandleGroundCheck()
    {
        isGrounded = Physics.CheckSphere(transform.position, groundDistance, groundMask);
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    /// <summary>
    /// 处理WASD移动 - 第三人称（平滑转向）
    /// </summary>
    void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // 根据相机方向计算移动方向
        Vector3 cameraForward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 cameraRight = cameraTransform != null ? cameraTransform.right : Vector3.right;
        
        // 保持水平，忽略相机的上下倾斜
        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();

        // 计算相对于相机的移动方向
        Vector3 moveDirection = (cameraForward * vertical + cameraRight * horizontal);
        
        // 如果有输入，移动并平滑旋转模型
        if (moveDirection.magnitude > 0.1f)
        {
            // 归一化移动方向
            moveDirection.Normalize();
            
            // 移动
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);
            
            // 平滑旋转玩家模型朝向移动方向
            if (playerModel != null)
            {
                // 创建目标旋转（只看水平方向的Y轴旋转）
                float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
                Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);
                
                // 平滑旋转（使用Slerp）
                playerModel.localRotation = Quaternion.Slerp(playerModel.localRotation, targetRotation, modelRotationSmoothness * Time.deltaTime);
            }
            else
            {
                // 如果没有指定模型，旋转整个玩家
                float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
                Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, modelRotationSmoothness * Time.deltaTime);
            }
        }
    }

    /// <summary>
    /// 处理鼠标视角 - 第三人称
    /// </summary>
    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 水平旋转（绕Y轴）
        yRotation += mouseX;
        
        // 垂直旋转（绕X轴），限制角度
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
    }

    /// <summary>
    /// 更新相机位置 - 第三人称跟随
    /// </summary>
    void UpdateCameraPosition()
    {
        if (cameraTransform == null) return;

        // 计算理想的相机位置（在玩家后方和上方）
        Quaternion rotation = Quaternion.Euler(xRotation, yRotation, 0);
        Vector3 desiredPosition = transform.position + Vector3.up * cameraHeight;
        desiredPosition -= rotation * Vector3.forward * cameraDistance;

        // 检测相机是否会穿墙
        RaycastHit hit;
        Vector3 directionToCamera = desiredPosition - (transform.position + Vector3.up * cameraHeight);
        float targetDistance = cameraDistance;
        
        if (Physics.Raycast(transform.position + Vector3.up * cameraHeight, directionToCamera.normalized, out hit, cameraDistance))
        {
            targetDistance = Mathf.Clamp(hit.distance - 0.2f, minCameraDistance, cameraDistance);
            desiredPosition = transform.position + Vector3.up * cameraHeight - rotation * Vector3.forward * targetDistance;
        }

        // 平滑移动相机到目标位置
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, desiredPosition, 10f * Time.deltaTime);
        
        // 让相机看向玩家
        cameraTransform.LookAt(transform.position + Vector3.up * cameraHeight * 0.5f);
    }

    /// <summary>
    /// 处理跳跃
    /// </summary>
    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    /// <summary>
    /// 应用重力
    /// </summary>
    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    /// <summary>
    /// 解锁光标（用于菜单等）
    /// </summary>
    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// 锁定光标
    /// </summary>
    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDrawGizmosSelected()
    {
        // 绘制地面检测范围
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, groundDistance);
        
        // 绘制相机位置示意
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * cameraHeight, 0.5f);
    }
}
