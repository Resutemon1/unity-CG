using UnityEngine;

public class BulletScript : MonoBehaviour
{ 
    public float speed = 0.001f;
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Main Camera");
        transform.LookAt(player.transform.position);
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * speed;
        if (transform.position.z < player.transform.position.z)
        {
            Debug.Log("matou o jogador");
            Destroy(gameObject);
        }
    }
}
