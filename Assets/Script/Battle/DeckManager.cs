using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ConstList;
using System.Linq;
using System;

public class DeckManager : MonoBehaviour
{
    /// <summary>‘SŠƒJ[ƒh</summary>
    public List<CardData> masterDeck;

    /// <summary>RD</summary>
    public List<CardData> drawPile;
    /// <summary>èD</summary>
    public List<CardData> hand;
    /// <summary>Ì‚ÄD</summary>
    public List<CardData> discardDeck;

    /// <summary>
    /// ‰Šú‰»
    /// </summary>
    public void InitDeck()
    {
        // RD‚Ìİ’è
        drawPile.AddRange(masterDeck);
        Shuffle(drawPile);
    }

    /// <summary>
    /// èD’Ç‰Á
    /// </summary>
    /// <param name="num"></param>
    public void DrawCards(int num)
    {
        for(int i = 0; i < num; i++)
        {
            if(drawPile.Count == 0)
            {
                // Ì‚ÄD‚ğRD‚É–ß‚µ‚ÄƒVƒƒƒbƒtƒ‹
                ResetDrawePile();
            }

            if(drawPile.Count > 0)
            {
                // RD‚©‚çèD‚É’Ç‰Á
                var card = drawPile[0];
                drawPile.RemoveAt(0);
                hand.Add(card);
            }
        }
    }

    /// <summary>
    /// ƒVƒƒƒbƒtƒ‹ˆ—
    /// </summary>
    /// <param name="list"></param>
    private void Shuffle(List<CardData> list)
    {
        var shuffleList = list.OrderBy(x => Guid.NewGuid()).ToList();
        list.Clear();
        list.AddRange(shuffleList);
    }

    /// <summary>
    /// Ì‚ÄD‚ğRD‚ÖˆÚ‚·
    /// </summary>
    private void ResetDrawePile()
    {
        drawPile.AddRange(discardDeck);
    }
}
