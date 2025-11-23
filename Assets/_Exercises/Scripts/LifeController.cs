using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeController : MonoBehaviour
{
    [SerializeField] private int HP;
    private int _maxHp;


    //Scelgo Awake per memorizzare SUBITO, e non al primo frame,
    //il valore di HP nella variabile privata avviando il gioco.
    private void Awake()
    {
        _maxHp = HP; // Per non superare il massimo impostato in Inspector
    }

    private void SetHp( int hp) 
    {
        HP = Mathf.Clamp(hp, 0, _maxHp); //Formula per evitare HP negativi e overflow di HP
        if (HP == 0)
        {
            Debug.Log("Player Defeated");
            Destroy(gameObject); //Distruggo il GameObject se gli HP finiscono
        }
        else
        {
            Debug.Log($"Il Player ha adesso {HP} HP !");
        }
    }

    //Metodo per calcolo danno 
    public void TakeDamage (int damage) // => SetHp(HP - damage);

    {
        int _hp = HP - damage;
        SetHp(_hp);
    }

    //Metodo per calcolo healing
    public void TakeHeal (int amount) // => SetHp(HP + amount)
    {
        int _hp = HP + amount;
        SetHp(_hp);
    }


    //--------------------------------------------------------------------------------
    //public void TakeDamage(int damage) //Funzione per calcolo HP meno il danno subito
    //{
    //    HP = HP - damage;
    //    Debug.Log($"HP = {HP}");
    //    if (HP <= 0)
    //    {
    //        Debug.Log("Player Defeated");
    //        Destroy(gameObject); //Distruggo il GameObject se gli HP finiscono
    //    }
    //    else
    //    {
    //        Debug.Log($"Il Player ha ancora {HP} HP !");
    //    }
    //}

    //public void TakeHeal(int amount) //Funzione per calcolo HP + Healing points
    //{
    //    HP = HP + amount;
    //    Debug.Log($"HP = {HP}");
    //}

}
