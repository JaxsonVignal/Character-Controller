using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private float spawnDistance = 1f;

    private InputAction attackAction;

    private void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        if (attackAction.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        Vector3 spawnPos = transform.position + transform.forward * spawnDistance;
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, transform.rotation);

        bullet.GetComponent<Rigidbody>().AddForce(transform.forward * shootForce, ForceMode.Impulse);
        Destroy(bullet, 5f);
    }
}
