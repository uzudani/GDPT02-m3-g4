using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] private int _damage;

    public int Damage //Property di _damage
    {
        get => _damage;
        set => _damage = value;
    }

    //Cosa accade quando entro?
    private void OnTriggerEnter2D(Collider2D other)
    {
        var lifeController = other.GetComponent<LifeController>(); //Prendi i componenti di LifeController

        if (lifeController != null) //Agisco solo su GameObjects diversi da null (esempio npc Skyrim)
        {
            lifeController.TakeDamage(Damage); //Dai alla mia variabile la componente TakeDamage
        }

        Destroy(gameObject); //Distruggi l'oggetto quando cio' avviene
    }
}
