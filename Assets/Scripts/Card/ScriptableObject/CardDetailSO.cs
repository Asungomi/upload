using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardDetailSO", menuName = "Card/CardDetailSO")]
public class CardDetailSO : ScriptableObject
{
    public string cardName;
    public Sprite cardImage;
    public Sprite biologyImage;
    public string title;
    [TextArea]
    public string gameEffect;
    [TextArea]
    public string biologyKnowledge;
}