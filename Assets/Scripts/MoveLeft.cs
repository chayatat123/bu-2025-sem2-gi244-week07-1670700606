using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;
    public PlayerController player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         //เปลี่ยนจากไว้ตรงupdate ไปไว้ในstartแทนเพื่อให้เกมไม่ต้องอ่านค่าตลอดเวลาให้เป็นอ่านแค่ตอนเริ่มแทน
        GameObject go = GameObject.Find("Player");
        PlayerController player = go.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
       
        if (player.isGameOver == false)
        {
            transform.Translate(speed * Vector3.left * Time.deltaTime);
        }   
        
    }
}
