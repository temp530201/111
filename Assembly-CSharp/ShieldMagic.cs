using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000E7 RID: 231
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ShieldMagic : MonoBehaviour
{
	// Token: 0x060011DA RID: 4570 RVA: 0x000A50C4 File Offset: 0x000A32C4
	private void hbq(GameObject a)
	{
		HeroManager component = a.GetComponent<HeroManager>();
		HeroUnit heroUnit = ((component != null) ? component.heroUnit : null);
		if (heroUnit != null && heroUnit.bpz(a.hrp()) && a.GetComponent<BuffManager>() != null)
		{
			this.cdr(a);
		}
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x000A5109 File Offset: 0x000A3309
	private IEnumerator cdp()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdq();
		this.kde = true;
		if (this.shieldMagicEffectPrefab != null)
		{
			global::UnityEngine.Object.Destroy(global::UnityEngine.Object.Instantiate<GameObject>(this.shieldMagicEffectPrefab, base.transform.position, Quaternion.identity), 3f);
		}
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x000A2F12 File Offset: 0x000A1112
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void DestroySelf()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x000A5118 File Offset: 0x000A3318
	private void hpf()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kdd);
		int num = 0;
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			HeroManager component = array2[i].GetComponent<HeroManager>();
			if (component != null && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister)
			{
				if (!component.heroUnit.xg())
				{
					this.cdr(component.gameObject);
					num++;
					this.cdt(component.gameObject);
				}
				else
				{
					this.cds(component.gameObject);
					num++;
				}
			}
		}
		Debug.Log(string.Format(a.hrq(), num));
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x000A51D3 File Offset: 0x000A33D3
	private void ljx(GameObject a)
	{
		if (FXController.ntt != null)
		{
			FXController.ntt.chc(this.shieldGainEffectPrefab, a.transform);
		}
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x000A51FC File Offset: 0x000A33FC
	private void cdr(GameObject a)
	{
		BuffManager component = a.GetComponent<BuffManager>();
		if (component == null)
		{
			return;
		}
		float base_damage = this.magic_unit.base_damage;
		float param = this.magic_unit.param3;
		float param2 = this.magic_unit.param1;
		Buff buff = Buff.vq(a.gr(), a.gz(), this.shieldBuffPrefab, null, int.Parse(this.magic_unit.level), null);
		if (buff != null)
		{
			component.vz(buff);
		}
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x000A5270 File Offset: 0x000A3470
	private void cds(GameObject a)
	{
		HeroManager component = a.GetComponent<HeroManager>();
		HeroUnit heroUnit = ((component != null) ? component.heroUnit : null);
		if (heroUnit != null && heroUnit.bpz(a.gr()) && a.GetComponent<BuffManager>() != null)
		{
			this.cdr(a);
		}
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x000A52B8 File Offset: 0x000A34B8
	public void cdo(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 50f * a.cast_radius_mul;
		this.shieldMagicEffectPrefab = FXController.ntt.fx_magic_shield;
		this.shieldGainEffectPrefab = FXController.ntt.fx_gain_shield;
		this.shieldBuffPrefab = FXController.ntt.fx_shield_beAttack;
		base.StartCoroutine(this.cdp());
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x000A531C File Offset: 0x000A351C
	public void kne(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 1666f * a.cast_radius_mul;
		this.shieldMagicEffectPrefab = FXController.ntt.fx_magic_shield;
		this.shieldGainEffectPrefab = FXController.ntt.fx_gain_shield;
		this.shieldBuffPrefab = FXController.ntt.fx_shield_beAttack;
		base.StartCoroutine(this.cdp());
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x000A5380 File Offset: 0x000A3580
	private void lfa(GameObject a)
	{
		HeroManager component = a.GetComponent<HeroManager>();
		HeroUnit heroUnit = ((component != null) ? component.heroUnit : null);
		if (heroUnit != null && heroUnit.bpz(a.hrr()) && a.GetComponent<BuffManager>() != null)
		{
			this.cdr(a);
		}
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void ntu(Collision collision)
	{
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x000A5109 File Offset: 0x000A3309
	private IEnumerator csq()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdq();
		this.kde = true;
		if (this.shieldMagicEffectPrefab != null)
		{
			global::UnityEngine.Object.Destroy(global::UnityEngine.Object.Instantiate<GameObject>(this.shieldMagicEffectPrefab, base.transform.position, Quaternion.identity), 3f);
		}
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x000A5109 File Offset: 0x000A3309
	private IEnumerator dqw()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdq();
		this.kde = true;
		if (this.shieldMagicEffectPrefab != null)
		{
			global::UnityEngine.Object.Destroy(global::UnityEngine.Object.Instantiate<GameObject>(this.shieldMagicEffectPrefab, base.transform.position, Quaternion.identity), 3f);
		}
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x000A5109 File Offset: 0x000A3309
	private IEnumerator ito()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdq();
		this.kde = true;
		if (this.shieldMagicEffectPrefab != null)
		{
			global::UnityEngine.Object.Destroy(global::UnityEngine.Object.Instantiate<GameObject>(this.shieldMagicEffectPrefab, base.transform.position, Quaternion.identity), 3f);
		}
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x000A53C8 File Offset: 0x000A35C8
	private void cdq()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kdd);
		int num = 0;
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			HeroManager component = array2[i].GetComponent<HeroManager>();
			if (component != null && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister)
			{
				if (!component.heroUnit.xg())
				{
					this.cdr(component.gameObject);
					num++;
					this.cdt(component.gameObject);
				}
				else
				{
					this.cds(component.gameObject);
					num++;
				}
			}
		}
		Debug.Log(string.Format(a.hrs(), num));
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x000A51D3 File Offset: 0x000A33D3
	private void crx(GameObject a)
	{
		if (FXController.ntt != null)
		{
			FXController.ntt.chc(this.shieldGainEffectPrefab, a.transform);
		}
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x000A5109 File Offset: 0x000A3309
	private IEnumerator gc()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdq();
		this.kde = true;
		if (this.shieldMagicEffectPrefab != null)
		{
			global::UnityEngine.Object.Destroy(global::UnityEngine.Object.Instantiate<GameObject>(this.shieldMagicEffectPrefab, base.transform.position, Quaternion.identity), 3f);
		}
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x000A5484 File Offset: 0x000A3684
	private void bbk(GameObject a)
	{
		HeroManager component = a.GetComponent<HeroManager>();
		HeroUnit heroUnit = ((component != null) ? component.heroUnit : null);
		if (heroUnit != null && heroUnit.bpz(a.hrt()) && a.GetComponent<BuffManager>() != null)
		{
			this.cdr(a);
		}
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x000A51D3 File Offset: 0x000A33D3
	private void lqd(GameObject a)
	{
		if (FXController.ntt != null)
		{
			FXController.ntt.chc(this.shieldGainEffectPrefab, a.transform);
		}
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void lki(Collision collision)
	{
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x000A54CC File Offset: 0x000A36CC
	private void jfj(GameObject a)
	{
		HeroManager component = a.GetComponent<HeroManager>();
		HeroUnit heroUnit = ((component != null) ? component.heroUnit : null);
		if (heroUnit != null && heroUnit.bpz(a.hru()) && a.GetComponent<BuffManager>() != null)
		{
			this.cdr(a);
		}
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x000A51D3 File Offset: 0x000A33D3
	private void cdt(GameObject a)
	{
		if (FXController.ntt != null)
		{
			FXController.ntt.chc(this.shieldGainEffectPrefab, a.transform);
		}
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x000A51D3 File Offset: 0x000A33D3
	private void hzj(GameObject a)
	{
		if (FXController.ntt != null)
		{
			FXController.ntt.chc(this.shieldGainEffectPrefab, a.transform);
		}
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void hcu()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void mpv(Collision collision)
	{
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void lu(Collision collision)
	{
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x000A5534 File Offset: 0x000A3734
	public void gys(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = -5071f * a.cast_radius_mul;
		this.shieldMagicEffectPrefab = FXController.ntt.fx_magic_shield;
		this.shieldGainEffectPrefab = FXController.ntt.fx_gain_shield;
		this.shieldBuffPrefab = FXController.ntt.fx_shield_beAttack;
		base.StartCoroutine(this.cdp());
	}

	// Token: 0x04000524 RID: 1316
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MagicUnit magic_unit;

	// Token: 0x04000525 RID: 1317
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float detectionRadius = 100f;

	// Token: 0x04000526 RID: 1318
	private LayerMask kdd = 256;

	// Token: 0x04000527 RID: 1319
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject shieldMagicEffectPrefab;

	// Token: 0x04000528 RID: 1320
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject shieldGainEffectPrefab;

	// Token: 0x04000529 RID: 1321
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject shieldBuffPrefab;

	// Token: 0x0400052A RID: 1322
	private bool kde;
}
