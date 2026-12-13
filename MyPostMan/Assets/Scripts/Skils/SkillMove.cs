using UnityEngine;
using UnityEngine.UI;
public class SkillMove : MonoBehaviour
{
    [SerializeField] public float speed = 100f;
    [SerializeField] public float moveTime = 2f;
    [SerializeField] public Vector2 direction = Vector2.right;
    RectTransform rt;
    RectTransform fieldRt;
    Vector2 start;
    float timer;
    public void StartAtField(RectTransform field) // вызывает спавнер (не Ђвручнуюї)
    {
        fieldRt = field;
        rt = GetComponent<RectTransform>();
        Rect r = field.rect; // размер ѕќЋя Ч не ЂScreenї
        start = new Vector2( Random.Range(r.min.x, r.max.x), // внутри пол€ Ч не Ђ0..Screenї
                             Random.Range(r.min.y, r.max.y)); // 1 строка Ч не Ђ2ї
        rt.anchoredPosition = start; // anchoredPosition Ч не Ђpositionї
        timer = moveTime;
    }
    
    void Update()
    {
        if (!gameObject.activeInHierarchy) return; // выключен Ч не двигаем (урок: SetActive(false) Ч не Ђслушаетї)
        timer -= Time.deltaTime;
        if (timer <= 0f) return; // moveTime вышел Ч стоим
        rt.anchoredPosition = start + direction.normalized * speed * (moveTime - timer);
    }
    public void ResetMove() // кнопка Ђзанової
    {
        if (fieldRt == null) return;
        Rect r = fieldRt.rect;
        start = new Vector2(Random.Range(r.min.x, r.max.x), Random.Range(r.min.y, r.max.y));
        timer = moveTime;
    }
}
