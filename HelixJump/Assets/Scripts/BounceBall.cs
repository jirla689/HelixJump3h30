using System;
using UnityEngine;

public class BounceBall : MonoBehaviour
{
    [SerializeField] float _fallSpeed;
    [SerializeField] float _maxFallSpeed = 5f;
    [SerializeField] float _speedFactor = 5f;
    [SerializeField] float _bounceForce = 15f;
    [SerializeField] int comboLevel = 0;
    Rigidbody rb;
    public bool pause = true;
    bool _hasCollision = false;

    public Action EndLevel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        _fallSpeed=0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!pause)
        {
            rb.isKinematic = false;
            _fallSpeed += Time.deltaTime * _speedFactor;
            if (_fallSpeed > _maxFallSpeed)
            {
                _fallSpeed = _maxFallSpeed;
            }
            rb.linearVelocity = new Vector3(0, -_fallSpeed, 0);
        }
        else
        {
            _hasCollision = false;
            _fallSpeed =0;
            rb.isKinematic=true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        _fallSpeed = -_bounceForce;
        if(comboLevel>=2 && !collision.transform.parent.CompareTag("Finish"))
        {
            Destroy(collision.transform.parent.gameObject);
        }
        comboLevel = 0;
        if(collision.transform.parent.CompareTag("Finish")&&!_hasCollision)
        {
            EndLevel?.Invoke(); 
            _hasCollision = true;
        }
    }

    public void ReachLevel()
    {
        comboLevel++;
    }

    public int GetCombo()
    {
        return comboLevel;
    }
}
