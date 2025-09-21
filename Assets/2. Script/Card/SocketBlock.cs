using UnityEngine;

public class SocketBlock : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("충돌 중!!");
        if (other.tag == "Card")
        {
            var target = other.gameObject;
            Debug.Log(target);
            target.transform.position = new Vector3(gameObject.transform.position.x, target.transform.position.y, gameObject.transform.position.z);
        }
    }
}