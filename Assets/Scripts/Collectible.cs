using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotateSpeed = 120f;

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.AddScore(1);

        Destroy(gameObject);

        if (GameObject.FindGameObjectsWithTag("Collectible").Length == 1)
        {
            GameManager.Instance.Victory();
        }
    }
}