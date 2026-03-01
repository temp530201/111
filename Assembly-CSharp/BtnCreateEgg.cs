using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001EF RID: 495
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnCreateEgg : MonoBehaviour
{
	// Token: 0x06002825 RID: 10277 RVA: 0x0013F5A0 File Offset: 0x0013D7A0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		this.kyy = component.hero1;
		this.kyz = component.hero2;
		if (this.kyy.GetComponent<HeroManager>().heroUnit.isBlessed || this.kyz.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.tzh(),
				component.hero1.GetComponent<HeroManager>().heroUnit.id,
				a.tzi(),
				component.hero1.GetComponent<HeroManager>().heroUnit.isBlessed.ToString(),
				a.dmf(),
				component.hero2.GetComponent<HeroManager>().heroUnit.id,
				a.tzi(),
				component.hero2.GetComponent<HeroManager>().heroUnit.isBlessed.ToString()
			}));
			if (!component.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero1.transform, 15f);
				component.fx_lightning_l.SetActive(false);
			}
			else if (!component.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero2.transform, 15f);
				component.fx_lightning_r.SetActive(false);
			}
			component.yu();
			TownMng.kli.townData.cvb();
			SteamAchievementMng.Instance.dnc();
			TownMng.kli.townData.cvs();
			TownMng.kli.townData.cvr();
			base.GetComponent<InfoMouseEvent>().nym = false;
			return;
		}
		Debug.Log(a.igz());
		FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero1.transform, 15f);
		FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero2.transform, 15f);
		component.hero1.transform.position += new Vector3(0f, 9999f, 0f);
		component.hero2.transform.position += new Vector3(0f, 9999f, 0f);
		component.fx_lightning_l.SetActive(false);
		component.fx_lightning_r.SetActive(false);
		component.fx_book.SetActive(false);
		component.ys();
		component.yt();
		TownMng.kli.townData.cvb();
		SteamAchievementMng.Instance.dnc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002826 RID: 10278 RVA: 0x0013F897 File Offset: 0x0013DA97
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
	}

	// Token: 0x06002827 RID: 10279 RVA: 0x0013F8AD File Offset: 0x0013DAAD
	private void kci()
	{
		this.egm();
	}

	// Token: 0x06002828 RID: 10280 RVA: 0x0013F8B8 File Offset: 0x0013DAB8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x06002829 RID: 10281 RVA: 0x0013F910 File Offset: 0x0013DB10
	public void egm()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().riteBtn_anchor, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x0600282A RID: 10282 RVA: 0x0013F8AD File Offset: 0x0013DAAD
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.egm();
	}

	// Token: 0x0600282B RID: 10283 RVA: 0x0013F8AD File Offset: 0x0013DAAD
	private void iuj()
	{
		this.egm();
	}

	// Token: 0x0600282C RID: 10284 RVA: 0x0013F968 File Offset: 0x0013DB68
	public void fpn()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		this.kyy = component.hero1;
		this.kyz = component.hero2;
		if (this.kyy.GetComponent<HeroManager>().heroUnit.isBlessed || this.kyz.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.tzj(),
				component.hero1.GetComponent<HeroManager>().heroUnit.id,
				a.tzk(),
				component.hero1.GetComponent<HeroManager>().heroUnit.isBlessed.ToString(),
				a.tzl(),
				component.hero2.GetComponent<HeroManager>().heroUnit.id,
				a.tzm(),
				component.hero2.GetComponent<HeroManager>().heroUnit.isBlessed.ToString()
			}));
			if (!component.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero1.transform, -4427f);
				component.fx_lightning_l.SetActive(false);
			}
			else if (!component.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero2.transform, -9175f);
				component.fx_lightning_r.SetActive(false);
			}
			component.yu();
			TownMng.kli.townData.cvb();
			SteamAchievementMng.Instance.dnc();
			TownMng.kli.townData.cvs();
			TownMng.kli.townData.cvr();
			base.GetComponent<InfoMouseEvent>().nym = false;
			return;
		}
		Debug.Log(a.tzn());
		FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero1.transform, 3464f);
		FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero2.transform, -5009f);
		component.hero1.transform.position += new Vector3(-2512f, -5895f, 6561f);
		component.hero2.transform.position += new Vector3(4138f, 605f, 1439f);
		component.fx_lightning_l.SetActive(false);
		component.fx_lightning_r.SetActive(false);
		component.fx_book.SetActive(false);
		component.ys();
		component.yt();
		TownMng.kli.townData.cvb();
		SteamAchievementMng.Instance.dnc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x0600282D RID: 10285 RVA: 0x0013FC60 File Offset: 0x0013DE60
	private void hky()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x0600282E RID: 10286 RVA: 0x0013FCB8 File Offset: 0x0013DEB8
	public void moo()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		this.kyy = component.hero1;
		this.kyz = component.hero2;
		if (this.kyy.GetComponent<HeroManager>().heroUnit.isBlessed || this.kyz.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.tzo(),
				component.hero1.GetComponent<HeroManager>().heroUnit.id,
				a.tzp(),
				component.hero1.GetComponent<HeroManager>().heroUnit.isBlessed.ToString(),
				a.tzq(),
				component.hero2.GetComponent<HeroManager>().heroUnit.id,
				a.tzr(),
				component.hero2.GetComponent<HeroManager>().heroUnit.isBlessed.ToString()
			}));
			if (!component.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero1.transform, 1425f);
				component.fx_lightning_l.SetActive(false);
			}
			else if (!component.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero2.transform, -7814f);
				component.fx_lightning_r.SetActive(false);
			}
			component.yu();
			TownMng.kli.townData.cvb();
			SteamAchievementMng.Instance.dnc();
			TownMng.kli.townData.cvs();
			TownMng.kli.townData.cvr();
			base.GetComponent<InfoMouseEvent>().nym = false;
			return;
		}
		Debug.Log(a.tzs());
		FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero1.transform, -6853f);
		FXController.ntt.cha(FXController.ntt.fx_spirite, component.hero2.transform, 2388f);
		component.hero1.transform.position += new Vector3(-4940f, -6427f, -2799f);
		component.hero2.transform.position += new Vector3(-3935f, -5129f, 5796f);
		component.fx_lightning_l.SetActive(false);
		component.fx_lightning_r.SetActive(false);
		component.fx_book.SetActive(false);
		component.ys();
		component.yt();
		TownMng.kli.townData.cvb();
		SteamAchievementMng.Instance.dnc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x0600282F RID: 10287 RVA: 0x0013FFAF File Offset: 0x0013E1AF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().enn();
	}

	// Token: 0x06002831 RID: 10289 RVA: 0x0013FFC8 File Offset: 0x0013E1C8
	public void dfu()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().riteBtn_anchor, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002832 RID: 10290 RVA: 0x00140020 File Offset: 0x0013E220
	public void dfj()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().riteBtn_anchor, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x04000B38 RID: 2872
	private GameObject kyy;

	// Token: 0x04000B39 RID: 2873
	private GameObject kyz;
}
