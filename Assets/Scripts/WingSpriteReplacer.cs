using UnityEngine;

public class WingSpriteReplacer : MonoBehaviour
{
    public RedFlyKoopa redKoopa;
    public GreenFlyKoopa greenKoopa;

    public Sprite[] normalSprites;
    public Sprite[] wingSprites;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        bool hasWings = false;

        if (redKoopa != null)
            hasWings = redKoopa.hasWings;

        if (greenKoopa != null)
           hasWings = greenKoopa.hasWings;

        if (!hasWings) return;

        Sprite current = sr.sprite;

        for (int i = 0; i < normalSprites.Length; i++)
        {
            if (current == normalSprites[i])
            {
                sr.sprite = wingSprites[i];
                break;
            }
        }
    }
}