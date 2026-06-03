
using UnityEngine;

public class scrip : MonoBehaviour
{
    [SerializeField] private float Move;
    [SerializeField] private float Speed;
    [SerializeField] private float Dash;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MovingHandle();
        DashHanle();
    }
    private void MovingHandle() //Di chuyen theo basic
    {
        if (Input.GetKey(KeyCode.A))
        {
            Move = -1;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            Move = 1;
        }
        else
        {
            Move = 0;
        }
        transform.Translate(Vector3.right*Move*Speed*Time.deltaTime);
    }
    private void DashHanle()
    {
        if (Input.GetKeyDown(KeyCode.C) && Input.GetKey(KeyCode.D))
        {
            Dash = 2;
        }
        else if(Input.GetKeyDown(KeyCode.C) && Input.GetKey(KeyCode.A))
        {
             Dash = -2;
        }
        transform.Translate(Vector3.right*Dash);
                Dash = 0;
    }
}
