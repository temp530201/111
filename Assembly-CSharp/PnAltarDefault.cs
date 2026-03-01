using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000202 RID: 514
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnAltarDefault : MonoBehaviour
{
	// Token: 0x06002A40 RID: 10816 RVA: 0x0014BD6D File Offset: 0x00149F6D
	public void eki()
	{
		this.ekf();
		UIController.oac.fdj();
		TownMng.kli.altar.GetComponent<AltarController>().yf();
	}

	// Token: 0x06002A41 RID: 10817 RVA: 0x0014BD93 File Offset: 0x00149F93
	public void ekj()
	{
		if (this.lcn)
		{
			return;
		}
		this.ekf();
		TownMng.kli.altar.GetComponent<AltarController>().yg();
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
	}

	// Token: 0x06002A42 RID: 10818 RVA: 0x0014BDCC File Offset: 0x00149FCC
	private IEnumerator nki()
	{
		yield return null;
		if (this.toggle_auto_boss_parent != null && this.toggle_auto_boss_parent.transform.childCount > 0)
		{
			Transform child = this.toggle_auto_boss_parent.transform.GetChild(0);
			if (child != null)
			{
				RectTransform component = child.GetComponent<RectTransform>();
				if (component != null)
				{
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate(component);
				}
			}
		}
		yield break;
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x0014BDDC File Offset: 0x00149FDC
	public void jbu(AltarController a)
	{
		base.gameObject.SetActive(true);
		TownMng.kli.altar = a.gameObject;
		this.ekf();
		if (this.toggle_auto_boss != null && MenuDataManager.kfu != null && a.altarUnit.level >= 3)
		{
			this.toggle_auto_boss.isOn = MenuDataManager.kfu.isAutoBoss;
		}
		base.StartCoroutine(this.eke());
	}

	// Token: 0x06002A44 RID: 10820 RVA: 0x0014BD6D File Offset: 0x00149F6D
	public void nfb()
	{
		this.ekf();
		UIController.oac.fdj();
		TownMng.kli.altar.GetComponent<AltarController>().yf();
	}

	// Token: 0x06002A45 RID: 10821 RVA: 0x0014BD93 File Offset: 0x00149F93
	public void gki()
	{
		if (this.lcn)
		{
			return;
		}
		this.ekf();
		TownMng.kli.altar.GetComponent<AltarController>().yg();
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
	}

	// Token: 0x06002A46 RID: 10822 RVA: 0x0014BE58 File Offset: 0x0014A058
	public void ekg()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002A47 RID: 10823 RVA: 0x0014BEB2 File Offset: 0x0014A0B2
	public void ekh()
	{
		this.ekf();
		TownMng.kli.altar.GetComponent<AltarController>().ye();
		UIController.oac.fdj();
	}

	// Token: 0x06002A48 RID: 10824 RVA: 0x0014BD93 File Offset: 0x00149F93
	public void dfz()
	{
		if (this.lcn)
		{
			return;
		}
		this.ekf();
		TownMng.kli.altar.GetComponent<AltarController>().yg();
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
	}

	// Token: 0x06002A49 RID: 10825 RVA: 0x0014BDCC File Offset: 0x00149FCC
	private IEnumerator eke()
	{
		yield return null;
		if (this.toggle_auto_boss_parent != null && this.toggle_auto_boss_parent.transform.childCount > 0)
		{
			Transform child = this.toggle_auto_boss_parent.transform.GetChild(0);
			if (child != null)
			{
				RectTransform component = child.GetComponent<RectTransform>();
				if (component != null)
				{
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate(component);
				}
			}
		}
		yield break;
	}

	// Token: 0x06002A4A RID: 10826 RVA: 0x0014BED8 File Offset: 0x0014A0D8
	public void lyw()
	{
		this.ekl();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A4B RID: 10827 RVA: 0x0014BEEC File Offset: 0x0014A0EC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		this.ekg();
	}

	// Token: 0x06002A4C RID: 10828 RVA: 0x0014BEF4 File Offset: 0x0014A0F4
	private IEnumerator emu()
	{
		while (this.lcn)
		{
			if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
			{
				this.lcn = false;
				break;
			}
			if (!TownMng.kli.altar.GetComponent<AltarController>().xu())
			{
				this.lcn = false;
				break;
			}
			this.ekf();
			TownMng.kli.altar.GetComponent<AltarController>().yg();
			UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
			float num = ((Time.time - this.lco >= 5f) ? 0.1f : 0.3f);
			yield return new WaitForSeconds(num);
		}
		this.lcm = null;
		this.lco = 0f;
		yield break;
	}

	// Token: 0x06002A4D RID: 10829 RVA: 0x0014BF04 File Offset: 0x0014A104
	public void jdm()
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			return;
		}
		if (!TownMng.kli.altar.GetComponent<AltarController>().xu())
		{
			return;
		}
		if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
		{
			return;
		}
		if (this.lcm != null)
		{
			base.StopCoroutine(this.lcm);
		}
		this.lcn = true;
		this.lco = Time.time;
		this.lcm = base.StartCoroutine(this.ekm());
	}

	// Token: 0x06002A4E RID: 10830 RVA: 0x0014BDCC File Offset: 0x00149FCC
	private IEnumerator ve()
	{
		yield return null;
		if (this.toggle_auto_boss_parent != null && this.toggle_auto_boss_parent.transform.childCount > 0)
		{
			Transform child = this.toggle_auto_boss_parent.transform.GetChild(0);
			if (child != null)
			{
				RectTransform component = child.GetComponent<RectTransform>();
				if (component != null)
				{
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate(component);
				}
			}
		}
		yield break;
	}

	// Token: 0x06002A4F RID: 10831 RVA: 0x0014BF94 File Offset: 0x0014A194
	private void eko()
	{
		if (iz.fnq(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).low == a.bca())
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.uoo(), null), a.s(), this.toggle_auto_boss.transform.position + new Vector3(0f, 5f, 0f));
			return;
		}
		if (iz.fnq(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).low == a.fgs())
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.uop(), null), a.s(), this.toggle_auto_boss.transform.position + new Vector3(0f, 5f, 0f));
		}
	}

	// Token: 0x06002A50 RID: 10832 RVA: 0x0014BED8 File Offset: 0x0014A0D8
	public void fym()
	{
		this.ekl();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A51 RID: 10833 RVA: 0x0014C0BC File Offset: 0x0014A2BC
	private void ekn(bool a)
	{
		if (MenuDataManager.kfu != null)
		{
			MenuDataManager.kfu.isAutoBoss = a;
		}
	}

	// Token: 0x06002A52 RID: 10834 RVA: 0x0014C0D8 File Offset: 0x0014A2D8
	public void eln()
	{
		this.ekg();
		GameObject gameObject = TownMng.kli.czp(a.uoq());
		if (gameObject != null)
		{
			this.lcl = int.Parse(gameObject.GetComponent<DecorateBar>().nrr);
		}
		else
		{
			this.lcl = 0;
		}
		if (TownMng.kli.nvo < (long)TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npb)
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = true;
		}
		if (TownMng.kli.buildings.Count >= TownMng.kli.altar.GetComponent<AltarController>().altarUnit.nox)
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = false;
		}
		else if (TownMng.kli.nvn < (long)int.Parse(kk.gfq(TownMng.kli.buildings.Count.ToString()).lxm))
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = true;
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.HeroJoin_Button.GetComponent<Image>().sprite = this.btn_visit_h_bless;
		}
		else
		{
			this.HeroJoin_Button.GetComponent<Image>().sprite = this.btn_visit_h;
		}
		if (TownMng.kli.heros.Count + TownMng.kli.eggs.Count >= TownMng.kli.czj() + this.lcl)
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = false;
		}
		else if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = true;
		}
		if (this.toggle_auto_boss != null)
		{
			if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level >= 2)
			{
				this.toggle_auto_boss_parent.SetActive(true);
				this.toggle_auto_boss.interactable = true;
				return;
			}
			this.toggle_auto_boss_parent.SetActive(false);
			if (MenuDataManager.kfu != null)
			{
				MenuDataManager.kfu.isAutoBoss = false;
			}
		}
	}

	// Token: 0x06002A53 RID: 10835 RVA: 0x0014BD6D File Offset: 0x00149F6D
	public void ji()
	{
		this.ekf();
		UIController.oac.fdj();
		TownMng.kli.altar.GetComponent<AltarController>().yf();
	}

	// Token: 0x06002A54 RID: 10836 RVA: 0x0014C348 File Offset: 0x0014A548
	public void cmp()
	{
		if (this.toggle_auto_boss != null)
		{
			this.toggle_auto_boss.onValueChanged.AddListener(new UnityAction<bool>(this.ekn));
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eko;
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnExitChanged += this.ekp;
		}
	}

	// Token: 0x06002A55 RID: 10837 RVA: 0x0014C3B8 File Offset: 0x0014A5B8
	public void fzz()
	{
		if (this.toggle_auto_boss != null)
		{
			this.toggle_auto_boss.onValueChanged.AddListener(new UnityAction<bool>(this.ekn));
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eko;
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnExitChanged += this.ekp;
		}
	}

	// Token: 0x06002A56 RID: 10838 RVA: 0x0014BD6D File Offset: 0x00149F6D
	public void bvo()
	{
		this.ekf();
		UIController.oac.fdj();
		TownMng.kli.altar.GetComponent<AltarController>().yf();
	}

	// Token: 0x06002A57 RID: 10839 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void bqt()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002A58 RID: 10840 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void lcu()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002A59 RID: 10841 RVA: 0x00117E98 File Offset: 0x00116098
	public void ivx()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A5A RID: 10842 RVA: 0x0014BD93 File Offset: 0x00149F93
	public void gel()
	{
		if (this.lcn)
		{
			return;
		}
		this.ekf();
		TownMng.kli.altar.GetComponent<AltarController>().yg();
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
	}

	// Token: 0x06002A5B RID: 10843 RVA: 0x0014C428 File Offset: 0x0014A628
	public void enw()
	{
		this.ekg();
		GameObject gameObject = TownMng.kli.czp(a.uor());
		if (gameObject != null)
		{
			this.lcl = int.Parse(gameObject.GetComponent<DecorateBar>().nrr);
		}
		else
		{
			this.lcl = 0;
		}
		if (TownMng.kli.nvo < (long)TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npb)
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = true;
		}
		if (TownMng.kli.buildings.Count >= TownMng.kli.altar.GetComponent<AltarController>().altarUnit.nox)
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = false;
		}
		else if (TownMng.kli.nvn < (long)int.Parse(kk.gfq(TownMng.kli.buildings.Count.ToString()).lxm))
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = true;
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.HeroJoin_Button.GetComponent<Image>().sprite = this.btn_visit_h_bless;
		}
		else
		{
			this.HeroJoin_Button.GetComponent<Image>().sprite = this.btn_visit_h;
		}
		if (TownMng.kli.heros.Count + TownMng.kli.eggs.Count >= TownMng.kli.czj() + this.lcl)
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = false;
		}
		else if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = true;
		}
		if (this.toggle_auto_boss != null)
		{
			if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level >= 2)
			{
				this.toggle_auto_boss_parent.SetActive(true);
				this.toggle_auto_boss.interactable = true;
				return;
			}
			this.toggle_auto_boss_parent.SetActive(false);
			if (MenuDataManager.kfu != null)
			{
				MenuDataManager.kfu.isAutoBoss = false;
			}
		}
	}

	// Token: 0x06002A5C RID: 10844 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void cxv()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002A5D RID: 10845 RVA: 0x00117E98 File Offset: 0x00116098
	public void fjp()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A5E RID: 10846 RVA: 0x0014C698 File Offset: 0x0014A898
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Start()
	{
		if (this.toggle_auto_boss != null)
		{
			this.toggle_auto_boss.onValueChanged.AddListener(new UnityAction<bool>(this.ekn));
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eko;
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnExitChanged += this.ekp;
		}
	}

	// Token: 0x06002A5F RID: 10847 RVA: 0x0014BED8 File Offset: 0x0014A0D8
	public void oav()
	{
		this.ekl();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A60 RID: 10848 RVA: 0x0014C708 File Offset: 0x0014A908
	public void kml()
	{
		if (this.toggle_auto_boss != null)
		{
			this.toggle_auto_boss.onValueChanged.AddListener(new UnityAction<bool>(this.ekn));
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eko;
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnExitChanged += this.ekp;
		}
	}

	// Token: 0x06002A61 RID: 10849 RVA: 0x0014C777 File Offset: 0x0014A977
	public void jco()
	{
		this.lcn = false;
		if (this.lcm != null)
		{
			base.StopCoroutine(this.lcm);
			this.lcm = null;
		}
		this.lco = 5018f;
	}

	// Token: 0x06002A62 RID: 10850 RVA: 0x00117E98 File Offset: 0x00116098
	public void cqk()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A63 RID: 10851 RVA: 0x0014BDCC File Offset: 0x00149FCC
	private IEnumerator brh()
	{
		yield return null;
		if (this.toggle_auto_boss_parent != null && this.toggle_auto_boss_parent.transform.childCount > 0)
		{
			Transform child = this.toggle_auto_boss_parent.transform.GetChild(0);
			if (child != null)
			{
				RectTransform component = child.GetComponent<RectTransform>();
				if (component != null)
				{
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate(component);
				}
			}
		}
		yield break;
	}

	// Token: 0x06002A64 RID: 10852 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void nev()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002A65 RID: 10853 RVA: 0x0014C7A8 File Offset: 0x0014A9A8
	public void ekk()
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			return;
		}
		if (!TownMng.kli.altar.GetComponent<AltarController>().xu())
		{
			return;
		}
		if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
		{
			return;
		}
		if (this.lcm != null)
		{
			base.StopCoroutine(this.lcm);
		}
		this.lcn = true;
		this.lco = Time.time;
		this.lcm = base.StartCoroutine(this.ekm());
	}

	// Token: 0x06002A66 RID: 10854 RVA: 0x0014BED8 File Offset: 0x0014A0D8
	public void epd()
	{
		this.ekl();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A67 RID: 10855 RVA: 0x00117E98 File Offset: 0x00116098
	public void bul()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A68 RID: 10856 RVA: 0x0014BD93 File Offset: 0x00149F93
	public void num()
	{
		if (this.lcn)
		{
			return;
		}
		this.ekf();
		TownMng.kli.altar.GetComponent<AltarController>().yg();
		UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
	}

	// Token: 0x06002A69 RID: 10857 RVA: 0x0014C838 File Offset: 0x0014AA38
	public void ogx()
	{
		if (this.toggle_auto_boss != null)
		{
			this.toggle_auto_boss.onValueChanged.AddListener(new UnityAction<bool>(this.ekn));
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eko;
			this.toggle_auto_boss.GetComponent<InfoMouseEvent>().OnExitChanged += this.ekp;
		}
	}

	// Token: 0x06002A6A RID: 10858 RVA: 0x0014BEF4 File Offset: 0x0014A0F4
	private IEnumerator iyj()
	{
		while (this.lcn)
		{
			if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
			{
				this.lcn = false;
				break;
			}
			if (!TownMng.kli.altar.GetComponent<AltarController>().xu())
			{
				this.lcn = false;
				break;
			}
			this.ekf();
			TownMng.kli.altar.GetComponent<AltarController>().yg();
			UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
			float num = ((Time.time - this.lco >= 5f) ? 0.1f : 0.3f);
			yield return new WaitForSeconds(num);
		}
		this.lcm = null;
		this.lco = 0f;
		yield break;
	}

	// Token: 0x06002A6B RID: 10859 RVA: 0x0014BED8 File Offset: 0x0014A0D8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		this.ekl();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A6C RID: 10860 RVA: 0x0014C0BC File Offset: 0x0014A2BC
	private void bhy(bool a)
	{
		if (MenuDataManager.kfu != null)
		{
			MenuDataManager.kfu.isAutoBoss = a;
		}
	}

	// Token: 0x06002A6D RID: 10861 RVA: 0x0014C8A8 File Offset: 0x0014AAA8
	public void ekd(AltarController a)
	{
		base.gameObject.SetActive(true);
		TownMng.kli.altar = a.gameObject;
		this.ekf();
		if (this.toggle_auto_boss != null && MenuDataManager.kfu != null && a.altarUnit.level >= 3)
		{
			this.toggle_auto_boss.isOn = MenuDataManager.kfu.isAutoBoss;
		}
		base.StartCoroutine(this.eke());
	}

	// Token: 0x06002A6F RID: 10863 RVA: 0x0014BEF4 File Offset: 0x0014A0F4
	private IEnumerator ekm()
	{
		while (this.lcn)
		{
			if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
			{
				this.lcn = false;
				break;
			}
			if (!TownMng.kli.altar.GetComponent<AltarController>().xu())
			{
				this.lcn = false;
				break;
			}
			this.ekf();
			TownMng.kli.altar.GetComponent<AltarController>().yg();
			UIController.oac.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
			float num = ((Time.time - this.lco >= 5f) ? 0.1f : 0.3f);
			yield return new WaitForSeconds(num);
		}
		this.lcm = null;
		this.lco = 0f;
		yield break;
	}

	// Token: 0x06002A70 RID: 10864 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void ekp()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002A71 RID: 10865 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A72 RID: 10866 RVA: 0x0014C924 File Offset: 0x0014AB24
	public void ekf()
	{
		this.ekg();
		GameObject gameObject = TownMng.kli.czp(a.fdl());
		if (gameObject != null)
		{
			this.lcl = int.Parse(gameObject.GetComponent<DecorateBar>().nrr);
		}
		else
		{
			this.lcl = 0;
		}
		if (TownMng.kli.nvo < (long)TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npb)
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = true;
		}
		if (TownMng.kli.buildings.Count >= TownMng.kli.altar.GetComponent<AltarController>().altarUnit.nox)
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = false;
		}
		else if (TownMng.kli.nvn < (long)int.Parse(kk.gfq(TownMng.kli.buildings.Count.ToString()).lxm))
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.HeroSettle_Button.GetComponent<Button>().interactable = true;
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.HeroJoin_Button.GetComponent<Image>().sprite = this.btn_visit_h_bless;
		}
		else
		{
			this.HeroJoin_Button.GetComponent<Image>().sprite = this.btn_visit_h;
		}
		if (TownMng.kli.heros.Count + TownMng.kli.eggs.Count >= TownMng.kli.czj() + this.lcl)
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = false;
		}
		else if (TownMng.kli.nvo < (long)TownMng.kli.cyn())
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = false;
		}
		else
		{
			this.HeroJoin_Button.GetComponent<Button>().interactable = true;
		}
		if (this.toggle_auto_boss != null)
		{
			if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level >= 2)
			{
				this.toggle_auto_boss_parent.SetActive(true);
				this.toggle_auto_boss.interactable = true;
				return;
			}
			this.toggle_auto_boss_parent.SetActive(false);
			if (MenuDataManager.kfu != null)
			{
				MenuDataManager.kfu.isAutoBoss = false;
			}
		}
	}

	// Token: 0x06002A73 RID: 10867 RVA: 0x0014CB93 File Offset: 0x0014AD93
	public void ekl()
	{
		this.lcn = false;
		if (this.lcm != null)
		{
			base.StopCoroutine(this.lcm);
			this.lcm = null;
		}
		this.lco = 0f;
	}

	// Token: 0x04000BE5 RID: 3045
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject LevelUp_Button;

	// Token: 0x04000BE6 RID: 3046
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject HeroSettle_Button;

	// Token: 0x04000BE7 RID: 3047
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject HeroJoin_Button;

	// Token: 0x04000BE8 RID: 3048
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite btn_visit_h;

	// Token: 0x04000BE9 RID: 3049
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite btn_visit_h_bless;

	// Token: 0x04000BEA RID: 3050
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggle_auto_boss;

	// Token: 0x04000BEB RID: 3051
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject toggle_auto_boss_parent;

	// Token: 0x04000BEC RID: 3052
	private int lcl;

	// Token: 0x04000BED RID: 3053
	private Coroutine lcm;

	// Token: 0x04000BEE RID: 3054
	private bool lcn;

	// Token: 0x04000BEF RID: 3055
	private float lco;

	// Token: 0x04000BF0 RID: 3056
	private const float lcp = 5f;

	// Token: 0x04000BF1 RID: 3057
	private const float lcq = 0.3f;

	// Token: 0x04000BF2 RID: 3058
	private const float lcr = 0.1f;
}
