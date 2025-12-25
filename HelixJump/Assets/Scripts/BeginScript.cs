using UnityEngine;

public class BeginScript : MonoBehaviour
{
    [SerializeField] Transform _mainCamera;
    [SerializeField] Transform _ball;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponentInChildren<BounceBall>().EndLevel += BNewGame;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void BNewGame()
    {
        _mainCamera.localPosition= Vector3.zero;
        _ball.localPosition= new Vector3(-7,-4,0);
    }
}
