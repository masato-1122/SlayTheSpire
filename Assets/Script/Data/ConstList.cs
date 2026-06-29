using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ConstList
{
    public enum GameScene
    {
    }

    public enum TurnState
    { 
        Init,
        PlayerTurn,
        EnemyTurn,
        Win,
        Lose,
    }


    /// <summary>
    /// 効果対象
    /// </summary>
    public enum TargetType
    { 
        Self = 0,
        Enemy = 1,
        AllEnemies = 2,
    }

    /// <summary>
    /// カード効果種別
    /// </summary>
    public enum EffectType
    {
        /// <summary>
        /// ダメージを与える
        /// </summary>
        Damage = 1,
        /// <summary>
        /// ダメージをカット
        /// </summary>
        Block = 2,
        /// <summary>
        /// バフを付与する
        /// </summary>
        Buff = 3,
        /// <summary>
        /// デバフを付与する
        /// </summary>
        Debuff = 4,
    }
}
