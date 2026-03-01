using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001A7 RID: 423
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class AnimationEvent : MonoBehaviour
{
	// Token: 0x06002268 RID: 8808 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void oas(GameObject obj)
	{
		global::UnityEngine.Object.Destroy(obj);
	}

	// Token: 0x06002269 RID: 8809 RVA: 0x000A2F12 File Offset: 0x000A1112
	[NotObfuscatedCause("Because the method might be a animation method.")]
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void DestroyOnAnimationComplete()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600226A RID: 8810 RVA: 0x00117E76 File Offset: 0x00116076
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void CreateEggOnAnimationComplete()
	{
		TownMng.kli.altar.GetComponent<AltarController>().yq();
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600226B RID: 8811 RVA: 0x00117E76 File Offset: 0x00116076
	public void nnf()
	{
		TownMng.kli.altar.GetComponent<AltarController>().yq();
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600226C RID: 8812 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void hxm()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600226D RID: 8813 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void DisableOnAnimationComplete()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600226E RID: 8814 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void lde()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600226F RID: 8815 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void fxz(GameObject obj)
	{
		global::UnityEngine.Object.Destroy(obj);
	}

	// Token: 0x06002270 RID: 8816 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void lnb(GameObject obj)
	{
		global::UnityEngine.Object.Destroy(obj);
	}

	// Token: 0x06002271 RID: 8817 RVA: 0x00117E76 File Offset: 0x00116076
	public void inv()
	{
		TownMng.kli.altar.GetComponent<AltarController>().yq();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002272 RID: 8818 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void gxo()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06002273 RID: 8819 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void ffx()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06002275 RID: 8821 RVA: 0x00117E76 File Offset: 0x00116076
	public void gtr()
	{
		TownMng.kli.altar.GetComponent<AltarController>().yq();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002276 RID: 8822 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void DestroyOnAnimationCompleteWith(GameObject obj)
	{
		global::UnityEngine.Object.Destroy(obj);
	}
}
