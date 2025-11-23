using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heal : MonoBehaviour
{
    [SerializeField] private int _healAmount;

    public int HealAmount
    {
        get => _healAmount;
        set => _healAmount = value;
    }

    //Cosa accade se entro?
    private void OnTriggerEnter2D(Collider2D other)
    {
        //var e' una variabile che automaticamente si "adatta" capendo cosa serve sintetizzando il codice
        var lifeController = other.GetComponent<LifeController>();

        if (lifeController != null)
        {
            lifeController.TakeHeal(HealAmount);
        }

        Destroy(gameObject);
    }
}
