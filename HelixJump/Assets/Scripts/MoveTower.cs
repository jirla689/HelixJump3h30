using UnityEngine;
using UnityEngine.InputSystem;

public class MoveTower : MonoBehaviour
{
    InputAction m_moveAction;
    [SerializeField] float _rotationSpeed = 10f;
    public bool pause = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        if (!pause)
        {
            ////Use Strict key from the new input system
            //if (Keyboard.current.leftArrowKey.isPressed)
            //{
            //    transform.Rotate(0, _rotationSpeed * Time.deltaTime, 0);
            //}
            //if (Keyboard.current.rightArrowKey.isPressed)
            //{
            //    transform.Rotate(0, -_rotationSpeed * Time.deltaTime, 0);
            //}

            //Use the input mapping from the new input system
            transform.Rotate(0,_rotationSpeed * Time.deltaTime * m_moveAction.ReadValue<Vector2>().x, 0);
        }
    }
}
