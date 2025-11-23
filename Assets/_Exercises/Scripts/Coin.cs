using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private int _coins;

    public int Coins
    {
        get => _coins;
        set => _coins = value;
    }

    //Cosa accade quando entro?
    private void OnTriggerEnter2D(Collider2D other)
    {
        Coins++; //Incremento di 1 i miei coins una volta "raccolto"
        var coinsHandler = other.GetComponent<CoinsHandler>(); //Cerco tra le componenti di CoinsHandler

        if (coinsHandler) //In modo implicito equivale a != null
        {
            coinsHandler.AddCoins(Coins); //Utilizzo il metodo AddCoins nella mia variabile coinsHandler
        }

        Destroy(gameObject);
    }
}
