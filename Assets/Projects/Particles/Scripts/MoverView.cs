using UnityEngine;

public class MoverView : MonoBehaviour
{
    private SpriteRenderer sr;

    [SerializeField] private Color secondaryColor;
    private Color defaultColor;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        defaultColor = sr.color;
    }

    public void ChangeColor(bool onThePath)
    {
        sr.color = onThePath ? secondaryColor : defaultColor;
    }
}