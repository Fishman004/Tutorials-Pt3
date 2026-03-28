using UnityEngine;

public class DuckShoo : MonoBehaviour
{
    [SerializeField] private Duck duck;
    [SerializeField] private Transform player;
    [SerializeField] private float shooDistance = 2f;

    private void Update()
    {
        if (player == null || duck == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= shooDistance && Input.GetKeyDown(KeyCode.E))
        {
            duck.Shoo();
        }
    }
}
