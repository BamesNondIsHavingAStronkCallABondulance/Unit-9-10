using UnityEngine;
using System.Collections.Generic;

public class SuperMissileScript : MonoBehaviour
{
    float lifespan = 3;
    float damage = 10;
    KiHunterScript kiScript;

    //public List<KiHunterScript> kiHunterScripts = new();

    void Update()
    {
        lifespan -= Time.deltaTime;
        if (lifespan <= 0)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ground" || collision.gameObject.tag == "Enemy")
        {
            if (collision.gameObject.tag == "Enemy")
            {
                kiScript = collision.gameObject.GetComponent<KiHunterScript>();
                kiScript.health -= damage;
            }

            Destroy(gameObject);
        }
    }
}
