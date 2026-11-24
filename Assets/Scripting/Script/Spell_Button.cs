using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using DG.Tweening;

public class Spell_Button : MonoBehaviour
{
    [SerializeField] private Data_Spell spellData;

    [SerializeField] private TMP_Text spellNameText;
    [SerializeField] private TMP_Text spellDescriptionText;
    [SerializeField] private float spellCooldown;
    [SerializeField] private Image spellCooldownImage;
    [SerializeField] private Image IconImage;
    [SerializeField] private GameObject PlayerPrefab;
    [SerializeField] private GameObject TirePos;

    bool isOnCooldown = false;


    public void Initialize(Data_Spell spell)
    {
        PlayerPrefab = GameObject.FindGameObjectWithTag("Tag_Player");
        TirePos = GameObject.FindGameObjectWithTag("Tag_TirePos");
        spellData = spell;
        spellNameText.text = spellData._spellName;
        spellDescriptionText.text = spellData._spellDescription + "\n" + "Cooldown: " + spellData._spellCooldown + "s" + "\n" + "Damage: " + spellData._spellDamage;
        spellCooldown = spellData._spellCooldown;
        IconImage.sprite = spellData._spellIcon;
    }

    public void Hover()
    {
        spellDescriptionText.transform.gameObject.SetActive(true);
    }
    public void ExitHover()
    {
        spellDescriptionText.transform.gameObject.SetActive(false);
    }
    public void OnMouseDown()
    {
        if (!isOnCooldown)
        {
            isOnCooldown = true;
            StartCoroutine(CooldownCoroutine());
            CastSpell();
        }
    }

    public void CastSpell()
    {
        PlayerPrefab.GetComponent<Animator>().SetTrigger("Attack1H");

        GameObject projectile = Instantiate(spellData._ProjectilePrefab, TirePos.transform.position, Quaternion.identity);
        
        projectile.GetComponent<Bullet>().spellImpactPrefab = spellData._SpellImpactPrefab;
        projectile.GetComponent<Bullet>().damage = spellData._spellDamage;
        
        Vector3 directionRegard = PlayerPrefab.transform.forward;
        float distanceTotale = spellData._projectileSpeed * spellData._spellLifetime;
        Vector3 targetPosition = projectile.transform.position + (directionRegard * distanceTotale);
        
        projectile.transform.DOMove(targetPosition, spellData._spellLifetime).SetEase(Ease.Linear).SetLink(projectile);
    }

    IEnumerator CooldownCoroutine()
    {
        float elapsedTime = 0f;
        spellCooldownImage.fillAmount = 1f;

        while (elapsedTime < spellCooldown)
        {
            elapsedTime += Time.deltaTime;
            spellCooldownImage.fillAmount = 1f - (elapsedTime / spellCooldown);
            yield return null;
        }

        spellCooldownImage.fillAmount = 0f;
        isOnCooldown = false;
    }
}
