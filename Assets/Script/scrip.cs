using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

public class scrip : MonoBehaviour
{
    [SerializeField] private float Move;
    [SerializeField] private float Speed;
    [SerializeField] private float Tele;
    [SerializeField] private GameObject HitBox;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HitBox.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        MovingHandle();
        TeleportHandle();
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
           StartCoroutine(clickAttack());
        }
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
    private void TeleportHandle()
    {
        if (Input.GetKeyDown(KeyCode.C) && Input.GetKey(KeyCode.D))
        {
            Tele = 2;
        }
        else if(Input.GetKeyDown(KeyCode.C) && Input.GetKey(KeyCode.A))
        {
             Tele = -2;
        }
        transform.Translate(Vector3.right*Tele);
                Tele = 0;
    }
    private IEnumerator clickAttack()
    {
        HitBox.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        HitBox.SetActive(false);
    }
}
