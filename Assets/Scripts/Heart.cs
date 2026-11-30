using UnityEngine;
using UnityEngine.UI;
public class Heart : MonoBehaviour
{
    public Image heart10;
    public Image heart9;
    public Image heart8;
    public Image heart7;
    public Image heart6;
    public Image heart5;
    public Image heart4;
    public Image heart3;
    public Image heart2;
    public Image heart1;
    public Sprite full;
    public Sprite half;
    public Sprite empty;
    public static int heartCount = 20;

    public int timer = 0;
    public int goodTimer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (heartCount == 20)
        {
            heart10.sprite = full;
            heart10.rectTransform.sizeDelta = new Vector2(20, 20);
            heart10.rectTransform.anchoredPosition = new Vector2(-20, -100);
            heart9.sprite = full;
            heart8.sprite = full;
            heart7.sprite = full;
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;
        }
        else if (heartCount == 19)
        {
            heart10.sprite = half;
            heart10.rectTransform.sizeDelta = new Vector2(10, 20);
            heart10.rectTransform.anchoredPosition = new Vector2(-25, -100);
            heart9.sprite = full;
            heart8.sprite = full;
            heart7.sprite = full;
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;
        }
        else if (heartCount == 18)
        {
            heart10.sprite = empty;
            heart9.sprite = full;
            heart9.rectTransform.sizeDelta = new Vector2(20, 20);
            heart9.rectTransform.anchoredPosition = new Vector2(-40, -100);
            heart8.sprite = full;
            heart7.sprite = full;
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;
        }
        else if (heartCount == 17)
        {
            heart10.sprite = empty;
            heart9.sprite = half;
            heart9.rectTransform.sizeDelta = new Vector2(10, 20);
            heart9.rectTransform.anchoredPosition = new Vector2(-45, -100);
            heart8.sprite = full;
            heart7.sprite = full;
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;
        }
        else if (heartCount == 16)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = full;
            heart8.rectTransform.sizeDelta = new Vector2(20, 20);
            heart8.rectTransform.anchoredPosition = new Vector2(-60, -100);
            heart7.sprite = full;
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;
        }
        else if (heartCount == 15)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = half;
            heart8.rectTransform.sizeDelta = new Vector2(10, 20);
            heart8.rectTransform.anchoredPosition = new Vector2(-65, -100);
            heart7.sprite = full;
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;
        }
        else if (heartCount == 14)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = full;
            heart7.rectTransform.sizeDelta = new Vector2(20, 20);
            heart7.rectTransform.anchoredPosition = new Vector2(-80, -100);
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 13)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = half;
            heart7.rectTransform.sizeDelta = new Vector2(10, 20);
            heart7.rectTransform.anchoredPosition = new Vector2(-85, -100);
            heart6.sprite = full;
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 12)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = full;
            heart6.rectTransform.sizeDelta = new Vector2(20, 20);
            heart6.rectTransform.anchoredPosition = new Vector2(-100, -100);
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 11)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = half;
            heart6.rectTransform.sizeDelta = new Vector2(10, 20);
            heart6.rectTransform.anchoredPosition = new Vector2(-105, -100);
            heart5.sprite = full;
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 10)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = full;
            heart5.rectTransform.sizeDelta = new Vector2(20, 20);
            heart5.rectTransform.anchoredPosition = new Vector2(-120, -100);
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 9)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = half;
            heart5.rectTransform.sizeDelta = new Vector2(10, 20);
            heart5.rectTransform.anchoredPosition = new Vector2(-125, -100);
            heart4.sprite = full;
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 8)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = full;
            heart4.rectTransform.sizeDelta = new Vector2(20, 20);
            heart4.rectTransform.anchoredPosition = new Vector2(-140, -100);
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 7)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = half;
            heart4.rectTransform.sizeDelta = new Vector2(10, 20);
            heart4.rectTransform.anchoredPosition = new Vector2(-145, -100);
            heart3.sprite = full;
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 6)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = empty;
            heart3.sprite = full;
            heart3.rectTransform.sizeDelta = new Vector2(20, 20);
            heart3.rectTransform.anchoredPosition = new Vector2(-160, -100);
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 5)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = empty;
            heart3.sprite = half;
            heart3.rectTransform.sizeDelta = new Vector2(10, 20);
            heart3.rectTransform.anchoredPosition = new Vector2(-165, -100);
            heart2.sprite = full;
            heart1.sprite = full;    
        }
        else if (heartCount == 4)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = empty;
            heart3.sprite = empty;
            heart2.sprite = full;
            heart2.rectTransform.sizeDelta = new Vector2(20, 20);
            heart2.rectTransform.anchoredPosition = new Vector2(-180, -100);
            heart1.sprite = full;    
        }
        else if (heartCount == 3)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = empty;
            heart3.sprite = empty;
            heart2.sprite = half;
            heart2.rectTransform.sizeDelta = new Vector2(10, 20);
            heart2.rectTransform.anchoredPosition = new Vector2(-185, -100);
            heart1.sprite = full;    
        }
        else if (heartCount == 2)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = empty;
            heart3.sprite = empty;
            heart2.sprite = empty;
            heart1.sprite = full;
            heart1.rectTransform.sizeDelta = new Vector2(20, 20);
            heart1.rectTransform.anchoredPosition = new Vector2(-200, -100);
        }
        else if (heartCount == 1)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = empty;
            heart3.sprite = empty;
            heart2.sprite = empty;
            heart1.sprite = half;
            heart1.rectTransform.sizeDelta = new Vector2(10, 20);
            heart1.rectTransform.anchoredPosition = new Vector2(-205, -100);
        }
        else if (heartCount == 0)
        {
            heart10.sprite = empty;
            heart9.sprite = empty;
            heart8.sprite = empty;
            heart7.sprite = empty;
            heart6.sprite = empty;
            heart5.sprite = empty;
            heart4.sprite = empty;
            heart3.sprite = empty;
            heart2.sprite = empty;
            heart1.sprite = empty;    
        }
    }

    void FixedUpdate()
    {
        if (Hunger.hunger < 1)
        {
            timer += 1;
        }
        else
        {
            timer = 0;
        }
        
        if (timer >= 500)
        {
            heartCount -= 1;
            timer = 0;
        }

        if (Hunger.hunger > 90000)
        {
            goodTimer += 1;
        }

        if (goodTimer >= 150)
        {
            heartCount += 1;
            goodTimer = 0;
        }
    }
}
