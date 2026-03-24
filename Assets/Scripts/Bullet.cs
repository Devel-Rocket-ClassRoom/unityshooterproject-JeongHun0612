using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("플레이어 명중! ");
        }
    }
}
