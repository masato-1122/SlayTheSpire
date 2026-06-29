using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ConstList;

public struct CardEffect
{
    public int value;
    public TargetType targetType;
    public EffectType effectType;
}

public class CardData : ScriptableObject
{
    /// <summary>
    /// カード名
    /// </summary>
    public string cardName;
    /// <summary>
    /// カードコスト
    /// </summary>
    public int cost;
    /// <summary>
    /// カード画像
    /// </summary>
    public Sprite cardImage;
    /// <summary>
    /// カード効果一覧
    /// </summary>
    public List<CardEffect> effects;
}
