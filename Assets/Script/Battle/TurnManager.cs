using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ConstList;

public class TurnManager : MonoBehaviour
{
    public TurnState CurrentState;

    /// <summary>
    /// ƒ^[ƒ“Ø‚è‘Ö‚¦
    /// </summary>
    /// <param name="turnState"></param>
    public void ChangeState(TurnState turnState)
    {
        CurrentState = turnState;
        switch (turnState)
        {
            case TurnState.Init:
                Debug.Log("\’z’†");
                break;
            case TurnState.PlayerTurn:
                Debug.Log("PlayerTurn");
                break;
            case TurnState.EnemyTurn:
                Debug.Log("EnemyTurn");
                break;
            case TurnState.Win:
                Debug.Log("Ÿ‚Á‚½");
                break;
            case TurnState.Lose:
                Debug.Log("•‰‚¯‚½");
                break;
        }

    }
}
