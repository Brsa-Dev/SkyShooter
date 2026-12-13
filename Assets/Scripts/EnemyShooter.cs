using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform[] firePoints;   // un tableau : on y glisse les 2 FirePoints
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private AudioClip shootSound;

    private float nextFireTime;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        // Délai aléatoire avant le 1er tir, sinon tous les tireurs tirent en même temps
        nextFireTime = Time.time + Random.Range(0.5f, fireRate);
    }

    void Update()
    {
        // Indice : la même condition que le tir du joueur… sans la touche Espace
        if (Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Fire()
    {
        // Indice : on parcourt le tableau, et chaque balle apparaît
        // à la position du point de tir, pas à celle de l'ennemi
        foreach (Transform point in firePoints)
        {
            Instantiate(bulletPrefab, point.position, Quaternion.identity);
        }
        audioSource.PlayOneShot(shootSound);
    }
}