using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000173 RID: 371
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class pnCrystalHp : MonoBehaviour
{
	// Token: 0x06001DF8 RID: 7672 RVA: 0x000F5320 File Offset: 0x000F3520
	public void isy()
	{
		if (this.crystal != null)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.crystal.transform.Find(a.nbc()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x000F5390 File Offset: 0x000F3590
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		if (this.crystal != null)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.crystal.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x000F5400 File Offset: 0x000F3600
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.crystal != null;
		this.dgn();
	}

	// Token: 0x06001DFB RID: 7675 RVA: 0x000F5418 File Offset: 0x000F3618
	public void dgn()
	{
		if (this.crystal != null && this.crystal.GetComponent<HeroManager>() != null && this.crystal.GetComponent<HeroManager>().heroUnit != null)
		{
			this.slider.value = this.crystal.GetComponent<HeroManager>().heroUnit.hp / this.crystal.GetComponent<HeroManager>().heroUnit.bps(a.bae());
		}
		if (this.crystal == null || this.crystal.GetComponent<HeroManager>().heroUnit.hp <= 0f)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x000F54C8 File Offset: 0x000F36C8
	public void mgv(GameObject a)
	{
		this.crystal = a;
		this.slider.value = a.GetComponent<HeroManager>().heroUnit.hp / a.GetComponent<HeroManager>().heroUnit.bps(a.nbd());
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x000F5400 File Offset: 0x000F3600
	private void isa()
	{
		this.crystal != null;
		this.dgn();
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000F5502 File Offset: 0x000F3702
	public void dgm(GameObject a)
	{
		this.crystal = a;
		this.slider.value = a.GetComponent<HeroManager>().heroUnit.hp / a.GetComponent<HeroManager>().heroUnit.bps(a.bae());
	}

	// Token: 0x040008C8 RID: 2248
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject crystal;

	// Token: 0x040008C9 RID: 2249
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Slider slider;
}
