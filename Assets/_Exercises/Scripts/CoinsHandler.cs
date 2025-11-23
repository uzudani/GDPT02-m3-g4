using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinsHandler : MonoBehaviour
{
    [SerializeField] private int _coins;

    public void SetCoins(int coins)
    {
        _coins = Mathf.Max( 0, coins );
        Debug.Log($"{gameObject.name} ha {coins} coins!");
    }

    public void AddCoins(int amount) => SetCoins(_coins + amount);
}