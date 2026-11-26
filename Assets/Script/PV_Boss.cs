using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PV_Boss : MonoBehaviour
{
    [SerializeField] private Image healthBarImage;
    [SerializeField] private Animator bossAnimator;
    [SerializeField] private float maxPV = 100f;
    [SerializeField] private float waitRevave = 5;
    private float currentPV;

    private void Start()
    {
        currentPV = maxPV;
        UpdateHealthBar();
    }
    public void TakeDamage(float damage)
    {
        currentPV -= damage;
        currentPV = Mathf.Clamp(currentPV, 0f, maxPV);
        UpdateHealthBar();

        if (currentPV <= 0f)
        {
            Die();
            bossAnimator.SetBool("Die", true);
        }
        else
        {
            bossAnimator.SetTrigger("TakeDamage");
        }
    }

    public void UpdateHealthBar()
    {
        float fillAmount = currentPV / maxPV;
        healthBarImage.fillAmount = fillAmount;
    }

    private void Die()
    {
        Debug.Log("Le boss est mort !");
        StartCoroutine(Rivave());
    }

    IEnumerator Rivave()
    {
        yield return new WaitForSeconds(waitRevave);
        currentPV = maxPV;
        bossAnimator.SetBool("Die", false);
        UpdateHealthBar();
    }
}
