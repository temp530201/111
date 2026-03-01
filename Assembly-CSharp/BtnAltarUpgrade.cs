using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001EC RID: 492
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnAltarUpgrade : MonoBehaviour
{
	// Token: 0x060027F8 RID: 10232 RVA: 0x0013EF08 File Offset: 0x0013D108
	private void cst()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027F9 RID: 10233 RVA: 0x0013EF5F File Offset: 0x0013D15F
	public void ctf()
	{
		UIController.oac.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
	}

	// Token: 0x060027FA RID: 10234 RVA: 0x0013EF75 File Offset: 0x0013D175
	public void evg()
	{
		UIController.oac.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ekt();
	}

	// Token: 0x060027FB RID: 10235 RVA: 0x0013EF8B File Offset: 0x0013D18B
	public void omi()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekh();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027FD RID: 10237 RVA: 0x0013EF8B File Offset: 0x0013D18B
	public void jop()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekh();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027FE RID: 10238 RVA: 0x0013EF8B File Offset: 0x0013D18B
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekh();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027FF RID: 10239 RVA: 0x0013EFB0 File Offset: 0x0013D1B0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x06002800 RID: 10240 RVA: 0x0013EF8B File Offset: 0x0013D18B
	public void jkl()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekh();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002801 RID: 10241 RVA: 0x0013EF5F File Offset: 0x0013D15F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
	}

	// Token: 0x06002802 RID: 10242 RVA: 0x0013EF75 File Offset: 0x0013D175
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		UIController.oac.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ekt();
	}

	// Token: 0x06002803 RID: 10243 RVA: 0x0013EF8B File Offset: 0x0013D18B
	public void bky()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekh();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}
}
