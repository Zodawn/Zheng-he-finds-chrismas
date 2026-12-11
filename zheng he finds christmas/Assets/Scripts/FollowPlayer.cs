using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject Player;
    public Vector3 offset = new Vector3(0, 4, -10);

    void LateUpdate()
    {
        if (Player == null)
        {
            return;
        }

        transform.position = Player.transform.position + offset;
    }
}