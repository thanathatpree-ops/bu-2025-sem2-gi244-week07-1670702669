using UnityEngine;

public class RepeatBackground : MonoBehaviour
{

    private float bgWidth = 0f;
    private Vector3 startPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        BoxCollider b = GetComponent<BoxCollider>();
        bgWidth = b.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        float d = startPos.x - transform.position.x;
        if (d > bgWidth * 0.5)
        { 
            transform.position = startPos;  

        }
    }
}
