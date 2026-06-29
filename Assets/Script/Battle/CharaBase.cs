using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaBase : MonoBehaviour
{
    public string name;
    public int maxHp;


    public int currentHp;
    public int currentBlock;

    protected virtual void Init()
    {
        currentHp = maxHp;

    }

    public void AddBlock(int blockNum)
    {
        currentBlock += blockNum;

    }

    /// <summary>
    /// ダメージ処理
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage)
    {
        currentBlock -= damage;
        if(currentBlock < 0)
        {
            currentHp = Mathf.Max(0, currentHp + currentBlock);
            currentBlock = 0;
        }
        Debug.Log($"{name}は{damage}ダメージを受けた(残りHP{currentHp}/{maxHp}、ブロック{currentBlock})");
    }
}
