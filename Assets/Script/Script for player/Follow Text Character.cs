using UnityEngine;

public class FollowTextCharacter : MonoBehaviour
{
    public Transform character;
    public Vector3 offset = new Vector3(0f, 0f, 0f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = character.position + offset;
    }
}
