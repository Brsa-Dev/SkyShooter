using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthDisplay : MonoBehaviour
{
    [SerializeField] private Image heartPrefab;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    private List<Image> hearts = new List<Image>();

    public void UpdateHearts(int current, int max)
    {
        while (hearts.Count < max)
        {
            Image heart = Instantiate(heartPrefab, transform);
            hearts.Add(heart);
        }

        for (int i = 0; i < hearts.Count; i++)
        {
            if (i < current)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }
}