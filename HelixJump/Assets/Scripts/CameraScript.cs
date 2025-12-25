using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] Transform _BallTransform;
    [SerializeField] float _BallGap=1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(_BallTransform.position.y<=transform.position.y+ _BallGap)
        {
            transform.position = new Vector3(transform.position.x, _BallTransform.position.y-_BallGap,transform.position.z);
        }
    }
}
