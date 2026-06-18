using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _movespeed = 0f;
    [SerializeField] private GameObject _bullet;
    [SerializeField] private Transform _position;
    [SerializeField] LayerMask _goundlayer;
    private Rigidbody rg;

    float WS;
    float AD;
    
    private Vector3 MoveD;

    bool _isgrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Object is moving");
        rg = GetComponent<Rigidbody>();
        rg.freezeRotation = true;
    }

    void Update()
    {
        WS = Input.GetAxis("Vertical");
        AD = Input.GetAxis("Horizontal");

        MoveD = new Vector3(AD, 0, WS).normalized;

        _isgrounded = Physics.CheckSphere(transform.position - Vector3.up * 0.6f, 0.5f, _goundlayer);
    }
        // Update is called once per frame
    void FixedUpdate()
    {
            Debug.Log(MoveD);
            rg.AddForce(MoveD * _movespeed, ForceMode.Force);

        if(_isgrounded && Input.GetKey(KeyCode.Space))
        {
            rg.AddForce(Vector3.up * 5f, ForceMode.Impulse);
        }
    }

}
