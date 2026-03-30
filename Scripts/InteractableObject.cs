using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// InteractableObject - 可交互对象基类
/// 支持鼠标点击和触发器交互方式
/// </summary>
public class InteractableObject : MonoBehaviour
{
    [Header("交互设置")]
    [Tooltip("是否可以被交互")]
    public bool isInteractable = true;
    
    [Tooltip("交互提示文本")]
    public string interactionPrompt = "点击交互";
    
    [Tooltip("交互类型")]
    public InteractionType interactionType = InteractionType.OnClick;

    [Header("视觉效果")]
    [Tooltip("高亮材质")]
    public Material highlightMaterial;
    
    [Tooltip("是否显示高亮效果")]
    public bool useHighlight = true;

    [Header("事件")]
    [Tooltip("交互时触发的事件")]
    public UnityEvent onInteract;
    
    [Tooltip("鼠标进入时触发")]
    public UnityEvent onHoverEnter;
    
    [Tooltip("鼠标离开时触发")]
    public UnityEvent onHoverExit;

    private Material originalMaterial;
    private Renderer objectRenderer;

    public enum InteractionType
    {
        OnClick,        // 鼠标点击
        OnTrigger,      // 触发器碰撞
        OnProximity     // 接近交互
    }

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            originalMaterial = objectRenderer.material;
        }
    }

    void OnMouseDown()
    {
        if (interactionType == InteractionType.OnClick && isInteractable)
        {
            Interact();
        }
    }

    void OnMouseEnter()
    {
        if (!isInteractable) return;
        
        onHoverEnter?.Invoke();
        
        if (useHighlight && objectRenderer != null && highlightMaterial != null)
        {
            objectRenderer.material = highlightMaterial;
        }
    }

    void OnMouseExit()
    {
        onHoverExit?.Invoke();
        
        if (useHighlight && objectRenderer != null && originalMaterial != null)
        {
            objectRenderer.material = originalMaterial;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (interactionType == InteractionType.OnTrigger && isInteractable)
        {
            if (other.CompareTag("Player"))
            {
                Interact();
            }
        }
    }

    /// <summary>
    /// 执行交互
    /// </summary>
    public virtual void Interact()
    {
        if (!isInteractable) return;
        
        Debug.Log("交互对象: " + gameObject.name);
        onInteract?.Invoke();
        
        // 基础交互效果 - 可以被子类重写
        PlayInteractionEffect();
    }

    /// <summary>
    /// 播放交互效果
    /// </summary>
    protected virtual void PlayInteractionEffect()
    {
        // 简单的缩放动画效果 - 使用协程
        StartCoroutine(ScaleAnimation());
    }

    private System.Collections.IEnumerator ScaleAnimation()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * 1.2f;
        float duration = 0.2f;
        float elapsed = 0f;

        // 放大
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t * (2 - t); // easeOutQuad
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }
        transform.localScale = targetScale;

        // 缩小回原样
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t * (2 - t); // easeOutQuad
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }
        transform.localScale = originalScale;
    }

    /// <summary>
    /// 设置交互状态
    /// </summary>
    public void SetInteractable(bool state)
    {
        isInteractable = state;
    }

    /// <summary>
    /// 切换激活状态
    /// </summary>
    public void ToggleActive()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }

    /// <summary>
    /// 移动对象到新位置（使用协程动画）
    /// </summary>
    public void MoveTo(Vector3 newPosition, float duration = 1f)
    {
        StartCoroutine(MoveAnimation(newPosition, duration));
    }

    private System.Collections.IEnumerator MoveAnimation(Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t < 0.5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2; // easeInOutQuad
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }
        transform.position = targetPosition;
    }

    /// <summary>
    /// 旋转对象（使用协程动画）
    /// </summary>
    public void RotateBy(Vector3 rotation, float duration = 1f)
    {
        StartCoroutine(RotateAnimation(rotation, duration));
    }

    private System.Collections.IEnumerator RotateAnimation(Vector3 rotation, float duration)
    {
        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation = transform.rotation * Quaternion.Euler(rotation);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t < 0.5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2; // easeInOutQuad
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }
        transform.rotation = targetRotation;
    }
}
