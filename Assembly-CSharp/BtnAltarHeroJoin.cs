using System;
using System.Collections;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020001E8 RID: 488
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnAltarHeroJoin : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	// Token: 0x060027BA RID: 10170 RVA: 0x0013E7CC File Offset: 0x0013C9CC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027BB RID: 10171 RVA: 0x0013E823 File Offset: 0x0013CA23
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekq();
	}

	// Token: 0x060027BD RID: 10173 RVA: 0x0013E83C File Offset: 0x0013CA3C
	public void mtl(PointerEventData eventData)
	{
		this.kyw = false;
		if (this.kyu != null)
		{
			base.StopCoroutine(this.kyu);
			this.kyu = null;
		}
		if (this.kyv)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekl();
			this.kyv = false;
		}
	}

	// Token: 0x060027BE RID: 10174 RVA: 0x0013E890 File Offset: 0x0013CA90
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerUp(PointerEventData eventData)
	{
		this.kyw = false;
		if (this.kyu != null)
		{
			base.StopCoroutine(this.kyu);
			this.kyu = null;
		}
		if (this.kyv)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekl();
			this.kyv = false;
		}
	}

	// Token: 0x060027BF RID: 10175 RVA: 0x0013E8E2 File Offset: 0x0013CAE2
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		if (this.kyu != null)
		{
			base.StopCoroutine(this.kyu);
			this.kyu = null;
		}
		if (this.kyv)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekl();
			this.kyv = false;
		}
	}

	// Token: 0x060027C0 RID: 10176 RVA: 0x0013E922 File Offset: 0x0013CB22
	public void dak()
	{
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
	}

	// Token: 0x060027C1 RID: 10177 RVA: 0x0013E8E2 File Offset: 0x0013CAE2
	private void oh()
	{
		if (this.kyu != null)
		{
			base.StopCoroutine(this.kyu);
			this.kyu = null;
		}
		if (this.kyv)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekl();
			this.kyv = false;
		}
	}

	// Token: 0x060027C2 RID: 10178 RVA: 0x0013E938 File Offset: 0x0013CB38
	private void ge()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027C3 RID: 10179 RVA: 0x0013E98F File Offset: 0x0013CB8F
	public void mqr()
	{
		if (this.kyv)
		{
			return;
		}
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekj();
	}

	// Token: 0x060027C4 RID: 10180 RVA: 0x0013E8E2 File Offset: 0x0013CAE2
	private void fvj()
	{
		if (this.kyu != null)
		{
			base.StopCoroutine(this.kyu);
			this.kyu = null;
		}
		if (this.kyv)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekl();
			this.kyv = false;
		}
	}

	// Token: 0x060027C5 RID: 10181 RVA: 0x0013E9B0 File Offset: 0x0013CBB0
	public void jqz(PointerEventData eventData)
	{
		this.kyw = false;
		if (this.kyu != null)
		{
			base.StopCoroutine(this.kyu);
			this.kyu = null;
		}
		if (this.kyv)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekl();
			this.kyv = false;
		}
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x0013E922 File Offset: 0x0013CB22
	public void mvj()
	{
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x0013E922 File Offset: 0x0013CB22
	public void bnt()
	{
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x0013E922 File Offset: 0x0013CB22
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
	}

	// Token: 0x060027C9 RID: 10185 RVA: 0x0013EA04 File Offset: 0x0013CC04
	public void bco(PointerEventData eventData)
	{
		this.kyw = false;
		if (this.kyu != null)
		{
			base.StopCoroutine(this.kyu);
			this.kyu = null;
		}
		if (this.kyv)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekl();
			this.kyv = false;
		}
	}

	// Token: 0x060027CA RID: 10186 RVA: 0x0013EA58 File Offset: 0x0013CC58
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerDown(PointerEventData eventData)
	{
		this.kyw = true;
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			if (this.kyu != null)
			{
				base.StopCoroutine(this.kyu);
			}
			this.kyu = base.StartCoroutine(this.egl());
		}
	}

	// Token: 0x060027CB RID: 10187 RVA: 0x0013E98F File Offset: 0x0013CB8F
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		if (this.kyv)
		{
			return;
		}
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekj();
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x0013EAB0 File Offset: 0x0013CCB0
	private void nqq()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x0013EB08 File Offset: 0x0013CD08
	private void oie()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x0013E922 File Offset: 0x0013CB22
	public void dui()
	{
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
	}

	// Token: 0x060027CF RID: 10191 RVA: 0x0013EB5F File Offset: 0x0013CD5F
	private IEnumerator egl()
	{
		yield return new WaitForSeconds(0.2f);
		if (this.kyw)
		{
			this.kyv = true;
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekk();
		}
		yield break;
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x0013EB5F File Offset: 0x0013CD5F
	private IEnumerator gbm()
	{
		yield return new WaitForSeconds(0.2f);
		if (this.kyw)
		{
			this.kyv = true;
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekk();
		}
		yield break;
	}

	// Token: 0x04000B2F RID: 2863
	private Coroutine kyu;

	// Token: 0x04000B30 RID: 2864
	private bool kyv;

	// Token: 0x04000B31 RID: 2865
	private bool kyw;

	// Token: 0x04000B32 RID: 2866
	private const float kyx = 0.2f;
}
