using UnityEditor.Connect;
using UnityEngine;

public class respawnScript : MonoBehaviour
{
    public GameObject bullet;
    public float time = 2.0f;
    public float curTime = 0.0f;
    public float speed = 0.01f;
    public float x;
    public float y;
    public bool direcao = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        x = transform.position.x;
        y = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {   

        //MOVIMENTAÇÃO EIXO X
        if(transform.position.x > x+10 && direcao)
        {
            direcao = false;
        }
        else if(transform.position.x < x-10 && !direcao)
        {
            direcao = true;
        }
        if (direcao)
            transform.position += new Vector3(speed, 0.0f, 0.0f);
        else
            transform.position -= new Vector3(speed, 0.0f, 0.0f);

        //MOVIMENTAÇÃO EIXO Y

        if (transform.position.y > y + 2 && direcao)
        {
            direcao = false;
        }
        else if (transform.position.y < y - 2 && !direcao)
        {
            direcao = true;
        }
        if (direcao)
            transform.position += new Vector3(0.0f, speed, 0.0f);
        else
            transform.position -= new Vector3(0.0f, speed, 0.0f);


        curTime += Time.deltaTime;
        if (curTime > time)
        {
            if(Random.Range(0,100)< 25)
            {
                Debug.Log("inimigo gerado");
                GameObject _bullet = Instantiate(bullet,transform.position,Quaternion.identity);
            }
           curTime = 0.0f;
        }
        
    }
}
