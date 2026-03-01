using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200025B RID: 603
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UISceneTop : MonoBehaviour
{
	// Token: 0x060032EE RID: 13038 RVA: 0x0018CE9C File Offset: 0x0018B09C
	public void nxc()
	{
		this.Summon_Button.SetActive(true);
		if (TownMng.kli != null)
		{
			string text = ls.gys(TownMng.kli.nvm.ToString()).mgc;
			this.ffw(text);
		}
	}

	// Token: 0x060032EF RID: 13039 RVA: 0x0018CEE6 File Offset: 0x0018B0E6
	public IEnumerator nzy()
	{
		yield return null;
		this.fgd();
		yield break;
	}

	// Token: 0x060032F0 RID: 13040 RVA: 0x0018CEF8 File Offset: 0x0018B0F8
	public void ffx()
	{
		this.Summon_Button.SetActive(true);
		if (TownMng.kli != null)
		{
			string text = ls.gys(TownMng.kli.nvm.ToString()).mgc;
			this.ffw(text);
		}
	}

	// Token: 0x060032F1 RID: 13041 RVA: 0x0018CF44 File Offset: 0x0018B144
	private void ffr()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.wxi());
			return;
		}
		if (TownMng.kli.townBuffs == null || TownMng.kli.townBuffs.Count < 2)
		{
			string text = a.wxj();
			List<TownBuff> townBuffs = TownMng.kli.townBuffs;
			Debug.LogWarning(string.Format(text, (townBuffs != null) ? townBuffs.Count : 0));
			return;
		}
		if (UIController.oac == null)
		{
			Debug.LogError(a.wxk());
			return;
		}
		if (UIController.oac.pnTownBuffCard == null)
		{
			Debug.LogError(a.wxl());
			return;
		}
		PnTownBuffCard component = UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>();
		if (component == null)
		{
			Debug.LogError(a.wxm());
			return;
		}
		component.fbp(TownMng.kli.townBuffs[0], TownMng.kli.townBuffs[1], false);
	}

	// Token: 0x060032F2 RID: 13042 RVA: 0x0018CEE6 File Offset: 0x0018B0E6
	public IEnumerator ffq()
	{
		yield return null;
		this.fgd();
		yield break;
	}

	// Token: 0x060032F3 RID: 13043 RVA: 0x0018D034 File Offset: 0x0018B234
	private void nvr()
	{
		this.text_Clv.GetComponent<TextMeshProUGUI>().text = TownMng.kli.nvm.ToString();
		if (TownMng.kli.hot_cycle > 0)
		{
			this.text_Clv.GetComponent<TextMeshProUGUI>().text = TownMng.kli.hot_cycle.ToString() + a.wxn() + (TownMng.kli.nvm - -65).ToString();
		}
	}

	// Token: 0x060032F4 RID: 13044 RVA: 0x0018D0B0 File Offset: 0x0018B2B0
	private void jzx()
	{
		if (UIController.oac == null)
		{
			Debug.LogError(a.wxo());
			return;
		}
		if (UIController.oac.pnTownBuffCard == null)
		{
			Debug.LogError(a.wxp());
			return;
		}
		PnTownBuffCard component = UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>();
		if (component == null)
		{
			Debug.LogError(a.wxq());
			return;
		}
		component.ClosePanel();
	}

	// Token: 0x060032F5 RID: 13045 RVA: 0x0018D11C File Offset: 0x0018B31C
	private void kww()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.wxr());
			return;
		}
		if (TownMng.kli.townBuffs == null || TownMng.kli.townBuffs.Count < 2)
		{
			string text = a.wxs();
			List<TownBuff> townBuffs = TownMng.kli.townBuffs;
			Debug.LogWarning(string.Format(text, (townBuffs != null) ? townBuffs.Count : 0));
			return;
		}
		if (UIController.oac == null)
		{
			Debug.LogError(a.wxt());
			return;
		}
		if (UIController.oac.pnTownBuffCard == null)
		{
			Debug.LogError(a.wxu());
			return;
		}
		PnTownBuffCard component = UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>();
		if (component == null)
		{
			Debug.LogError(a.wxv());
			return;
		}
		component.fbp(TownMng.kli.townBuffs[0], TownMng.kli.townBuffs[1], false);
	}

	// Token: 0x060032F6 RID: 13046 RVA: 0x0018D20C File Offset: 0x0018B40C
	public void gze()
	{
		TownMng.kli.OnHotChanged += this.ffo;
		TownMng.kli.OnHotLevelChanged += this.ffp;
		if (this.current_townbuff != null)
		{
			InfoMouseEvent component = this.current_townbuff.GetComponent<InfoMouseEvent>();
			if (component != null)
			{
				component.OnEnterChanged += this.ffr;
				component.OnExitChanged += this.ffs;
			}
			else
			{
				Debug.LogError(a.wxw());
			}
		}
		else
		{
			Debug.LogError(a.wxx());
		}
		if (this.btn_goblin != null)
		{
			InfoMouseEvent component2 = this.btn_goblin.GetComponent<InfoMouseEvent>();
			if (component2 != null)
			{
				component2.OnEnterChanged += this.fft;
				component2.OnExitChanged += this.ffu;
				component2.OnPointerDownChanged += this.ffv;
			}
			else
			{
				Debug.LogError(a.wxy());
			}
		}
		else
		{
			Debug.LogError(a.wxz());
		}
		if (this.lky == null)
		{
			this.lky = base.gameObject.AddComponent<ChaosEndDataCollector>();
		}
	}

	// Token: 0x060032F7 RID: 13047 RVA: 0x0018D334 File Offset: 0x0018B534
	public void ffw(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogWarning(a.wya());
			return;
		}
		int num;
		if (!int.TryParse(a, out num))
		{
			Debug.LogWarning(a.wyb() + a);
			return;
		}
		Sprite sprite;
		Sprite sprite2;
		if (num >= 900 && num < 1000)
		{
			sprite = this.sprite_boss_small;
			sprite2 = this.sprite_boss_small_light;
		}
		else if (num >= 1000)
		{
			sprite = this.sprite_boss;
			sprite2 = this.sprite_boss_light;
		}
		else
		{
			sprite = this.sprite_boss;
			sprite2 = this.sprite_boss_light;
		}
		if (this.boss_button != null)
		{
			Image component = this.boss_button.GetComponent<Image>();
			if (component != null)
			{
				component.sprite = sprite;
			}
			else
			{
				Debug.LogWarning(a.wyc());
			}
		}
		else
		{
			Debug.LogWarning(a.wyd());
		}
		if (!(this.Summon_Button != null))
		{
			Debug.LogWarning(a.wyf());
			return;
		}
		Image component2 = this.Summon_Button.GetComponent<Image>();
		if (component2 != null)
		{
			component2.sprite = sprite2;
			return;
		}
		Debug.LogWarning(a.wye());
	}

	// Token: 0x060032F8 RID: 13048 RVA: 0x0018D43A File Offset: 0x0018B63A
	public void iyt()
	{
		TownMng.kli.boss_time_remain = 7917f;
		this.time_content.SetActive(false);
		this.hot_content.SetActive(true);
	}

	// Token: 0x060032F9 RID: 13049 RVA: 0x0018D464 File Offset: 0x0018B664
	private void fft()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.wyg());
			return;
		}
		if (TownMng.kli.goblinThief == null)
		{
			Debug.LogError(a.wyh());
			return;
		}
		Transform transform = TownMng.kli.goblinThief.transform.Find(a.kt());
		if (transform == null)
		{
			Debug.LogError(a.wyi());
			return;
		}
		if (FXController.ntt == null)
		{
			Debug.LogError(a.wyj());
			return;
		}
		if (FXController.ntt.fx_finger == null)
		{
			Debug.LogError(a.wyk());
			return;
		}
		this.lkz = FXController.ntt.chc(FXController.ntt.fx_finger, transform);
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.wyl());
			return;
		}
		this.btn_goblin.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component == null)
		{
			Debug.LogError(a.wym());
			return;
		}
		if (component.material == null)
		{
			Debug.LogError(a.wyn());
			return;
		}
		component.material.SetFloat(a.mr(), 1f);
	}

	// Token: 0x060032FA RID: 13050 RVA: 0x0018D5B0 File Offset: 0x0018B7B0
	private void ffo()
	{
		if (TownMng.kli.hot_cycle > 0)
		{
			this.text_Clv_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.ucb(), null);
		}
		else
		{
			this.text_Clv_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.ucc(), null);
		}
		this.hot_slider.GetComponent<Slider>().value = TownMng.kli.nvk / TownMng.kli.nvl;
	}

	// Token: 0x060032FB RID: 13051 RVA: 0x0018D63B File Offset: 0x0018B83B
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void BossSummon()
	{
		TownMng.kli.cys();
		this.ffy();
		this.ffz();
	}

	// Token: 0x060032FC RID: 13052 RVA: 0x0018D653 File Offset: 0x0018B853
	public void ffz()
	{
		this.time_content.SetActive(true);
		this.hot_content.SetActive(false);
	}

	// Token: 0x060032FD RID: 13053 RVA: 0x0018CEE6 File Offset: 0x0018B0E6
	public IEnumerator bza()
	{
		yield return null;
		this.fgd();
		yield break;
	}

	// Token: 0x060032FE RID: 13054 RVA: 0x0018D670 File Offset: 0x0018B870
	public void eh()
	{
		TownMng.kli.OnHotChanged += this.ffo;
		TownMng.kli.OnHotLevelChanged += this.ffp;
		if (this.current_townbuff != null)
		{
			InfoMouseEvent component = this.current_townbuff.GetComponent<InfoMouseEvent>();
			if (component != null)
			{
				component.OnEnterChanged += this.ffr;
				component.OnExitChanged += this.ffs;
			}
			else
			{
				Debug.LogError(a.wyo());
			}
		}
		else
		{
			Debug.LogError(a.wyp());
		}
		if (this.btn_goblin != null)
		{
			InfoMouseEvent component2 = this.btn_goblin.GetComponent<InfoMouseEvent>();
			if (component2 != null)
			{
				component2.OnEnterChanged += this.fft;
				component2.OnExitChanged += this.ffu;
				component2.OnPointerDownChanged += this.ffv;
			}
			else
			{
				Debug.LogError(a.wyq());
			}
		}
		else
		{
			Debug.LogError(a.wyr());
		}
		if (this.lky == null)
		{
			this.lky = base.gameObject.AddComponent<ChaosEndDataCollector>();
		}
	}

	// Token: 0x060032FF RID: 13055 RVA: 0x0018D63B File Offset: 0x0018B83B
	public void fhn()
	{
		TownMng.kli.cys();
		this.ffy();
		this.ffz();
	}

	// Token: 0x06003300 RID: 13056 RVA: 0x0018D798 File Offset: 0x0018B998
	private void ffn()
	{
		if (this.current_townbuff == null)
		{
			Debug.LogError(a.wys());
			return;
		}
		if (TownMng.kli != null && TownMng.kli.townBuffs != null && TownMng.kli.townBuffs.Count > 0)
		{
			this.current_townbuff.SetActive(true);
			return;
		}
		this.current_townbuff.SetActive(false);
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x0018D804 File Offset: 0x0018BA04
	private void nkn()
	{
		if (TownMng.kli.hot_cycle > 0)
		{
			this.text_Clv_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wyt(), null);
		}
		else
		{
			this.text_Clv_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wyu(), null);
		}
		this.hot_slider.GetComponent<Slider>().value = TownMng.kli.nvk / TownMng.kli.nvl;
	}

	// Token: 0x06003302 RID: 13058 RVA: 0x0018D88F File Offset: 0x0018BA8F
	public void cdk()
	{
		TownMng.kli.boss_time_remain = -1849f;
		this.time_content.SetActive(false);
		this.hot_content.SetActive(true);
	}

	// Token: 0x06003303 RID: 13059 RVA: 0x0018D8B8 File Offset: 0x0018BAB8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		this.fgc();
	}

	// Token: 0x06003305 RID: 13061 RVA: 0x0018D8C0 File Offset: 0x0018BAC0
	private void ffs()
	{
		if (UIController.oac == null)
		{
			Debug.LogError(a.wyv());
			return;
		}
		if (UIController.oac.pnTownBuffCard == null)
		{
			Debug.LogError(a.wyw());
			return;
		}
		PnTownBuffCard component = UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>();
		if (component == null)
		{
			Debug.LogError(a.wyx());
			return;
		}
		component.ClosePanel();
	}

	// Token: 0x06003306 RID: 13062 RVA: 0x0018D92C File Offset: 0x0018BB2C
	public void efh()
	{
		this.Summon_Button.SetActive(false);
	}

	// Token: 0x06003307 RID: 13063 RVA: 0x0018D93C File Offset: 0x0018BB3C
	private void iup()
	{
		if (TownMng.kli.hot_cycle > 0)
		{
			this.text_Clv_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wyy(), null);
		}
		else
		{
			this.text_Clv_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wyz(), null);
		}
		this.hot_slider.GetComponent<Slider>().value = TownMng.kli.nvk / TownMng.kli.nvl;
	}

	// Token: 0x06003308 RID: 13064 RVA: 0x0018D9C8 File Offset: 0x0018BBC8
	private void ffp()
	{
		this.text_Clv.GetComponent<TextMeshProUGUI>().text = TownMng.kli.nvm.ToString();
		if (TownMng.kli.hot_cycle > 0)
		{
			this.text_Clv.GetComponent<TextMeshProUGUI>().text = TownMng.kli.hot_cycle.ToString() + a.ucd() + (TownMng.kli.nvm - 292).ToString();
		}
	}

	// Token: 0x06003309 RID: 13065 RVA: 0x0018D63B File Offset: 0x0018B83B
	public void nic()
	{
		TownMng.kli.cys();
		this.ffy();
		this.ffz();
	}

	// Token: 0x0600330A RID: 13066 RVA: 0x0018DA48 File Offset: 0x0018BC48
	private void igx()
	{
		this.text_Clv.GetComponent<TextMeshProUGUI>().text = TownMng.kli.nvm.ToString();
		if (TownMng.kli.hot_cycle > 0)
		{
			this.text_Clv.GetComponent<TextMeshProUGUI>().text = TownMng.kli.hot_cycle.ToString() + a.wza() + (TownMng.kli.nvm - -46).ToString();
		}
	}

	// Token: 0x0600330B RID: 13067 RVA: 0x0018D63B File Offset: 0x0018B83B
	public void mxu()
	{
		TownMng.kli.cys();
		this.ffy();
		this.ffz();
	}

	// Token: 0x0600330C RID: 13068 RVA: 0x0018DAC4 File Offset: 0x0018BCC4
	private void lyv()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.wzb());
			return;
		}
		if (TownMng.kli.goblinThief == null)
		{
			Debug.LogError(a.wzc());
			return;
		}
		Transform transform = TownMng.kli.goblinThief.transform.Find(a.wzd());
		if (transform == null)
		{
			Debug.LogError(a.wze());
			return;
		}
		if (FXController.ntt == null)
		{
			Debug.LogError(a.wzf());
			return;
		}
		if (FXController.ntt.fx_finger == null)
		{
			Debug.LogError(a.wzg());
			return;
		}
		this.lkz = FXController.ntt.chc(FXController.ntt.fx_finger, transform);
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.wzh());
			return;
		}
		this.btn_goblin.transform.localScale = new Vector3(-534f, -5257f, -3346f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component == null)
		{
			Debug.LogError(a.wzi());
			return;
		}
		if (component.material == null)
		{
			Debug.LogError(a.wzj());
			return;
		}
		component.material.SetFloat(a.wzk(), 317f);
	}

	// Token: 0x0600330D RID: 13069 RVA: 0x0018DC10 File Offset: 0x0018BE10
	public void hjx()
	{
		TownMng.kli.OnHotChanged += this.ffo;
		TownMng.kli.OnHotLevelChanged += this.ffp;
		if (this.current_townbuff != null)
		{
			InfoMouseEvent component = this.current_townbuff.GetComponent<InfoMouseEvent>();
			if (component != null)
			{
				component.OnEnterChanged += this.ffr;
				component.OnExitChanged += this.ffs;
			}
			else
			{
				Debug.LogError(a.wzl());
			}
		}
		else
		{
			Debug.LogError(a.wzm());
		}
		if (this.btn_goblin != null)
		{
			InfoMouseEvent component2 = this.btn_goblin.GetComponent<InfoMouseEvent>();
			if (component2 != null)
			{
				component2.OnEnterChanged += this.fft;
				component2.OnExitChanged += this.ffu;
				component2.OnPointerDownChanged += this.ffv;
			}
			else
			{
				Debug.LogError(a.wzn());
			}
		}
		else
		{
			Debug.LogError(a.wzo());
		}
		if (this.lky == null)
		{
			this.lky = base.gameObject.AddComponent<ChaosEndDataCollector>();
		}
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x0018DD38 File Offset: 0x0018BF38
	public void jzh()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().SceneTop_anchor, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x0600330F RID: 13071 RVA: 0x0018DD90 File Offset: 0x0018BF90
	private void bzt()
	{
		if (this.current_townbuff == null)
		{
			Debug.LogError(a.wzp());
			return;
		}
		if (TownMng.kli != null && TownMng.kli.townBuffs != null && TownMng.kli.townBuffs.Count > 0)
		{
			this.current_townbuff.SetActive(true);
			return;
		}
		this.current_townbuff.SetActive(false);
	}

	// Token: 0x06003310 RID: 13072 RVA: 0x0018DDFC File Offset: 0x0018BFFC
	public void fgc()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().SceneTop_anchor, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06003311 RID: 13073 RVA: 0x0018D92C File Offset: 0x0018BB2C
	public void ffy()
	{
		this.Summon_Button.SetActive(false);
	}

	// Token: 0x06003312 RID: 13074 RVA: 0x0018DE54 File Offset: 0x0018C054
	private void jlu()
	{
		if (UIController.oac == null)
		{
			Debug.LogError(a.wzq());
			return;
		}
		if (UIController.oac.pnTownBuffCard == null)
		{
			Debug.LogError(a.wzr());
			return;
		}
		PnTownBuffCard component = UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>();
		if (component == null)
		{
			Debug.LogError(a.wzs());
			return;
		}
		component.ClosePanel();
	}

	// Token: 0x06003313 RID: 13075 RVA: 0x0018DEC0 File Offset: 0x0018C0C0
	private void cjo()
	{
		if (TownMng.kli.goblinThief != null)
		{
			MainController.kfg.sceneCamera.csf(TownMng.kli.goblinThief);
		}
	}

	// Token: 0x06003314 RID: 13076 RVA: 0x0018DEF0 File Offset: 0x0018C0F0
	private void ech()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.wzt());
			return;
		}
		if (TownMng.kli.goblinThief == null)
		{
			Debug.LogError(a.wzu());
			return;
		}
		Transform transform = TownMng.kli.goblinThief.transform.Find(a.wzv());
		if (transform == null)
		{
			Debug.LogError(a.wzw());
			return;
		}
		if (FXController.ntt == null)
		{
			Debug.LogError(a.wzx());
			return;
		}
		if (FXController.ntt.fx_finger == null)
		{
			Debug.LogError(a.wzy());
			return;
		}
		this.lkz = FXController.ntt.chc(FXController.ntt.fx_finger, transform);
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.wzz());
			return;
		}
		this.btn_goblin.transform.localScale = new Vector3(2218f, 3265f, -3574f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component == null)
		{
			Debug.LogError(a.xaa());
			return;
		}
		if (component.material == null)
		{
			Debug.LogError(a.xab());
			return;
		}
		component.material.SetFloat(a.xac(), -1750f);
	}

	// Token: 0x06003315 RID: 13077 RVA: 0x0018E03C File Offset: 0x0018C23C
	private void fya()
	{
		if (UIController.oac == null)
		{
			Debug.LogError(a.xad());
			return;
		}
		if (UIController.oac.pnTownBuffCard == null)
		{
			Debug.LogError(a.xae());
			return;
		}
		PnTownBuffCard component = UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>();
		if (component == null)
		{
			Debug.LogError(a.xaf());
			return;
		}
		component.ClosePanel();
	}

	// Token: 0x06003316 RID: 13078 RVA: 0x0018D92C File Offset: 0x0018BB2C
	public void eur()
	{
		this.Summon_Button.SetActive(false);
	}

	// Token: 0x06003317 RID: 13079 RVA: 0x0018E0A8 File Offset: 0x0018C2A8
	private void ilu()
	{
		if (UIController.oac == null)
		{
			Debug.LogError(a.xag());
			return;
		}
		if (UIController.oac.pnTownBuffCard == null)
		{
			Debug.LogError(a.xah());
			return;
		}
		PnTownBuffCard component = UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>();
		if (component == null)
		{
			Debug.LogError(a.xai());
			return;
		}
		component.ClosePanel();
	}

	// Token: 0x06003318 RID: 13080 RVA: 0x0018E114 File Offset: 0x0018C314
	public void fgb()
	{
		this.time_slider.GetComponent<Slider>().value = TownMng.kli.boss_time_remain / TownMng.kli.boss_time_max;
		if (TownMng.kli.boss_time_remain / TownMng.kli.boss_time_max < 0.3f)
		{
			if (!this.time_slider.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(a.xaj()))
			{
				this.time_slider.GetComponent<Animator>().Play(a.xaj(), 0);
				return;
			}
		}
		else if (!this.time_slider.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(a.xak()))
		{
			this.time_slider.GetComponent<Animator>().Play(a.xak(), 0);
		}
	}

	// Token: 0x06003319 RID: 13081 RVA: 0x0018E1D0 File Offset: 0x0018C3D0
	private void mjj()
	{
		if (this.lkz != null)
		{
			global::UnityEngine.Object.Destroy(this.lkz);
		}
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.xal());
			return;
		}
		this.btn_goblin.transform.localScale = new Vector3(-3360f, 1385f, 4898f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component == null)
		{
			Debug.LogError(a.xam());
			return;
		}
		if (component.material == null)
		{
			Debug.LogError(a.xan());
			return;
		}
		component.material.SetFloat(a.xao(), 1184f);
	}

	// Token: 0x0600331A RID: 13082 RVA: 0x0018E284 File Offset: 0x0018C484
	private void dgh()
	{
		if (this.lkz != null)
		{
			global::UnityEngine.Object.Destroy(this.lkz);
		}
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.xap());
			return;
		}
		this.btn_goblin.transform.localScale = new Vector3(3451f, -9218f, 4713f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component == null)
		{
			Debug.LogError(a.xaq());
			return;
		}
		if (component.material == null)
		{
			Debug.LogError(a.xar());
			return;
		}
		component.material.SetFloat(a.xas(), -2679f);
	}

	// Token: 0x0600331B RID: 13083 RVA: 0x0018DEC0 File Offset: 0x0018C0C0
	private void ist()
	{
		if (TownMng.kli.goblinThief != null)
		{
			MainController.kfg.sceneCamera.csf(TownMng.kli.goblinThief);
		}
	}

	// Token: 0x0600331C RID: 13084 RVA: 0x0018E338 File Offset: 0x0018C538
	public void fgd()
	{
		this.ffo();
		this.ffp();
		if (TownMng.kli != null)
		{
			string text = ls.gys(TownMng.kli.nvm.ToString()).mgc;
			this.ffw(text);
		}
	}

	// Token: 0x0600331D RID: 13085 RVA: 0x0018CEE6 File Offset: 0x0018B0E6
	public IEnumerator dj()
	{
		yield return null;
		this.fgd();
		yield break;
	}

	// Token: 0x0600331E RID: 13086 RVA: 0x0018E382 File Offset: 0x0018C582
	public void fvn()
	{
		TownMng.kli.boss_time_remain = 4284f;
		this.time_content.SetActive(false);
		this.hot_content.SetActive(true);
	}

	// Token: 0x0600331F RID: 13087 RVA: 0x0018E3AC File Offset: 0x0018C5AC
	public void imf(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogWarning(a.xat());
			return;
		}
		int num;
		if (!int.TryParse(a, out num))
		{
			Debug.LogWarning(a.xau() + a);
			return;
		}
		Sprite sprite;
		Sprite sprite2;
		if (num >= -73 && num < 24)
		{
			sprite = this.sprite_boss_small;
			sprite2 = this.sprite_boss_small_light;
		}
		else if (num >= -82)
		{
			sprite = this.sprite_boss;
			sprite2 = this.sprite_boss_light;
		}
		else
		{
			sprite = this.sprite_boss;
			sprite2 = this.sprite_boss_light;
		}
		if (this.boss_button != null)
		{
			Image component = this.boss_button.GetComponent<Image>();
			if (component != null)
			{
				component.sprite = sprite;
			}
			else
			{
				Debug.LogWarning(a.xav());
			}
		}
		else
		{
			Debug.LogWarning(a.xaw());
		}
		if (!(this.Summon_Button != null))
		{
			Debug.LogWarning(a.xay());
			return;
		}
		Image component2 = this.Summon_Button.GetComponent<Image>();
		if (component2 != null)
		{
			component2.sprite = sprite2;
			return;
		}
		Debug.LogWarning(a.xax());
	}

	// Token: 0x06003320 RID: 13088 RVA: 0x0018E4AC File Offset: 0x0018C6AC
	public void gk()
	{
		this.Summon_Button.SetActive(true);
		if (TownMng.kli != null)
		{
			string text = ls.gys(TownMng.kli.nvm.ToString()).mgc;
			this.ffw(text);
		}
	}

	// Token: 0x06003321 RID: 13089 RVA: 0x0018DEC0 File Offset: 0x0018C0C0
	private void jxu()
	{
		if (TownMng.kli.goblinThief != null)
		{
			MainController.kfg.sceneCamera.csf(TownMng.kli.goblinThief);
		}
	}

	// Token: 0x06003322 RID: 13090 RVA: 0x0018E4F8 File Offset: 0x0018C6F8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		TownMng.kli.OnHotChanged += this.ffo;
		TownMng.kli.OnHotLevelChanged += this.ffp;
		if (this.current_townbuff != null)
		{
			InfoMouseEvent component = this.current_townbuff.GetComponent<InfoMouseEvent>();
			if (component != null)
			{
				component.OnEnterChanged += this.ffr;
				component.OnExitChanged += this.ffs;
			}
			else
			{
				Debug.LogError(a.xaz());
			}
		}
		else
		{
			Debug.LogError(a.xba());
		}
		if (this.btn_goblin != null)
		{
			InfoMouseEvent component2 = this.btn_goblin.GetComponent<InfoMouseEvent>();
			if (component2 != null)
			{
				component2.OnEnterChanged += this.fft;
				component2.OnExitChanged += this.ffu;
				component2.OnPointerDownChanged += this.ffv;
			}
			else
			{
				Debug.LogError(a.xbb());
			}
		}
		else
		{
			Debug.LogError(a.xbc());
		}
		if (this.lky == null)
		{
			this.lky = base.gameObject.AddComponent<ChaosEndDataCollector>();
		}
	}

	// Token: 0x06003323 RID: 13091 RVA: 0x0018E620 File Offset: 0x0018C820
	private void cag()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.xbd());
			return;
		}
		if (TownMng.kli.goblinThief == null)
		{
			Debug.LogError(a.xbe());
			return;
		}
		Transform transform = TownMng.kli.goblinThief.transform.Find(a.xbf());
		if (transform == null)
		{
			Debug.LogError(a.xbg());
			return;
		}
		if (FXController.ntt == null)
		{
			Debug.LogError(a.xbh());
			return;
		}
		if (FXController.ntt.fx_finger == null)
		{
			Debug.LogError(a.xbi());
			return;
		}
		this.lkz = FXController.ntt.chc(FXController.ntt.fx_finger, transform);
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.xbj());
			return;
		}
		this.btn_goblin.transform.localScale = new Vector3(5254f, -2175f, -255f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component == null)
		{
			Debug.LogError(a.xbk());
			return;
		}
		if (component.material == null)
		{
			Debug.LogError(a.xbl());
			return;
		}
		component.material.SetFloat(a.xbm(), 6523f);
	}

	// Token: 0x06003324 RID: 13092 RVA: 0x0018DEC0 File Offset: 0x0018C0C0
	private void ffv()
	{
		if (TownMng.kli.goblinThief != null)
		{
			MainController.kfg.sceneCamera.csf(TownMng.kli.goblinThief);
		}
	}

	// Token: 0x06003325 RID: 13093 RVA: 0x0018D63B File Offset: 0x0018B83B
	public void gym()
	{
		TownMng.kli.cys();
		this.ffy();
		this.ffz();
	}

	// Token: 0x06003326 RID: 13094 RVA: 0x0018E76C File Offset: 0x0018C96C
	private void ffu()
	{
		if (this.lkz != null)
		{
			global::UnityEngine.Object.Destroy(this.lkz);
		}
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.xbn());
			return;
		}
		this.btn_goblin.transform.localScale = new Vector3(1f, 1f, 1f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component == null)
		{
			Debug.LogError(a.xbo());
			return;
		}
		if (component.material == null)
		{
			Debug.LogError(a.xbp());
			return;
		}
		component.material.SetFloat(a.mr(), 0f);
	}

	// Token: 0x06003327 RID: 13095 RVA: 0x0018E820 File Offset: 0x0018CA20
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.ffn();
		if (this.time_content.activeSelf)
		{
			this.fgb();
		}
		UISceneTop.lla += Time.deltaTime;
		if (UISceneTop.lla >= 0.1f)
		{
			this.ffo();
			UISceneTop.lla = 0f;
		}
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.xbq());
			return;
		}
		if (TownMng.kli != null && TownMng.kli.goblinThief != null)
		{
			this.btn_goblin.SetActive(true);
			return;
		}
		this.btn_goblin.SetActive(false);
		this.btn_goblin.transform.localScale = new Vector3(1f, 1f, 1f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component != null && component.material != null)
		{
			component.material.SetFloat(a.mr(), 0f);
		}
		if (this.lkz != null)
		{
			global::UnityEngine.Object.Destroy(this.lkz);
		}
	}

	// Token: 0x06003328 RID: 13096 RVA: 0x0018E938 File Offset: 0x0018CB38
	public void fga()
	{
		TownMng.kli.boss_time_remain = 0f;
		this.time_content.SetActive(false);
		this.hot_content.SetActive(true);
	}

	// Token: 0x06003329 RID: 13097 RVA: 0x0018E964 File Offset: 0x0018CB64
	public void ekr()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().SceneTop_anchor, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x0600332A RID: 13098 RVA: 0x0018DEC0 File Offset: 0x0018C0C0
	private void ocm()
	{
		if (TownMng.kli.goblinThief != null)
		{
			MainController.kfg.sceneCamera.csf(TownMng.kli.goblinThief);
		}
	}

	// Token: 0x0600332B RID: 13099 RVA: 0x0018D92C File Offset: 0x0018BB2C
	public void cyy()
	{
		this.Summon_Button.SetActive(false);
	}

	// Token: 0x0600332C RID: 13100 RVA: 0x0018E9B9 File Offset: 0x0018CBB9
	// Note: this type is marked as 'beforefieldinit'.
	static UISceneTop()
	{
		b.b();
		UISceneTop.lla = -1f;
	}

	// Token: 0x0600332D RID: 13101 RVA: 0x0018E9CC File Offset: 0x0018CBCC
	public void gus()
	{
		this.time_slider.GetComponent<Slider>().value = TownMng.kli.boss_time_remain / TownMng.kli.boss_time_max;
		if (TownMng.kli.boss_time_remain / TownMng.kli.boss_time_max < -2185f)
		{
			if (!this.time_slider.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(a.xbr()))
			{
				this.time_slider.GetComponent<Animator>().Play(a.xbs(), 0);
				return;
			}
		}
		else if (!this.time_slider.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(a.xbt()))
		{
			this.time_slider.GetComponent<Animator>().Play(a.xbu(), 0);
		}
	}

	// Token: 0x0600332E RID: 13102 RVA: 0x0018EA88 File Offset: 0x0018CC88
	private void lba()
	{
		if (this.current_townbuff == null)
		{
			Debug.LogError(a.xbv());
			return;
		}
		if (TownMng.kli != null && TownMng.kli.townBuffs != null && TownMng.kli.townBuffs.Count > 0)
		{
			this.current_townbuff.SetActive(true);
			return;
		}
		this.current_townbuff.SetActive(false);
	}

	// Token: 0x0600332F RID: 13103 RVA: 0x0018EAF4 File Offset: 0x0018CCF4
	private void nsq()
	{
		this.ffn();
		if (this.time_content.activeSelf)
		{
			this.fgb();
		}
		UISceneTop.lla += Time.deltaTime;
		if (UISceneTop.lla >= 3035f)
		{
			this.ffo();
			UISceneTop.lla = 8554f;
		}
		if (this.btn_goblin == null)
		{
			Debug.LogError(a.xbw());
			return;
		}
		if (TownMng.kli != null && TownMng.kli.goblinThief != null)
		{
			this.btn_goblin.SetActive(true);
			return;
		}
		this.btn_goblin.SetActive(false);
		this.btn_goblin.transform.localScale = new Vector3(-648f, 586f, 2977f);
		Image component = this.btn_goblin.GetComponent<Image>();
		if (component != null && component.material != null)
		{
			component.material.SetFloat(a.xbx(), 8926f);
		}
		if (this.lkz != null)
		{
			global::UnityEngine.Object.Destroy(this.lkz);
		}
	}

	// Token: 0x04000ED6 RID: 3798
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil AnimatorHelp;

	// Token: 0x04000ED7 RID: 3799
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hot_slider;

	// Token: 0x04000ED8 RID: 3800
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Summon_Button;

	// Token: 0x04000ED9 RID: 3801
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hot_content;

	// Token: 0x04000EDA RID: 3802
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject time_content;

	// Token: 0x04000EDB RID: 3803
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject time_slider;

	// Token: 0x04000EDC RID: 3804
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_Clv;

	// Token: 0x04000EDD RID: 3805
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_Clv_name;

	// Token: 0x04000EDE RID: 3806
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject current_townbuff;

	// Token: 0x04000EDF RID: 3807
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_goblin;

	// Token: 0x04000EE0 RID: 3808
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject boss_button;

	// Token: 0x04000EE1 RID: 3809
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_boss_small;

	// Token: 0x04000EE2 RID: 3810
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_boss;

	// Token: 0x04000EE3 RID: 3811
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_boss_small_light;

	// Token: 0x04000EE4 RID: 3812
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_boss_light;

	// Token: 0x04000EE5 RID: 3813
	private ChaosEndDataCollector lky;

	// Token: 0x04000EE6 RID: 3814
	private GameObject lkz;

	// Token: 0x04000EE7 RID: 3815
	private static float lla;
}
