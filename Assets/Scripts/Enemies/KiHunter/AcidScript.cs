using UnityEngine;

public class AcidScript : MonoBehaviour
{
    float lifespan = 3;
    float damage = 10;
    PlayerScript player;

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
        if (collision.gameObject.tag == "Ground" || collision.gameObject.tag == "Player")
        {
            if(collision.gameObject.tag == "Player")
            {
                player = collision.gameObject.GetComponent<PlayerScript>();
                player.health -= damage;
            }

            Destroy(gameObject);
        }
    }
}
