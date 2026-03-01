using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000E5 RID: 229
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class RageMagic : MonoBehaviour
{
	// Token: 0x060011BB RID: 4539 RVA: 0x000A4C84 File Offset: 0x000A2E84
	private IEnumerator nji()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdh();
		this.kcz = true;
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x000A4C84 File Offset: 0x000A2E84
	private IEnumerator cdg()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdh();
		this.kcz = true;
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x000A4C94 File Offset: 0x000A2E94
	private void cdh()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kcy);
		int num = 0;
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			HeroManager component = array2[i].GetComponent<HeroManager>();
			if (component != null && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister && !component.heroUnit.isChild)
			{
				if (!component.heroUnit.bpz(a.gs()))
				{
					this.cdi(component.gameObject);
					num++;
				}
				else
				{
					this.cdj(component.gameObject);
					num++;
				}
			}
		}
		Debug.Log(string.Format(a.hrm(), num));
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x000A4D58 File Offset: 0x000A2F58
	public void omb(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 2481f * a.cast_radius_mul;
		this.rageBuffPrefab = FXController.ntt.fx_rage;
		base.StartCoroutine(this.cdg());
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x000A4C84 File Offset: 0x000A2E84
	private IEnumerator chp()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdh();
		this.kcz = true;
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x000A4D90 File Offset: 0x000A2F90
	public void cdf(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 50f * a.cast_radius_mul;
		this.rageBuffPrefab = FXController.ntt.fx_rage;
		base.StartCoroutine(this.cdg());
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x000A4C84 File Offset: 0x000A2E84
	private IEnumerator ntz()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdh();
		this.kcz = true;
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x000A4DEB File Offset: 0x000A2FEB
	public void ekx(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 1977f * a.cast_radius_mul;
		this.rageBuffPrefab = FXController.ntt.fx_rage;
		base.StartCoroutine(this.cdg());
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x000A4E24 File Offset: 0x000A3024
	private void cdj(GameObject a)
	{
		HeroManager component = a.GetComponent<HeroManager>();
		HeroUnit heroUnit = ((component != null) ? component.heroUnit : null);
		if (heroUnit != null && heroUnit.bpz(a.gs()) && a.GetComponent<BuffManager>() != null)
		{
			this.cdi(a);
		}
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x000A4E69 File Offset: 0x000A3069
	public void ody(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 2867f * a.cast_radius_mul;
		this.rageBuffPrefab = FXController.ntt.fx_rage;
		base.StartCoroutine(this.cdg());
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x000A4EA4 File Offset: 0x000A30A4
	private void cdi(GameObject a)
	{
		BuffManager component = a.GetComponent<BuffManager>();
		if (component == null)
		{
			return;
		}
		RageBuff rageBuff = new RageBuff(int.Parse(this.magic_unit.level), null);
		if (rageBuff != null)
		{
			component.vz(rageBuff);
		}
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x000A2F12 File Offset: 0x000A1112
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void DestroySelf()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void beo()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x000A4EE3 File Offset: 0x000A30E3
	public void cck(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 35f * a.cast_radius_mul;
		this.rageBuffPrefab = FXController.ntt.fx_rage;
		base.StartCoroutine(this.cdg());
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void gk()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x000A4C84 File Offset: 0x000A2E84
	private IEnumerator mos()
	{
		yield return new WaitForSeconds(0.5f);
		this.cdh();
		this.kcz = true;
		yield return new WaitForSeconds(2f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x000A4F1C File Offset: 0x000A311C
	private void hnl(GameObject a)
	{
		BuffManager component = a.GetComponent<BuffManager>();
		if (component == null)
		{
			return;
		}
		RageBuff rageBuff = new RageBuff(int.Parse(this.magic_unit.level), null);
		if (rageBuff != null)
		{
			component.vz(rageBuff);
		}
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x000A4F5C File Offset: 0x000A315C
	private void bxj()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kcy);
		int num = 0;
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			HeroManager component = array2[i].GetComponent<HeroManager>();
			if (component != null && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister && !component.heroUnit.isChild)
			{
				if (!component.heroUnit.bpz(a.hrn()))
				{
					this.cdi(component.gameObject);
					num++;
				}
				else
				{
					this.cdj(component.gameObject);
					num++;
				}
			}
		}
		Debug.Log(string.Format(a.hro(), num));
	}

	// Token: 0x0400051C RID: 1308
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MagicUnit magic_unit;

	// Token: 0x0400051D RID: 1309
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float detectionRadius = 100f;

	// Token: 0x0400051E RID: 1310
	private LayerMask kcy = 256;

	// Token: 0x0400051F RID: 1311
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject rageBuffPrefab;

	// Token: 0x04000520 RID: 1312
	private bool kcz;
}
