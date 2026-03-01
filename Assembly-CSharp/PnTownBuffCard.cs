using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x0200024A RID: 586
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnTownBuffCard : MonoBehaviour
{
	// Token: 0x0600315B RID: 12635 RVA: 0x00182540 File Offset: 0x00180740
	private void brt()
	{
		if (!this.lkb && base.gameObject.activeSelf)
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(3285f, 7594f, 8398f);
			this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wpb(), null), Mathf.FloorToInt(this.townBuffGood.current_duration / -5095f));
		}
	}

	// Token: 0x0600315C RID: 12636 RVA: 0x001825EF File Offset: 0x001807EF
	public void fbp(TownBuff a, TownBuff b, bool c)
	{
		base.gameObject.SetActive(true);
		this.townBuffGood = a;
		this.townBuffBad = b;
		this.lkb = c;
		this.fbq();
	}

	// Token: 0x0600315D RID: 12637 RVA: 0x00182618 File Offset: 0x00180818
	public void fbq()
	{
		this.fbr();
		this.t_desc_bad.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(this.townBuffBad.nux, null), this.townBuffBad.param.ToString(), (this.townBuffBad.max_duration / 60f).ToString());
		this.t_desc_good.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(this.townBuffGood.nux, null), this.townBuffGood.param.ToString(), (this.townBuffGood.max_duration / 60f).ToString());
		this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wpc(), null), this.townBuffGood.max_duration / 60f);
	}

	// Token: 0x0600315E RID: 12638 RVA: 0x00182720 File Offset: 0x00180920
	public void maa()
	{
		if (this.lkb)
		{
			GameObject gameObject = TownMng.kli.decorates.Find(new Predicate<GameObject>(PnTownBuffCard.<>c.<>9.fbo));
			if (gameObject != null)
			{
				Transform transform = gameObject.transform.Find(a.wpd());
				if (transform != null)
				{
					base.transform.position = ZZTool.dxm(base.transform, transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
					return;
				}
			}
		}
		else
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(2752f, 6864f, 6675f);
		}
	}

	// Token: 0x06003160 RID: 12640 RVA: 0x00182808 File Offset: 0x00180A08
	private void mrg()
	{
		if (!this.lkb && base.gameObject.activeSelf)
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(-5210f, 7390f, 9876f);
			this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wpe(), null), Mathf.FloorToInt(this.townBuffGood.current_duration / 8960f));
		}
	}

	// Token: 0x06003161 RID: 12641 RVA: 0x001828B8 File Offset: 0x00180AB8
	public void eda()
	{
		if (this.lkb)
		{
			GameObject gameObject = TownMng.kli.decorates.Find(new Predicate<GameObject>(PnTownBuffCard.<>c.<>9.fbo));
			if (gameObject != null)
			{
				Transform transform = gameObject.transform.Find(a.wpf());
				if (transform != null)
				{
					base.transform.position = ZZTool.dxm(base.transform, transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
					return;
				}
			}
		}
		else
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(-7931f, -3779f, -886f);
		}
	}

	// Token: 0x06003162 RID: 12642 RVA: 0x001829A0 File Offset: 0x00180BA0
	public void iga()
	{
		if (this.lkb)
		{
			GameObject gameObject = TownMng.kli.decorates.Find(new Predicate<GameObject>(PnTownBuffCard.<>c.<>9.fbo));
			if (gameObject != null)
			{
				Transform transform = gameObject.transform.Find(a.wpg());
				if (transform != null)
				{
					base.transform.position = ZZTool.dxm(base.transform, transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
					return;
				}
			}
		}
		else
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(6048f, -1707f, 9729f);
		}
	}

	// Token: 0x06003163 RID: 12643 RVA: 0x00182A88 File Offset: 0x00180C88
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void FixedUpdate()
	{
		if (!this.lkb && base.gameObject.activeSelf)
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(0f, -10f, 0f);
			this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wph(), null), Mathf.FloorToInt(this.townBuffGood.current_duration / 60f));
		}
	}

	// Token: 0x06003164 RID: 12644 RVA: 0x00182B38 File Offset: 0x00180D38
	private void nqz()
	{
		if (!this.lkb && base.gameObject.activeSelf)
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(9677f, 510f, 3399f);
			this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wpi(), null), Mathf.FloorToInt(this.townBuffGood.current_duration / 9417f));
		}
	}

	// Token: 0x06003165 RID: 12645 RVA: 0x00182BE8 File Offset: 0x00180DE8
	public void edr()
	{
		this.fbr();
		this.t_desc_bad.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(this.townBuffBad.nux, null), this.townBuffBad.param.ToString(), (this.townBuffBad.max_duration / -2862f).ToString());
		this.t_desc_good.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(this.townBuffGood.nux, null), this.townBuffGood.param.ToString(), (this.townBuffGood.max_duration / 982f).ToString());
		this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wpj(), null), this.townBuffGood.max_duration / -5403f);
	}

	// Token: 0x06003166 RID: 12646 RVA: 0x00182CF0 File Offset: 0x00180EF0
	public void bgf()
	{
		if (this.lkb)
		{
			GameObject gameObject = TownMng.kli.decorates.Find(new Predicate<GameObject>(PnTownBuffCard.<>c.<>9.fbo));
			if (gameObject != null)
			{
				Transform transform = gameObject.transform.Find(a.wpk());
				if (transform != null)
				{
					base.transform.position = ZZTool.dxm(base.transform, transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
					return;
				}
			}
		}
		else
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(1019f, -773f, -7282f);
		}
	}

	// Token: 0x06003167 RID: 12647 RVA: 0x00182DD8 File Offset: 0x00180FD8
	private void dww()
	{
		if (!this.lkb && base.gameObject.activeSelf)
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(5477f, 2871f, -9447f);
			this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wpl(), null), Mathf.FloorToInt(this.townBuffGood.current_duration / 8584f));
		}
	}

	// Token: 0x06003168 RID: 12648 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003169 RID: 12649 RVA: 0x00182E88 File Offset: 0x00181088
	public void fbr()
	{
		if (this.lkb)
		{
			GameObject gameObject = TownMng.kli.decorates.Find(new Predicate<GameObject>(PnTownBuffCard.<>c.<>9.fbo));
			if (gameObject != null)
			{
				Transform transform = gameObject.transform.Find(a.pf());
				if (transform != null)
				{
					base.transform.position = ZZTool.dxm(base.transform, transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
					return;
				}
			}
		}
		else
		{
			base.transform.position = UIController.oac.uISceneTop.GetComponent<UISceneTop>().current_townbuff.transform.position + new Vector3(0f, -10f, 0f);
		}
	}

	// Token: 0x0600316A RID: 12650 RVA: 0x00182F70 File Offset: 0x00181170
	public void eig()
	{
		this.fbr();
		this.t_desc_bad.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(this.townBuffBad.nux, null), this.townBuffBad.param.ToString(), (this.townBuffBad.max_duration / 2649f).ToString());
		this.t_desc_good.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(this.townBuffGood.nux, null), this.townBuffGood.param.ToString(), (this.townBuffGood.max_duration / -4670f).ToString());
		this.t_desc_time.GetComponent<TextMeshProUGUI>().text = string.Format(MainController.kfg.i18N_Controller.dhe(a.wpm(), null), this.townBuffGood.max_duration / -8224f);
	}

	// Token: 0x0600316B RID: 12651 RVA: 0x00117E98 File Offset: 0x00116098
	public void irw()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04000E43 RID: 3651
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc_good;

	// Token: 0x04000E44 RID: 3652
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc_bad;

	// Token: 0x04000E45 RID: 3653
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc_time;

	// Token: 0x04000E46 RID: 3654
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TownBuff townBuffGood;

	// Token: 0x04000E47 RID: 3655
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TownBuff townBuffBad;

	// Token: 0x04000E48 RID: 3656
	private bool lkb;
}
