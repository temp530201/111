using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001EB RID: 491
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnAltarHeroSettle : MonoBehaviour
{
	// Token: 0x060027ED RID: 10221 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027EE RID: 10222 RVA: 0x0013EBF7 File Offset: 0x0013CDF7
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().els();
	}

	// Token: 0x060027EF RID: 10223 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	public void noe()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027F0 RID: 10224 RVA: 0x0013EE00 File Offset: 0x0013D000
	private void lzz()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027F1 RID: 10225 RVA: 0x0013EE58 File Offset: 0x0013D058
	private void doo()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027F2 RID: 10226 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	public void gdc()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027F3 RID: 10227 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	public void mb()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027F4 RID: 10228 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	public void inw()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027F5 RID: 10229 RVA: 0x0013EEB0 File Offset: 0x0013D0B0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027F6 RID: 10230 RVA: 0x0013EC2F File Offset: 0x0013CE2F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
	}
}
