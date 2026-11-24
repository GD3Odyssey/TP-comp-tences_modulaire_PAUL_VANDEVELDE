using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject spellImpactPrefab;
    public float damage;
    void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Tag_Ennemi"))
        {
            gameObject.SetActive(false);
            if (spellImpactPrefab != null)
            {
                collision.gameObject.GetComponent<PV_Boss>().TakeDamage(damage);
                Debug.Log(damage);
                GameObject impact = Instantiate(spellImpactPrefab, transform.position, Quaternion.identity);
                Destroy(impact, 2f);
            }
        }
    }
}
