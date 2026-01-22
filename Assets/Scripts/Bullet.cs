using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    public float lifetime = 3f;

    private Rigidbody rb;

  void Start()
  {
    rb = GetComponent<Rigidbody>();

    rb.linearVelocity = transform.forward * speed;

    Destroy(gameObject, lifetime);
  }

    // Update is called once per frame
  void OnCollisionEnter(Collision collision)
  {
    Destroy(gameObject);
  }
}
