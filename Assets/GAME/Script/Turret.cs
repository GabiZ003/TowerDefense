using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Boutique")]
    [SerializeField] private string turretName = "Tourelle";
    [SerializeField] private int cost = 50;
    [Header("Tir")]
    [SerializeField] private float range = 5f;
    [SerializeField] private float fireRate = 2f;  
    [SerializeField] private int damage = 2;
    [SerializeField] private GameObject projectilePrefab;
    [Header("Rotation")]
    [SerializeField] private Transform head;           
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float angleOffset = 0f;    
    private Enemy target;
    private float fireCountdown = 0f;
    public string GetName()
    {
        return turretName;
    }
    public int GetCost()
    {
        return cost;
    }
    private void Update()
    {
        FindTarget();
        
        if (target == null) return;
        Aim();
        fireCountdown -= Time.deltaTime;
        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }
    }
    private void FindTarget()
    {
        target = null;
        
        Collider[] colliders = Physics.OverlapSphere(transform.position, range);
        foreach (Collider col in colliders)
        {
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                target = enemy;
                return; 
            }
        }
    }