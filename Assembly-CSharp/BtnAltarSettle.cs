using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001EA RID: 490
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnAltarSettle : MonoBehaviour
{
	// Token: 0x060027DC RID: 10204 RVA: 0x0013EBF7 File Offset: 0x0013CDF7
	public void dgr()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().els();
	}

	// Token: 0x060027DD RID: 10205 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027DE RID: 10206 RVA: 0x0013EC2F File Offset: 0x0013CE2F
	public void myf()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
	}

	// Token: 0x060027DF RID: 10207 RVA: 0x0013EBF7 File Offset: 0x0013CDF7
	public void nhx()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().els();
	}

	// Token: 0x060027E0 RID: 10208 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	public void jgz()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027E1 RID: 10209 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	public void ljc()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x0013EC48 File Offset: 0x0013CE48
	private void sy()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x0013EBF7 File Offset: 0x0013CDF7
	public void frg()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().els();
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x0013ECA0 File Offset: 0x0013CEA0
	private void hte()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x0013ECF8 File Offset: 0x0013CEF8
	private void cyb()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027E7 RID: 10215 RVA: 0x0013EC2F File Offset: 0x0013CE2F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
	}

	// Token: 0x060027E8 RID: 10216 RVA: 0x0013EBF7 File Offset: 0x0013CDF7
	public void grq()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().els();
	}

	// Token: 0x060027E9 RID: 10217 RVA: 0x0013ED50 File Offset: 0x0013CF50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027EA RID: 10218 RVA: 0x0013EDA8 File Offset: 0x0013CFA8
	private void ivs()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027EB RID: 10219 RVA: 0x0013EBF7 File Offset: 0x0013CDF7
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		UIController.oac.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().els();
	}

	// Token: 0x060027EC RID: 10220 RVA: 0x0013EC0D File Offset: 0x0013CE0D
	public void hhe()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().eki();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}
}
