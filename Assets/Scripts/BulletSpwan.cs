using UnityEngine;

public class BulletSpwan : MonoBehaviour
{
    [SerializeField] GameObject _bullet;
    [SerializeField] Transform _position;
    void Update()
    {
        bullets();
    }

    private void bullets()
    {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            Instantiate(_bullet, _position);
        }
    }
}
