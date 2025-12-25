using System;
using UnityEngine;

public class PlateformScript : MonoBehaviour
{
    public Transform _ballTransform;
    public Action LevelReach;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(_ballTransform.position.y<=transform.position.y)
        {
            LevelReach?.Invoke();
            Destroy(gameObject);
        }
    }
}
