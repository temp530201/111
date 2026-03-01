using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000217 RID: 535
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnDecorateDefault : MonoBehaviour
{
	// Token: 0x06002C3B RID: 11323 RVA: 0x0015E262 File Offset: 0x0015C462
	public void hdj(bool a)
	{
		if (a)
		{
			this.building.GetComponent<DecorateBigBackpack>().bvm();
			return;
		}
		this.building.GetComponent<DecorateBigBackpack>().bvn();
	}

	// Token: 0x06002C3C RID: 11324 RVA: 0x0015E288 File Offset: 0x0015C488
	public void eon()
	{
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eod(this.building.GetComponent<DecorateController>()).OnBuild();
		UIController.oac.fdj();
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x0015E2B8 File Offset: 0x0015C4B8
	public void bma()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.building.GetComponent<DecorateController>().data, this.btn_info.transform);
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x0015E2B8 File Offset: 0x0015C4B8
	public void eos()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.building.GetComponent<DecorateController>().data, this.btn_info.transform);
	}

	// Token: 0x06002C3F RID: 11327 RVA: 0x0015E2E9 File Offset: 0x0015C4E9
	private IEnumerator epe(float a)
	{
		yield return new WaitForSeconds(a);
		base.gameObject.SetActive(false);
		this.lei = null;
		yield break;
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x0012EDB0 File Offset: 0x0012CFB0
	public void eot()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x0015E300 File Offset: 0x0015C500
	public void iwy(DecorateController a)
	{
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.Replace_Button.SetActive(true);
		this.Recycle_Button.SetActive(true);
		base.gameObject.SetActive(true);
		if (a.data.id == 55)
		{
			this.img_goblin.SetActive(true);
			this.coin_slider.SetActive(true);
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (a is DecorateBar)
		{
			this.Resident_ScrollVeiw.SetActive(true);
			this.epc();
		}
		else
		{
			this.Resident_ScrollVeiw.SetActive(false);
		}
		if (a is DecorateMagicTower || a is DecorateSlimePaotai || a is DecorateField || a is DecorateTownBuff)
		{
			if (a.data.cd_current > 5887f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(true);
				this.lel = Mathf.FloorToInt(a.data.cd_current / 294f);
				this.lem = Mathf.FloorToInt(a.data.cd_current % 9494f);
				this.timer_text.text = string.Format(a.viu(), this.lel, this.lem);
			}
			else
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
		else
		{
			this.timer_text.transform.parent.gameObject.SetActive(false);
		}
		if (a is DecorateBigBackpack)
		{
			if (TownMng.kli.czp(a.viv()) != null)
			{
				this.egg_join.SetActive(true);
				this.toggle_egg_join.isOn = a.GetComponent<DecorateBigBackpack>().nrw;
				this.egg_hint.SetActive(false);
			}
			else
			{
				this.egg_join.SetActive(false);
				this.egg_hint.SetActive(true);
			}
		}
		else
		{
			this.egg_join.SetActive(false);
			this.egg_hint.SetActive(false);
		}
		this.epf();
		this.isOpen = true;
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void eor()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C43 RID: 11331 RVA: 0x0015E530 File Offset: 0x0015C730
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		this.img_goblin_sprite = Resources.Load<Sprite>(a.viw());
		this.img_goblin_sprite_gray = Resources.Load<Sprite>(a.vix());
		this.btn_info.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eos;
		this.btn_info.GetComponent<InfoMouseEvent>().OnExitChanged += this.eot;
		this.toggle_egg_join.onValueChanged.AddListener(new UnityAction<bool>(this.eop));
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eoq;
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnExitChanged += this.eor;
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x0015E2B8 File Offset: 0x0015C4B8
	public void bwr()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.building.GetComponent<DecorateController>().data, this.btn_info.transform);
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x0015E5EC File Offset: 0x0015C7EC
	public void epd(BuildingController a, float b = 0f)
	{
		if (this.isOpen)
		{
			if (this.lei != null)
			{
				base.StopCoroutine(this.lei);
			}
			return;
		}
		this.building = a.gameObject;
		base.gameObject.SetActive(true);
		this.LevelUp_Button.SetActive(false);
		this.Replace_Button.SetActive(false);
		this.epf();
		if (this.lei != null)
		{
			base.StopCoroutine(this.lei);
		}
		if (b > 0f && base.gameObject.activeInHierarchy)
		{
			this.lei = base.StartCoroutine(this.epe(b));
		}
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x0015E688 File Offset: 0x0015C888
	public void eov()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
		this.LevelUp_Button.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002C47 RID: 11335 RVA: 0x0015E6C4 File Offset: 0x0015C8C4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.LevelUp_Button.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eom));
		this.Replace_Button.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eon));
		this.Recycle_Button.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eoo));
		this.LevelUp_Button.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eou;
		this.LevelUp_Button.GetComponent<InfoMouseEvent>().OnExitChanged += this.eov;
		this.Replace_Button.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eow;
		this.Replace_Button.GetComponent<InfoMouseEvent>().OnExitChanged += this.eox;
		this.Recycle_Button.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eoy;
		this.Recycle_Button.GetComponent<InfoMouseEvent>().OnExitChanged += this.eoz;
	}

	// Token: 0x06002C48 RID: 11336 RVA: 0x0015E7DC File Offset: 0x0015C9DC
	public void djg()
	{
		if (this.building == null)
		{
			return;
		}
		this.epg();
		if (this.building.GetComponent<DecorateController>().data.id == -67)
		{
			this.img_goblin.SetActive(true);
			if (this.building.GetComponent<DecorateTaxStation>().theif != null)
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
				this.coin_slider.SetActive(true);
				this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
			}
			else
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
				this.coin_slider.GetComponent<Slider>().value = -8605f;
				this.coin_slider.SetActive(false);
			}
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (TownMng.kli.nvo < (long)int.Parse(this.building.GetComponent<DecorateController>().data.clx(this.building.GetComponent<DecorateController>().data.lv)) || this.building.GetComponent<DecorateController>().data.lv >= int.Parse(this.building.GetComponent<DecorateController>().data.clt()) || !TownMng.kli.dbh(this.building.GetComponent<DecorateController>().data.cly(this.building.GetComponent<DecorateController>().data.lv)))
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002C49 RID: 11337 RVA: 0x0015E9C0 File Offset: 0x0015CBC0
	public void gkp()
	{
		if (this.building != null)
		{
			this.epg();
			if (this.building.GetComponent<DecorateController>().data.id == -95)
			{
				this.img_goblin.SetActive(true);
				if (this.building.GetComponent<DecorateTaxStation>().theif != null)
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
					this.coin_slider.SetActive(true);
					this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
				}
				else
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
					this.coin_slider.GetComponent<Slider>().value = 348f;
					this.coin_slider.SetActive(false);
				}
			}
			else
			{
				this.img_goblin.SetActive(false);
				this.coin_slider.SetActive(false);
			}
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		if (this.building != null && (this.building.GetComponent<DecorateController>() is DecorateMagicTower || this.building.GetComponent<DecorateController>() is DecorateSlimePaotai || this.building.GetComponent<DecorateController>() is DecorateField || this.building.GetComponent<DecorateController>() is DecorateTownBuff))
		{
			this.lel = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current / 1071f);
			this.lem = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current % -3669f);
			this.timer_text.text = string.Format(a.viy(), this.lel, this.lem);
			if (this.building.GetComponent<DecorateController>().data.cd_current <= 4144f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06002C4A RID: 11338 RVA: 0x0015E688 File Offset: 0x0015C888
	public void bcc()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
		this.LevelUp_Button.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002C4B RID: 11339 RVA: 0x0015EC1C File Offset: 0x0015CE1C
	public void fqe()
	{
		if (this.building == null)
		{
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.viz()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x0015E2E9 File Offset: 0x0015C4E9
	private IEnumerator och(float a)
	{
		yield return new WaitForSeconds(a);
		base.gameObject.SetActive(false);
		this.lei = null;
		yield break;
	}

	// Token: 0x06002C4D RID: 11341 RVA: 0x0015EC84 File Offset: 0x0015CE84
	public void epg()
	{
		if (this.building == null)
		{
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002C4E RID: 11342 RVA: 0x0015E262 File Offset: 0x0015C462
	public void brd(bool a)
	{
		if (a)
		{
			this.building.GetComponent<DecorateBigBackpack>().bvm();
			return;
		}
		this.building.GetComponent<DecorateBigBackpack>().bvn();
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x0015ECEC File Offset: 0x0015CEEC
	public void fqp(DecorateController a)
	{
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.Replace_Button.SetActive(true);
		this.Recycle_Button.SetActive(true);
		base.gameObject.SetActive(true);
		if (a.data.id == 26)
		{
			this.img_goblin.SetActive(true);
			this.coin_slider.SetActive(true);
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (a is DecorateBar)
		{
			this.Resident_ScrollVeiw.SetActive(true);
			this.epc();
		}
		else
		{
			this.Resident_ScrollVeiw.SetActive(false);
		}
		if (a is DecorateMagicTower || a is DecorateSlimePaotai || a is DecorateField || a is DecorateTownBuff)
		{
			if (a.data.cd_current > -3496f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(true);
				this.lel = Mathf.FloorToInt(a.data.cd_current / 9612f);
				this.lem = Mathf.FloorToInt(a.data.cd_current % 4614f);
				this.timer_text.text = string.Format(a.vja(), this.lel, this.lem);
			}
			else
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
		else
		{
			this.timer_text.transform.parent.gameObject.SetActive(false);
		}
		if (a is DecorateBigBackpack)
		{
			if (TownMng.kli.czp(a.vjb()) != null)
			{
				this.egg_join.SetActive(true);
				this.toggle_egg_join.isOn = a.GetComponent<DecorateBigBackpack>().nrw;
				this.egg_hint.SetActive(false);
			}
			else
			{
				this.egg_join.SetActive(false);
				this.egg_hint.SetActive(true);
			}
		}
		else
		{
			this.egg_join.SetActive(false);
			this.egg_hint.SetActive(false);
		}
		this.epf();
		this.isOpen = true;
	}

	// Token: 0x06002C50 RID: 11344 RVA: 0x0015EF1C File Offset: 0x0015D11C
	public void epf()
	{
		if (this.building == null)
		{
			return;
		}
		this.epg();
		if (this.building.GetComponent<DecorateController>().data.id == 20012)
		{
			this.img_goblin.SetActive(true);
			if (this.building.GetComponent<DecorateTaxStation>().theif != null)
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
				this.coin_slider.SetActive(true);
				this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
			}
			else
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
				this.coin_slider.GetComponent<Slider>().value = 0f;
				this.coin_slider.SetActive(false);
			}
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (TownMng.kli.nvo < (long)int.Parse(this.building.GetComponent<DecorateController>().data.clx(this.building.GetComponent<DecorateController>().data.lv)) || this.building.GetComponent<DecorateController>().data.lv >= int.Parse(this.building.GetComponent<DecorateController>().data.clt()) || !TownMng.kli.dbh(this.building.GetComponent<DecorateController>().data.cly(this.building.GetComponent<DecorateController>().data.lv)))
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002C51 RID: 11345 RVA: 0x0015F100 File Offset: 0x0015D300
	public void kgr()
	{
		base.gameObject.SetActive(false);
		this.LevelUp_Button.SetActive(false);
		this.isOpen = false;
	}

	// Token: 0x06002C52 RID: 11346 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void ihe()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C53 RID: 11347 RVA: 0x0015F124 File Offset: 0x0015D324
	public void eow()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tky(), null), a.s(), this.Replace_Button.transform.position);
	}

	// Token: 0x06002C54 RID: 11348 RVA: 0x0015F174 File Offset: 0x0015D374
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		if (this.building != null)
		{
			this.epg();
			if (this.building.GetComponent<DecorateController>().data.id == 20012)
			{
				this.img_goblin.SetActive(true);
				if (this.building.GetComponent<DecorateTaxStation>().theif != null)
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
					this.coin_slider.SetActive(true);
					this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
				}
				else
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
					this.coin_slider.GetComponent<Slider>().value = 0f;
					this.coin_slider.SetActive(false);
				}
			}
			else
			{
				this.img_goblin.SetActive(false);
				this.coin_slider.SetActive(false);
			}
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		if (this.building != null && (this.building.GetComponent<DecorateController>() is DecorateMagicTower || this.building.GetComponent<DecorateController>() is DecorateSlimePaotai || this.building.GetComponent<DecorateController>() is DecorateField || this.building.GetComponent<DecorateController>() is DecorateTownBuff))
		{
			this.lel = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current / 60f);
			this.lem = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current % 60f);
			this.timer_text.text = string.Format(a.vjc(), this.lel, this.lem);
			if (this.building.GetComponent<DecorateController>().data.cd_current <= 0f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06002C55 RID: 11349 RVA: 0x0015F3D0 File Offset: 0x0015D5D0
	public void eph(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController == null)
		{
			return;
		}
		this.lej = true;
		this.lek = a;
		a.bnb();
		a.bnf(true);
		playerController.cmi(a);
		playerController.GrabGobj = a.gameObject;
	}

	// Token: 0x06002C56 RID: 11350 RVA: 0x0015F42A File Offset: 0x0015D62A
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.lej && this.lek != null && Input.GetMouseButtonUp(0))
		{
			this.epi();
		}
	}

	// Token: 0x06002C57 RID: 11351 RVA: 0x0015F450 File Offset: 0x0015D650
	public void eou()
	{
		if (this.building.GetComponent<DecorateController>().data.lv >= int.Parse(this.building.GetComponent<DecorateController>().data.clt()))
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgp(), null), a.s(), this.LevelUp_Button.transform.position);
			return;
		}
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().eqq(this.building.GetComponent<DecorateController>().data, this.LevelUp_Button.transform);
	}

	// Token: 0x06002C58 RID: 11352 RVA: 0x0015F500 File Offset: 0x0015D700
	public void mkr()
	{
		if (this.building == null)
		{
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.vjd()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002C59 RID: 11353 RVA: 0x0015F568 File Offset: 0x0015D768
	public void mvz()
	{
		if (this.building == null)
		{
			return;
		}
		DecorateBar component = this.building.GetComponent<DecorateBar>();
		if (component == null)
		{
			return;
		}
		int num;
		if (!int.TryParse(component.nrr, out num))
		{
			Debug.LogError(a.vje() + component.nrr);
			return;
		}
		List<string> list = component.nrs;
		if (this.residents_frame.Count > 0)
		{
			int num2 = 0;
			while (num2 < num && num2 < this.residents_frame.Count)
			{
				if (this.residents_frame[num2] != null)
				{
					string text = ((num2 < list.Count) ? list[num2] : null);
					this.epb(this.residents_frame[num2], text);
				}
				num2++;
			}
			for (int i = this.residents_frame.Count; i < num; i++)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
				this.residents_frame.Add(gameObject);
				string text2 = ((i < list.Count) ? list[i] : null);
				this.epb(gameObject, text2);
			}
			for (int j = this.residents_frame.Count - 1; j >= num; j--)
			{
				if (this.residents_frame[j] != null)
				{
					global::UnityEngine.Object.Destroy(this.residents_frame[j]);
				}
				this.residents_frame.RemoveAt(j);
			}
			return;
		}
		for (int k = 0; k < num; k++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
			this.residents_frame.Add(gameObject2);
			string text3 = ((k < list.Count) ? list[k] : null);
			this.epb(gameObject2, text3);
		}
	}

	// Token: 0x06002C5A RID: 11354 RVA: 0x0015E288 File Offset: 0x0015C488
	public void nak()
	{
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eod(this.building.GetComponent<DecorateController>()).OnBuild();
		UIController.oac.fdj();
	}

	// Token: 0x06002C5B RID: 11355 RVA: 0x0015F42A File Offset: 0x0015D62A
	private void ccv()
	{
		if (this.lej && this.lek != null && Input.GetMouseButtonUp(0))
		{
			this.epi();
		}
	}

	// Token: 0x06002C5C RID: 11356 RVA: 0x0015F738 File Offset: 0x0015D938
	public void gti()
	{
		if (this.building == null)
		{
			return;
		}
		this.epg();
		if (this.building.GetComponent<DecorateController>().data.id == 98)
		{
			this.img_goblin.SetActive(true);
			if (this.building.GetComponent<DecorateTaxStation>().theif != null)
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
				this.coin_slider.SetActive(true);
				this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
			}
			else
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
				this.coin_slider.GetComponent<Slider>().value = 5553f;
				this.coin_slider.SetActive(false);
			}
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (TownMng.kli.nvo < (long)int.Parse(this.building.GetComponent<DecorateController>().data.clx(this.building.GetComponent<DecorateController>().data.lv)) || this.building.GetComponent<DecorateController>().data.lv >= int.Parse(this.building.GetComponent<DecorateController>().data.clt()) || !TownMng.kli.dbh(this.building.GetComponent<DecorateController>().data.cly(this.building.GetComponent<DecorateController>().data.lv)))
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002C5D RID: 11357 RVA: 0x0015F91C File Offset: 0x0015DB1C
	public void otz()
	{
		if (this.building != null)
		{
			this.epg();
			if (this.building.GetComponent<DecorateController>().data.id == 84)
			{
				this.img_goblin.SetActive(true);
				if (this.building.GetComponent<DecorateTaxStation>().theif != null)
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
					this.coin_slider.SetActive(true);
					this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
				}
				else
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
					this.coin_slider.GetComponent<Slider>().value = 7518f;
					this.coin_slider.SetActive(false);
				}
			}
			else
			{
				this.img_goblin.SetActive(false);
				this.coin_slider.SetActive(false);
			}
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		if (this.building != null && (this.building.GetComponent<DecorateController>() is DecorateMagicTower || this.building.GetComponent<DecorateController>() is DecorateSlimePaotai || this.building.GetComponent<DecorateController>() is DecorateField || this.building.GetComponent<DecorateController>() is DecorateTownBuff))
		{
			this.lel = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current / 9610f);
			this.lem = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current % 6438f);
			this.timer_text.text = string.Format(a.vjf(), this.lel, this.lem);
			if (this.building.GetComponent<DecorateController>().data.cd_current <= -1809f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06002C5E RID: 11358 RVA: 0x0015FB78 File Offset: 0x0015DD78
	public void iqn()
	{
		this.img_goblin_sprite = Resources.Load<Sprite>(a.vjg());
		this.img_goblin_sprite_gray = Resources.Load<Sprite>(a.vjh());
		this.btn_info.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eos;
		this.btn_info.GetComponent<InfoMouseEvent>().OnExitChanged += this.eot;
		this.toggle_egg_join.onValueChanged.AddListener(new UnityAction<bool>(this.eop));
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eoq;
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnExitChanged += this.eor;
	}

	// Token: 0x06002C5F RID: 11359 RVA: 0x0015FC34 File Offset: 0x0015DE34
	public void ikk(DecorateController a)
	{
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.Replace_Button.SetActive(true);
		this.Recycle_Button.SetActive(true);
		base.gameObject.SetActive(true);
		if (a.data.id == 41)
		{
			this.img_goblin.SetActive(true);
			this.coin_slider.SetActive(true);
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (a is DecorateBar)
		{
			this.Resident_ScrollVeiw.SetActive(true);
			this.epc();
		}
		else
		{
			this.Resident_ScrollVeiw.SetActive(false);
		}
		if (a is DecorateMagicTower || a is DecorateSlimePaotai || a is DecorateField || a is DecorateTownBuff)
		{
			if (a.data.cd_current > 338f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(true);
				this.lel = Mathf.FloorToInt(a.data.cd_current / -90f);
				this.lem = Mathf.FloorToInt(a.data.cd_current % 7277f);
				this.timer_text.text = string.Format(a.vji(), this.lel, this.lem);
			}
			else
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
		else
		{
			this.timer_text.transform.parent.gameObject.SetActive(false);
		}
		if (a is DecorateBigBackpack)
		{
			if (TownMng.kli.czp(a.vjj()) != null)
			{
				this.egg_join.SetActive(true);
				this.toggle_egg_join.isOn = a.GetComponent<DecorateBigBackpack>().nrw;
				this.egg_hint.SetActive(false);
			}
			else
			{
				this.egg_join.SetActive(false);
				this.egg_hint.SetActive(true);
			}
		}
		else
		{
			this.egg_join.SetActive(false);
			this.egg_hint.SetActive(false);
		}
		this.epf();
		this.isOpen = true;
	}

	// Token: 0x06002C60 RID: 11360 RVA: 0x0015FE64 File Offset: 0x0015E064
	public void jfx()
	{
		if (this.building.GetComponent<DecorateController>() is DecorateBar && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vjk(), null), a.vjl(), null, -5913f);
			return;
		}
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eod(this.building.GetComponent<DecorateController>()).eec();
		UIController.oac.fdj();
	}

	// Token: 0x06002C61 RID: 11361 RVA: 0x0015FEF4 File Offset: 0x0015E0F4
	public void eoq()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.vjm(), null), a.s(), this.img_egg_hint.transform.position);
	}

	// Token: 0x06002C62 RID: 11362 RVA: 0x0015E2B8 File Offset: 0x0015C4B8
	public void ljt()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.building.GetComponent<DecorateController>().data, this.btn_info.transform);
	}

	// Token: 0x06002C63 RID: 11363 RVA: 0x0015FF44 File Offset: 0x0015E144
	public void giy()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.vjn(), null), a.vjo(), this.img_egg_hint.transform.position);
	}

	// Token: 0x06002C64 RID: 11364 RVA: 0x0015FF94 File Offset: 0x0015E194
	private void epb(GameObject a, string b)
	{
		if (a == null)
		{
			return;
		}
		BtnPortraitBar component = a.GetComponent<BtnPortraitBar>();
		if (component == null)
		{
			return;
		}
		component.pnDecorateDefault = base.gameObject;
		if (!string.IsNullOrEmpty(b))
		{
			HeroManager heroManager = TownMng.kli.czk(b);
			if (heroManager != null && heroManager.heroUnit != null)
			{
				component.img.GetComponent<Image>().sprite = Resources.Load<Sprite>(heroManager.heroUnit.portrait_img_path);
				if (component.quality_frame != null)
				{
					component.quality_frame.GetComponent<Image>().color = gm.dxw(heroManager.heroUnit.quality);
				}
				component.target = heroManager.gameObject;
				if (component.lv != null)
				{
					component.lv.GetComponent<TextMeshProUGUI>().text = heroManager.heroUnit.level.ToString();
				}
			}
			else
			{
				component.img.GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ubx());
				component.target = null;
				if (component.quality_frame != null)
				{
					component.quality_frame.GetComponent<Image>().color = gm.kup;
				}
			}
		}
		else
		{
			component.img.GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ubx());
			component.target = null;
			if (component.quality_frame != null)
			{
				component.quality_frame.GetComponent<Image>().color = gm.kup;
			}
		}
		a.SetActive(true);
	}

	// Token: 0x06002C65 RID: 11365 RVA: 0x00160118 File Offset: 0x0015E318
	public void hmx(DecorateController a)
	{
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.Replace_Button.SetActive(true);
		this.Recycle_Button.SetActive(true);
		base.gameObject.SetActive(true);
		if (a.data.id == 78)
		{
			this.img_goblin.SetActive(true);
			this.coin_slider.SetActive(true);
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (a is DecorateBar)
		{
			this.Resident_ScrollVeiw.SetActive(true);
			this.epc();
		}
		else
		{
			this.Resident_ScrollVeiw.SetActive(false);
		}
		if (a is DecorateMagicTower || a is DecorateSlimePaotai || a is DecorateField || a is DecorateTownBuff)
		{
			if (a.data.cd_current > -3104f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(true);
				this.lel = Mathf.FloorToInt(a.data.cd_current / -4961f);
				this.lem = Mathf.FloorToInt(a.data.cd_current % 537f);
				this.timer_text.text = string.Format(a.vjp(), this.lel, this.lem);
			}
			else
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
		else
		{
			this.timer_text.transform.parent.gameObject.SetActive(false);
		}
		if (a is DecorateBigBackpack)
		{
			if (TownMng.kli.czp(a.vjq()) != null)
			{
				this.egg_join.SetActive(true);
				this.toggle_egg_join.isOn = a.GetComponent<DecorateBigBackpack>().nrw;
				this.egg_hint.SetActive(false);
			}
			else
			{
				this.egg_join.SetActive(false);
				this.egg_hint.SetActive(true);
			}
		}
		else
		{
			this.egg_join.SetActive(false);
			this.egg_hint.SetActive(false);
		}
		this.epf();
		this.isOpen = true;
	}

	// Token: 0x06002C66 RID: 11366 RVA: 0x00160348 File Offset: 0x0015E548
	public void bqp()
	{
		this.img_goblin_sprite = Resources.Load<Sprite>(a.vjr());
		this.img_goblin_sprite_gray = Resources.Load<Sprite>(a.vjs());
		this.btn_info.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eos;
		this.btn_info.GetComponent<InfoMouseEvent>().OnExitChanged += this.eot;
		this.toggle_egg_join.onValueChanged.AddListener(new UnityAction<bool>(this.eop));
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eoq;
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnExitChanged += this.eor;
	}

	// Token: 0x06002C67 RID: 11367 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void dp()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C68 RID: 11368 RVA: 0x00160404 File Offset: 0x0015E604
	public void bjc()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.vjt(), null), a.vju(), this.img_egg_hint.transform.position);
	}

	// Token: 0x06002C69 RID: 11369 RVA: 0x0015F100 File Offset: 0x0015D300
	public void zc()
	{
		base.gameObject.SetActive(false);
		this.LevelUp_Button.SetActive(false);
		this.isOpen = false;
	}

	// Token: 0x06002C6A RID: 11370 RVA: 0x00160454 File Offset: 0x0015E654
	public void jpg(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController == null)
		{
			return;
		}
		this.lej = true;
		this.lek = a;
		a.bnb();
		a.bnf(true);
		playerController.cmi(a);
		playerController.GrabGobj = a.gameObject;
	}

	// Token: 0x06002C6B RID: 11371 RVA: 0x001604B0 File Offset: 0x0015E6B0
	public void eoo()
	{
		if (this.building.GetComponent<DecorateController>() is DecorateBar && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tjy(), null), a.es(), null, 0f);
			return;
		}
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eod(this.building.GetComponent<DecorateController>()).eec();
		UIController.oac.fdj();
	}

	// Token: 0x06002C6C RID: 11372 RVA: 0x0015E2E9 File Offset: 0x0015C4E9
	private IEnumerator juc(float a)
	{
		yield return new WaitForSeconds(a);
		base.gameObject.SetActive(false);
		this.lei = null;
		yield break;
	}

	// Token: 0x06002C6D RID: 11373 RVA: 0x0015E688 File Offset: 0x0015C888
	public void nzf()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
		this.LevelUp_Button.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002C6E RID: 11374 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void eoz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C6F RID: 11375 RVA: 0x0015E262 File Offset: 0x0015C462
	public void eop(bool a)
	{
		if (a)
		{
			this.building.GetComponent<DecorateBigBackpack>().bvm();
			return;
		}
		this.building.GetComponent<DecorateBigBackpack>().bvn();
	}

	// Token: 0x06002C70 RID: 11376 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void ctd()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C71 RID: 11377 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void bzw()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C72 RID: 11378 RVA: 0x00160540 File Offset: 0x0015E740
	private void epi()
	{
		if (!this.lej || this.lek == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController != null && (playerController.mouseDownHero == this.lek.gameObject || playerController.GrabGobj == this.lek.gameObject))
		{
			playerController.cmj();
		}
		if (this.lek.heroUnit != null && !this.lek.heroUnit.isInBar)
		{
			this.epc();
		}
		this.lej = false;
		this.lek = null;
	}

	// Token: 0x06002C73 RID: 11379 RVA: 0x001605E4 File Offset: 0x0015E7E4
	public void blh()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.vjv(), null), a.vjw(), this.img_egg_hint.transform.position);
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x00160634 File Offset: 0x0015E834
	public void oqd()
	{
		if (this.building == null)
		{
			return;
		}
		this.epg();
		if (this.building.GetComponent<DecorateController>().data.id == -73)
		{
			this.img_goblin.SetActive(true);
			if (this.building.GetComponent<DecorateTaxStation>().theif != null)
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
				this.coin_slider.SetActive(true);
				this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
			}
			else
			{
				this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
				this.coin_slider.GetComponent<Slider>().value = -9309f;
				this.coin_slider.SetActive(false);
			}
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (TownMng.kli.nvo < (long)int.Parse(this.building.GetComponent<DecorateController>().data.clx(this.building.GetComponent<DecorateController>().data.lv)) || this.building.GetComponent<DecorateController>().data.lv >= int.Parse(this.building.GetComponent<DecorateController>().data.clt()) || !TownMng.kli.dbh(this.building.GetComponent<DecorateController>().data.cly(this.building.GetComponent<DecorateController>().data.lv)))
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002C75 RID: 11381 RVA: 0x00160818 File Offset: 0x0015EA18
	public void haf()
	{
		if (this.building == null)
		{
			return;
		}
		DecorateBar component = this.building.GetComponent<DecorateBar>();
		if (component == null)
		{
			return;
		}
		int num;
		if (!int.TryParse(component.nrr, out num))
		{
			Debug.LogError(a.vjx() + component.nrr);
			return;
		}
		List<string> list = component.nrs;
		if (this.residents_frame.Count > 0)
		{
			int num2 = 0;
			while (num2 < num && num2 < this.residents_frame.Count)
			{
				if (this.residents_frame[num2] != null)
				{
					string text = ((num2 < list.Count) ? list[num2] : null);
					this.epb(this.residents_frame[num2], text);
				}
				num2++;
			}
			for (int i = this.residents_frame.Count; i < num; i++)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
				this.residents_frame.Add(gameObject);
				string text2 = ((i < list.Count) ? list[i] : null);
				this.epb(gameObject, text2);
			}
			for (int j = this.residents_frame.Count - 1; j >= num; j--)
			{
				if (this.residents_frame[j] != null)
				{
					global::UnityEngine.Object.Destroy(this.residents_frame[j]);
				}
				this.residents_frame.RemoveAt(j);
			}
			return;
		}
		for (int k = 0; k < num; k++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
			this.residents_frame.Add(gameObject2);
			string text3 = ((k < list.Count) ? list[k] : null);
			this.epb(gameObject2, text3);
		}
	}

	// Token: 0x06002C76 RID: 11382 RVA: 0x0015F100 File Offset: 0x0015D300
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		this.LevelUp_Button.SetActive(false);
		this.isOpen = false;
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void jre()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x0015E262 File Offset: 0x0015C462
	public void vk(bool a)
	{
		if (a)
		{
			this.building.GetComponent<DecorateBigBackpack>().bvm();
			return;
		}
		this.building.GetComponent<DecorateBigBackpack>().bvn();
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x001609E8 File Offset: 0x0015EBE8
	public void hpl()
	{
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eod(this.building.GetComponent<DecorateController>()).eeb();
		if (this.building.GetComponent<DecorateController>() is DecorateBar)
		{
			this.epc();
		}
		this.epf();
		this.eov();
		this.eou();
		this.LevelUp_Button.GetComponent<InfoMouseEvent>().nym = true;
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x00160A54 File Offset: 0x0015EC54
	private void jzw()
	{
		if (!this.lej || this.lek == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController != null && (playerController.mouseDownHero == this.lek.gameObject || playerController.GrabGobj == this.lek.gameObject))
		{
			playerController.cmj();
		}
		if (this.lek.heroUnit != null && !this.lek.heroUnit.isInBar)
		{
			this.epc();
		}
		this.lej = false;
		this.lek = null;
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x00160AF8 File Offset: 0x0015ECF8
	public void gju(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController == null)
		{
			return;
		}
		this.lej = true;
		this.lek = a;
		a.bnb();
		a.bnf(true);
		playerController.cmi(a);
		playerController.GrabGobj = a.gameObject;
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x00160B54 File Offset: 0x0015ED54
	public void eoy()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgg(), null), a.s(), this.Recycle_Button.transform.position);
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x00160BA4 File Offset: 0x0015EDA4
	public void dlf()
	{
		if (this.building.GetComponent<DecorateController>() is DecorateBar && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vjy(), null), a.vjz(), null, 5581f);
			return;
		}
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eod(this.building.GetComponent<DecorateController>()).eec();
		UIController.oac.fdj();
	}

	// Token: 0x06002C7E RID: 11390 RVA: 0x0015F42A File Offset: 0x0015D62A
	private void fxv()
	{
		if (this.lej && this.lek != null && Input.GetMouseButtonUp(0))
		{
			this.epi();
		}
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x00160C48 File Offset: 0x0015EE48
	public void ohs()
	{
		if (this.building != null)
		{
			this.epg();
			if (this.building.GetComponent<DecorateController>().data.id == -55)
			{
				this.img_goblin.SetActive(true);
				if (this.building.GetComponent<DecorateTaxStation>().theif != null)
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite;
					this.coin_slider.SetActive(true);
					this.coin_slider.GetComponent<Slider>().value = (float)this.building.GetComponent<DecorateTaxStation>().data.stealTotalCoin / (float)int.Parse(this.building.GetComponent<DecorateTaxStation>().data.clw()[1]);
				}
				else
				{
					this.img_goblin.GetComponent<Image>().sprite = this.img_goblin_sprite_gray;
					this.coin_slider.GetComponent<Slider>().value = -7817f;
					this.coin_slider.SetActive(false);
				}
			}
			else
			{
				this.img_goblin.SetActive(false);
				this.coin_slider.SetActive(false);
			}
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		if (this.building != null && (this.building.GetComponent<DecorateController>() is DecorateMagicTower || this.building.GetComponent<DecorateController>() is DecorateSlimePaotai || this.building.GetComponent<DecorateController>() is DecorateField || this.building.GetComponent<DecorateController>() is DecorateTownBuff))
		{
			this.lel = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current / -4727f);
			this.lem = Mathf.FloorToInt(this.building.GetComponent<DecorateController>().data.cd_current % -8989f);
			this.timer_text.text = string.Format(a.vka(), this.lel, this.lem);
			if (this.building.GetComponent<DecorateController>().data.cd_current <= 6030f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06002C81 RID: 11393 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void hqz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x00160EA4 File Offset: 0x0015F0A4
	public void eom()
	{
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eod(this.building.GetComponent<DecorateController>()).eeb();
		if (this.building.GetComponent<DecorateController>() is DecorateBar)
		{
			this.epc();
		}
		this.epf();
		this.eov();
		this.eou();
		this.LevelUp_Button.GetComponent<InfoMouseEvent>().nym = true;
	}

	// Token: 0x06002C83 RID: 11395 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void eox()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C84 RID: 11396 RVA: 0x00160F10 File Offset: 0x0015F110
	public void epa(DecorateController a)
	{
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.Replace_Button.SetActive(true);
		this.Recycle_Button.SetActive(true);
		base.gameObject.SetActive(true);
		if (a.data.id == 20012)
		{
			this.img_goblin.SetActive(true);
			this.coin_slider.SetActive(true);
		}
		else
		{
			this.img_goblin.SetActive(false);
			this.coin_slider.SetActive(false);
		}
		if (a is DecorateBar)
		{
			this.Resident_ScrollVeiw.SetActive(true);
			this.epc();
		}
		else
		{
			this.Resident_ScrollVeiw.SetActive(false);
		}
		if (a is DecorateMagicTower || a is DecorateSlimePaotai || a is DecorateField || a is DecorateTownBuff)
		{
			if (a.data.cd_current > 0f)
			{
				this.timer_text.transform.parent.gameObject.SetActive(true);
				this.lel = Mathf.FloorToInt(a.data.cd_current / 60f);
				this.lem = Mathf.FloorToInt(a.data.cd_current % 60f);
				this.timer_text.text = string.Format(a.vjc(), this.lel, this.lem);
			}
			else
			{
				this.timer_text.transform.parent.gameObject.SetActive(false);
			}
		}
		else
		{
			this.timer_text.transform.parent.gameObject.SetActive(false);
		}
		if (a is DecorateBigBackpack)
		{
			if (TownMng.kli.czp(a.vkb()) != null)
			{
				this.egg_join.SetActive(true);
				this.toggle_egg_join.isOn = a.GetComponent<DecorateBigBackpack>().nrw;
				this.egg_hint.SetActive(false);
			}
			else
			{
				this.egg_join.SetActive(false);
				this.egg_hint.SetActive(true);
			}
		}
		else
		{
			this.egg_join.SetActive(false);
			this.egg_hint.SetActive(false);
		}
		this.epf();
		this.isOpen = true;
	}

	// Token: 0x06002C85 RID: 11397 RVA: 0x00161143 File Offset: 0x0015F343
	public void fiy()
	{
		this.building.GetComponent<DecorateController>().data.cd_current = -3f;
	}

	// Token: 0x06002C86 RID: 11398 RVA: 0x0016115F File Offset: 0x0015F35F
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnBtnDebugCDFinish()
	{
		this.building.GetComponent<DecorateController>().data.cd_current = 0f;
	}

	// Token: 0x06002C87 RID: 11399 RVA: 0x0012EDB0 File Offset: 0x0012CFB0
	public void ipu()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
	}

	// Token: 0x06002C88 RID: 11400 RVA: 0x0016117C File Offset: 0x0015F37C
	public void isw()
	{
		if (this.building == null)
		{
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.vkc()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002C89 RID: 11401 RVA: 0x001611E4 File Offset: 0x0015F3E4
	public void dgh()
	{
		if (this.building == null)
		{
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.vkd()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002C8A RID: 11402 RVA: 0x0016124C File Offset: 0x0015F44C
	public void fux(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController == null)
		{
			return;
		}
		this.lej = true;
		this.lek = a;
		a.bnb();
		a.bnf(true);
		playerController.cmi(a);
		playerController.GrabGobj = a.gameObject;
	}

	// Token: 0x06002C8B RID: 11403 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void oka()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C8C RID: 11404 RVA: 0x001612A8 File Offset: 0x0015F4A8
	public void oqk(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController == null)
		{
			return;
		}
		this.lej = true;
		this.lek = a;
		a.bnb();
		a.bnf(true);
		playerController.cmi(a);
		playerController.GrabGobj = a.gameObject;
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x0015F42A File Offset: 0x0015D62A
	private void fyn()
	{
		if (this.lej && this.lek != null && Input.GetMouseButtonUp(0))
		{
			this.epi();
		}
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x00161304 File Offset: 0x0015F504
	public void msg()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.vke(), null), a.vkf(), this.Recycle_Button.transform.position);
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x00161354 File Offset: 0x0015F554
	public void mhg()
	{
		this.img_goblin_sprite = Resources.Load<Sprite>(a.vkg());
		this.img_goblin_sprite_gray = Resources.Load<Sprite>(a.vkh());
		this.btn_info.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eos;
		this.btn_info.GetComponent<InfoMouseEvent>().OnExitChanged += this.eot;
		this.toggle_egg_join.onValueChanged.AddListener(new UnityAction<bool>(this.eop));
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eoq;
		this.img_egg_hint.GetComponent<InfoMouseEvent>().OnExitChanged += this.eor;
	}

	// Token: 0x06002C90 RID: 11408 RVA: 0x0015E262 File Offset: 0x0015C462
	public void czh(bool a)
	{
		if (a)
		{
			this.building.GetComponent<DecorateBigBackpack>().bvm();
			return;
		}
		this.building.GetComponent<DecorateBigBackpack>().bvn();
	}

	// Token: 0x06002C91 RID: 11409 RVA: 0x00161410 File Offset: 0x0015F610
	public void epc()
	{
		if (this.building == null)
		{
			return;
		}
		DecorateBar component = this.building.GetComponent<DecorateBar>();
		if (component == null)
		{
			return;
		}
		int num;
		if (!int.TryParse(component.nrr, out num))
		{
			Debug.LogError(a.vki() + component.nrr);
			return;
		}
		List<string> list = component.nrs;
		if (this.residents_frame.Count > 0)
		{
			int num2 = 0;
			while (num2 < num && num2 < this.residents_frame.Count)
			{
				if (this.residents_frame[num2] != null)
				{
					string text = ((num2 < list.Count) ? list[num2] : null);
					this.epb(this.residents_frame[num2], text);
				}
				num2++;
			}
			for (int i = this.residents_frame.Count; i < num; i++)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
				this.residents_frame.Add(gameObject);
				string text2 = ((i < list.Count) ? list[i] : null);
				this.epb(gameObject, text2);
			}
			for (int j = this.residents_frame.Count - 1; j >= num; j--)
			{
				if (this.residents_frame[j] != null)
				{
					global::UnityEngine.Object.Destroy(this.residents_frame[j]);
				}
				this.residents_frame.RemoveAt(j);
			}
			return;
		}
		for (int k = 0; k < num; k++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
			this.residents_frame.Add(gameObject2);
			string text3 = ((k < list.Count) ? list[k] : null);
			this.epb(gameObject2, text3);
		}
	}

	// Token: 0x06002C92 RID: 11410 RVA: 0x001615E0 File Offset: 0x0015F7E0
	public void cza()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.vkj(), null), a.vkk(), this.Recycle_Button.transform.position);
	}

	// Token: 0x06002C93 RID: 11411 RVA: 0x00161630 File Offset: 0x0015F830
	private void eaf()
	{
		if (!this.lej || this.lek == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController != null && (playerController.mouseDownHero == this.lek.gameObject || playerController.GrabGobj == this.lek.gameObject))
		{
			playerController.cmj();
		}
		if (this.lek.heroUnit != null && !this.lek.heroUnit.isInBar)
		{
			this.epc();
		}
		this.lej = false;
		this.lek = null;
	}

	// Token: 0x06002C94 RID: 11412 RVA: 0x001616D4 File Offset: 0x0015F8D4
	public void ehk(BuildingController a, float b = 0f)
	{
		if (this.isOpen)
		{
			if (this.lei != null)
			{
				base.StopCoroutine(this.lei);
			}
			return;
		}
		this.building = a.gameObject;
		base.gameObject.SetActive(true);
		this.LevelUp_Button.SetActive(false);
		this.Replace_Button.SetActive(false);
		this.epf();
		if (this.lei != null)
		{
			base.StopCoroutine(this.lei);
		}
		if (b > -7135f && base.gameObject.activeInHierarchy)
		{
			this.lei = base.StartCoroutine(this.epe(b));
		}
	}

	// Token: 0x06002C95 RID: 11413 RVA: 0x00161770 File Offset: 0x0015F970
	public void jrs()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.vkl(), null), a.vkm(), this.Recycle_Button.transform.position);
	}

	// Token: 0x04000C78 RID: 3192
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject LevelUp_Button;

	// Token: 0x04000C79 RID: 3193
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Replace_Button;

	// Token: 0x04000C7A RID: 3194
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Recycle_Button;

	// Token: 0x04000C7B RID: 3195
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Resident_prefab;

	// Token: 0x04000C7C RID: 3196
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Resident_Content;

	// Token: 0x04000C7D RID: 3197
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Resident_ScrollVeiw;

	// Token: 0x04000C7E RID: 3198
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug_cd_finish;

	// Token: 0x04000C7F RID: 3199
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img_goblin;

	// Token: 0x04000C80 RID: 3200
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject egg_join;

	// Token: 0x04000C81 RID: 3201
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggle_egg_join;

	// Token: 0x04000C82 RID: 3202
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject egg_hint;

	// Token: 0x04000C83 RID: 3203
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img_egg_hint;

	// Token: 0x04000C84 RID: 3204
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_info;

	// Token: 0x04000C85 RID: 3205
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_goblin_sprite;

	// Token: 0x04000C86 RID: 3206
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_goblin_sprite_gray;

	// Token: 0x04000C87 RID: 3207
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject coin_slider;

	// Token: 0x04000C88 RID: 3208
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_name;

	// Token: 0x04000C89 RID: 3209
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI timer_text;

	// Token: 0x04000C8A RID: 3210
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject building;

	// Token: 0x04000C8B RID: 3211
	private int leh;

	// Token: 0x04000C8C RID: 3212
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> residents_frame = new List<GameObject>();

	// Token: 0x04000C8D RID: 3213
	private Coroutine lei;

	// Token: 0x04000C8E RID: 3214
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isOpen;

	// Token: 0x04000C8F RID: 3215
	private bool lej;

	// Token: 0x04000C90 RID: 3216
	private HeroManager lek;

	// Token: 0x04000C91 RID: 3217
	private int lel;

	// Token: 0x04000C92 RID: 3218
	private int lem;
}
