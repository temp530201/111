using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001F1 RID: 497
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnEggHatch : MonoBehaviour
{
	// Token: 0x0600283C RID: 10300 RVA: 0x00140128 File Offset: 0x0013E328
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		if (this.target == null)
		{
			Debug.LogWarning(a.tzt());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.tzu() + this.target.name + a.tzv());
			return;
		}
		component.bfr();
	}

	// Token: 0x0600283D RID: 10301 RVA: 0x001401B4 File Offset: 0x0013E3B4
	private void jpn()
	{
		Button component = base.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(new UnityAction(this.OnClick));
		}
		else
		{
			Debug.LogError(a.tzw());
		}
		InfoMouseEvent component2 = base.GetComponent<InfoMouseEvent>();
		if (component2 != null)
		{
			component2.OnEnterChanged += this.OnMouseEnter;
			component2.OnExitChanged += this.OnMouseExit;
			return;
		}
		Debug.LogError(a.tzx());
	}

	// Token: 0x0600283E RID: 10302 RVA: 0x00140234 File Offset: 0x0013E434
	public void cc()
	{
		if (this.target == null)
		{
			Debug.LogWarning(a.tzy());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.tzz() + this.target.name + a.uaa());
			return;
		}
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ero(component);
	}

	// Token: 0x0600283F RID: 10303 RVA: 0x001402A4 File Offset: 0x0013E4A4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		if (this.target == null)
		{
			Debug.LogWarning(a.uab());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.uac() + this.target.name + a.tzv());
			return;
		}
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ero(component);
	}

	// Token: 0x06002840 RID: 10304 RVA: 0x00140314 File Offset: 0x0013E514
	private void myj()
	{
		Button component = base.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(new UnityAction(this.OnClick));
		}
		else
		{
			Debug.LogError(a.uad());
		}
		InfoMouseEvent component2 = base.GetComponent<InfoMouseEvent>();
		if (component2 != null)
		{
			component2.OnEnterChanged += this.OnMouseEnter;
			component2.OnExitChanged += this.OnMouseExit;
			return;
		}
		Debug.LogError(a.uae());
	}

	// Token: 0x06002841 RID: 10305 RVA: 0x00140394 File Offset: 0x0013E594
	public void ibb()
	{
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		if (this.target == null)
		{
			Debug.LogWarning(a.uaf());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.uag() + this.target.name + a.uah());
			return;
		}
		component.bfr();
	}

	// Token: 0x06002842 RID: 10306 RVA: 0x0014041D File Offset: 0x0013E61D
	public void ggu()
	{
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
	}

	// Token: 0x06002843 RID: 10307 RVA: 0x0014041D File Offset: 0x0013E61D
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
	}

	// Token: 0x06002845 RID: 10309 RVA: 0x00140434 File Offset: 0x0013E634
	public void fs()
	{
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		if (this.target == null)
		{
			Debug.LogWarning(a.uai());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.uaj() + this.target.name + a.uak());
			return;
		}
		component.bfr();
	}

	// Token: 0x06002846 RID: 10310 RVA: 0x001404C0 File Offset: 0x0013E6C0
	public void gpy()
	{
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		if (this.target == null)
		{
			Debug.LogWarning(a.ual());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.uam() + this.target.name + a.uan());
			return;
		}
		component.bfr();
	}

	// Token: 0x06002847 RID: 10311 RVA: 0x0014054C File Offset: 0x0013E74C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		Button component = base.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(new UnityAction(this.OnClick));
		}
		else
		{
			Debug.LogError(a.uao());
		}
		InfoMouseEvent component2 = base.GetComponent<InfoMouseEvent>();
		if (component2 != null)
		{
			component2.OnEnterChanged += this.OnMouseEnter;
			component2.OnExitChanged += this.OnMouseExit;
			return;
		}
		Debug.LogError(a.uap());
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x001405CC File Offset: 0x0013E7CC
	public void ghg()
	{
		if (this.target == null)
		{
			Debug.LogWarning(a.uaq());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.uar() + this.target.name + a.uas());
			return;
		}
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ero(component);
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x0014063C File Offset: 0x0013E83C
	public void okx()
	{
		if (this.target == null)
		{
			Debug.LogWarning(a.uat());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.uau() + this.target.name + a.uav());
			return;
		}
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ero(component);
	}

	// Token: 0x0600284A RID: 10314 RVA: 0x0014041D File Offset: 0x0013E61D
	public void ejv()
	{
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
	}

	// Token: 0x0600284B RID: 10315 RVA: 0x001406AC File Offset: 0x0013E8AC
	public void okl()
	{
		if (this.target == null)
		{
			Debug.LogWarning(a.uaw());
			return;
		}
		EggManager component = this.target.GetComponent<EggManager>();
		if (component == null)
		{
			Debug.LogWarning(a.uax() + this.target.name + a.uay());
			return;
		}
		UIController.oac.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ero(component);
	}

	// Token: 0x0600284C RID: 10316 RVA: 0x0014071C File Offset: 0x0013E91C
	private void llp()
	{
		Button component = base.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(new UnityAction(this.OnClick));
		}
		else
		{
			Debug.LogError(a.uaz());
		}
		InfoMouseEvent component2 = base.GetComponent<InfoMouseEvent>();
		if (component2 != null)
		{
			component2.OnEnterChanged += this.OnMouseEnter;
			component2.OnExitChanged += this.OnMouseExit;
			return;
		}
		Debug.LogError(a.uba());
	}

	// Token: 0x0600284D RID: 10317 RVA: 0x0014079C File Offset: 0x0013E99C
	private void hij()
	{
		Button component = base.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(new UnityAction(this.OnClick));
		}
		else
		{
			Debug.LogError(a.ubb());
		}
		InfoMouseEvent component2 = base.GetComponent<InfoMouseEvent>();
		if (component2 != null)
		{
			component2.OnEnterChanged += this.OnMouseEnter;
			component2.OnExitChanged += this.OnMouseExit;
			return;
		}
		Debug.LogError(a.ubc());
	}

	// Token: 0x04000B3D RID: 2877
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;
}
