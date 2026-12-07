using UnityEngine;

public class TeleportationZone : MonoBehaviour
{
    [SerializeField] private Transform teleportDestination;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();

            if (cc != null)
                cc.enabled = false;

            other.transform.position = teleportDestination.position;

            if (cc != null)
                cc.enabled = true;
        }
    }
}
