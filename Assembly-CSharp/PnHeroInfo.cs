using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000230 RID: 560
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnHeroInfo : MonoBehaviour
{
	// Token: 0x06002E00 RID: 11776 RVA: 0x001690C7 File Offset: 0x001672C7
	public void bqx()
	{
		this.child_bg.transform.Find(a.vnq()).gameObject.SetActive(false);
	}

	// Token: 0x06002E01 RID: 11777 RVA: 0x001690EC File Offset: 0x001672EC
	public void gmb()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.lhg)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		int num = 0;
		foreach (SpecialAbility specialAbility in this.cur_hero.heroUnit.abilityUnits)
		{
			PnHeroInfo.hy hy = new PnHeroInfo.hy();
			hy.lgg = this;
			if (num < this.lhg.Count && this.lhg[num] != null)
			{
				hy.lgf = this.lhg[num];
				hy.lgf.SetActive(true);
			}
			else
			{
				hy.lgf = global::UnityEngine.Object.Instantiate<GameObject>(this.specialAbilityIcon_prefab, this.specialAbilityContentTrans);
				this.lhg.Add(hy.lgf);
				InfoMouseEvent infoMouseEvent = hy.lgf.GetComponent<InfoMouseEvent>();
				if (infoMouseEvent == null)
				{
					infoMouseEvent = hy.lgf.AddComponent<InfoMouseEvent>();
				}
				infoMouseEvent.OnEnterChanged += hy.esm;
				infoMouseEvent.OnExitChanged += PnHeroInfo.<>c.<>9.esl;
			}
			string text = (string.IsNullOrEmpty(specialAbility.sourceId) ? specialAbility.id : (specialAbility.id + a.vnr() + specialAbility.sourceId));
			this.lhh[hy.lgf] = text;
			Transform transform = hy.lgf.transform.Find(a.vns());
			if (transform != null)
			{
				Image component = transform.GetComponent<Image>();
				if (component != null)
				{
					if (!this.lhf.ContainsKey(specialAbility.nri))
					{
						this.lhf[specialAbility.nri] = Resources.Load<Sprite>(specialAbility.nri);
					}
					component.sprite = this.lhf[specialAbility.nri];
					component.SetNativeSize();
				}
			}
			num++;
		}
	}

	// Token: 0x06002E02 RID: 11778 RVA: 0x0016937C File Offset: 0x0016757C
	private void etu()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		if (this.t_a != null)
		{
			this.t_a.text = this.cur_hero.heroUnit.bqj(a.qr()).ToString();
		}
		if (this.t_b != null)
		{
			this.t_b.text = this.cur_hero.heroUnit.bqj(a.qs()).ToString();
		}
		if (this.t_c != null)
		{
			this.t_c.text = this.cur_hero.heroUnit.bqj(a.qt()).ToString();
		}
		if (this.t_d != null)
		{
			this.t_d.text = this.cur_hero.heroUnit.bqj(a.qu()).ToString();
		}
	}

	// Token: 0x06002E03 RID: 11779 RVA: 0x0016947D File Offset: 0x0016767D
	public void dyi()
	{
		if (Input.GetMouseButtonUp(0))
		{
			this.etd();
		}
	}

	// Token: 0x06002E04 RID: 11780 RVA: 0x00169490 File Offset: 0x00167690
	public void iel()
	{
		this.btn_rename.onClick.AddListener(new UnityAction(this.etn));
		this.btn_bury.onClick.AddListener(new UnityAction(this.eto));
		this.btn_sacrifice.onClick.AddListener(new UnityAction(this.etl));
		this.btn_kickout.onClick.AddListener(new UnityAction(this.etm));
		this.btn_bless.onClick.AddListener(new UnityAction(this.etp));
		this.btn_bar.onClick.AddListener(new UnityAction(this.etq));
		this.adult_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.esu;
		this.adult_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.esv;
		this.child_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.esw;
		this.child_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.esx;
		this.adult_bg.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.esy;
		this.adult_bg.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.esz;
		this.child_bg.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.eta;
		this.child_bg.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.etb;
		this.rename_input.GetComponent<RenameController>().init(this.heroName);
		base.gameObject.SetActive(true);
		this.lgw = base.GetComponent<CanvasGroup>();
		if (this.lgw == null)
		{
			this.lgw = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.lgw.alpha = 5739f;
		this.lgw.interactable = false;
		this.lgw.blocksRaycasts = false;
		this.lgx = true;
		if (this.lgz == null)
		{
			this.lgz = this.btn_bless.GetComponent<Image>();
		}
		if (!this.lha)
		{
			this.lgy = this.btn_bless.gameObject.GetComponent<InfoMouseEvent>();
			if (this.lgy == null)
			{
				this.lgy = this.btn_bless.gameObject.AddComponent<InfoMouseEvent>();
			}
			this.lgy.OnEnterChanged += this.etv;
			this.lgy.OnExitChanged += this.etw;
			this.lha = true;
		}
	}

	// Token: 0x06002E05 RID: 11781 RVA: 0x00169737 File Offset: 0x00167937
	public void esv()
	{
		this.adult_bg.transform.Find(a.vnt()).gameObject.SetActive(false);
	}

	// Token: 0x06002E06 RID: 11782 RVA: 0x0016975C File Offset: 0x0016795C
	private void khd()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		if (this.t_a != null)
		{
			this.t_a.text = this.cur_hero.heroUnit.bqj(a.vnu()).ToString();
		}
		if (this.t_b != null)
		{
			this.t_b.text = this.cur_hero.heroUnit.bqj(a.vnv()).ToString();
		}
		if (this.t_c != null)
		{
			this.t_c.text = this.cur_hero.heroUnit.bqj(a.vnw()).ToString();
		}
		if (this.t_d != null)
		{
			this.t_d.text = this.cur_hero.heroUnit.bqj(a.vnx()).ToString();
		}
	}

	// Token: 0x06002E07 RID: 11783 RVA: 0x00169860 File Offset: 0x00167A60
	public void bbr()
	{
		this.rename_input.SetActive(true);
		this.heroName.transform.localPosition = new Vector3(-6050f, this.heroName.transform.localPosition.y, this.heroName.transform.localPosition.z);
		this.rename_input.GetComponent<RenameController>().fbs(this.cur_hero);
	}

	// Token: 0x06002E08 RID: 11784 RVA: 0x001698D4 File Offset: 0x00167AD4
	public void etr()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.lhe)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		int num = 0;
		foreach (char c in this.cur_hero.heroUnit.nqy)
		{
			Sprite sprite = null;
			switch (c)
			{
			case 'a':
				sprite = this.gene_a;
				break;
			case 'b':
				sprite = this.gene_b;
				break;
			case 'c':
				sprite = this.gene_c;
				break;
			case 'd':
				sprite = this.gene_d;
				break;
			case 'e':
				sprite = this.gene_e;
				break;
			case 'f':
				sprite = this.gene_f;
				break;
			default:
				if (c != 'x')
				{
					if (c == 'y')
					{
						sprite = this.gene_xy;
					}
				}
				else
				{
					sprite = this.gene_xy;
				}
				break;
			}
			if (sprite != null)
			{
				GameObject gameObject2;
				if (num < this.lhe.Count && this.lhe[num] != null)
				{
					gameObject2 = this.lhe[num];
					gameObject2.SetActive(true);
				}
				else
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_contentTrans);
					this.lhe.Add(gameObject2);
				}
				gameObject2.GetComponent<Image>().sprite = sprite;
				num++;
			}
		}
	}

	// Token: 0x06002E09 RID: 11785 RVA: 0x00169A7C File Offset: 0x00167C7C
	public void osy()
	{
		if (this.cur_hero.nqi == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vny(), null), a.vnz(), null, -2977f);
			return;
		}
		this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.voa(), null), a.vob(), null, 2175f);
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etz();
	}

	// Token: 0x06002E0A RID: 11786 RVA: 0x00169B20 File Offset: 0x00167D20
	private void euh(string a, Transform b)
	{
		PnHeroInfo.hz hz = new PnHeroInfo.hz();
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogWarning(a.voc());
			return;
		}
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogWarning(a.vod());
			return;
		}
		hz.lgh = a;
		hz.lgi = null;
		if (a.Contains(a.voe()))
		{
			string[] array = a.Split('<', StringSplitOptions.None);
			hz.lgh = array[0];
			hz.lgi = ((array.Length > 1) ? array[1] : null);
		}
		lm lm = ln.gwc(hz.lgh);
		if (lm == null)
		{
			Debug.LogWarning(a.vof() + hz.lgh);
			return;
		}
		string text = MainController.kfg.i18N_Controller.dhe(lm.mfh, null);
		SpecialAbility specialAbility;
		if (string.IsNullOrEmpty(hz.lgi))
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esn));
		}
		else
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.eso));
		}
		if (specialAbility == null)
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esp));
		}
		if (specialAbility == null)
		{
			Debug.LogWarning(a.vog() + hz.lgh + a.voh() + hz.lgi);
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			a.voi(),
			specialAbility.id,
			a.voj(),
			specialAbility.sourceId,
			a.vok(),
			specialAbility.nrg,
			a.vol(),
			specialAbility.nrh
		}));
		string text2 = specialAbility.chance.ToString();
		string text3 = specialAbility.nrh;
		string text4 = string.Format(text, text2, text3);
		Debug.Log(string.Concat(new string[]
		{
			a.vom(),
			text,
			a.von(),
			text2,
			a.voo(),
			text3
		}));
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, text4, a.vop(), new Vector3(4525f, -1780f, 1306f), b);
	}

	// Token: 0x06002E0B RID: 11787 RVA: 0x00169D67 File Offset: 0x00167F67
	public void ess()
	{
		if (this.t_quality_hint != null)
		{
			this.t_quality_hint.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002E0C RID: 11788 RVA: 0x00169D88 File Offset: 0x00167F88
	public void esx()
	{
		this.child_bg.transform.Find(a.vnt()).gameObject.SetActive(false);
	}

	// Token: 0x06002E0D RID: 11789 RVA: 0x00169DAC File Offset: 0x00167FAC
	public void etd()
	{
		if (!this.lhb || this.cur_hero == null)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (Time.time - this.lhc < 0.15f)
		{
			if (this.cur_hero.isMouseDown)
			{
				this.cur_hero.bng(false);
			}
		}
		else
		{
			if (this.cur_hero.isGrab || this.cur_hero.isMouseDown)
			{
				this.cur_hero.bng(false);
			}
			PlayerController playerController = MainController.kfg.playerController;
			if (playerController != null && (playerController.mouseDownHero == this.cur_hero.gameObject || playerController.GrabGobj == this.cur_hero.gameObject))
			{
				playerController.cmj();
			}
			playerController.GrabGobj = null;
		}
		this.lhb = false;
	}

	// Token: 0x06002E0E RID: 11790 RVA: 0x00169E8B File Offset: 0x0016808B
	[CompilerGenerated]
	private void eub()
	{
		Debug.Log(a.tmc());
		this.cur_hero.bna();
		this.ClosePanel();
	}

	// Token: 0x06002E0F RID: 11791 RVA: 0x00169EA8 File Offset: 0x001680A8
	[CompilerGenerated]
	private void mk()
	{
		Debug.Log(a.voq());
		this.cur_hero.bna();
		this.ClosePanel();
	}

	// Token: 0x06002E10 RID: 11792 RVA: 0x00169EC8 File Offset: 0x001680C8
	public void mng()
	{
		if (this.cur_hero == null)
		{
			this.ClosePanel();
			return;
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vor()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(-6784f, 1919f, -3230f);
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vos()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002E11 RID: 11793 RVA: 0x00169FA8 File Offset: 0x001681A8
	public void olw()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.lhg)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		int num = 0;
		foreach (SpecialAbility specialAbility in this.cur_hero.heroUnit.abilityUnits)
		{
			PnHeroInfo.hy hy = new PnHeroInfo.hy();
			hy.lgg = this;
			if (num < this.lhg.Count && this.lhg[num] != null)
			{
				hy.lgf = this.lhg[num];
				hy.lgf.SetActive(true);
			}
			else
			{
				hy.lgf = global::UnityEngine.Object.Instantiate<GameObject>(this.specialAbilityIcon_prefab, this.specialAbilityContentTrans);
				this.lhg.Add(hy.lgf);
				InfoMouseEvent infoMouseEvent = hy.lgf.GetComponent<InfoMouseEvent>();
				if (infoMouseEvent == null)
				{
					infoMouseEvent = hy.lgf.AddComponent<InfoMouseEvent>();
				}
				infoMouseEvent.OnEnterChanged += hy.esm;
				infoMouseEvent.OnExitChanged += PnHeroInfo.<>c.<>9.esl;
			}
			string text = (string.IsNullOrEmpty(specialAbility.sourceId) ? specialAbility.id : (specialAbility.id + a.vot() + specialAbility.sourceId));
			this.lhh[hy.lgf] = text;
			Transform transform = hy.lgf.transform.Find(a.vou());
			if (transform != null)
			{
				Image component = transform.GetComponent<Image>();
				if (component != null)
				{
					if (!this.lhf.ContainsKey(specialAbility.nri))
					{
						this.lhf[specialAbility.nri] = Resources.Load<Sprite>(specialAbility.nri);
					}
					component.sprite = this.lhf[specialAbility.nri];
					component.SetNativeSize();
				}
			}
			num++;
		}
	}

	// Token: 0x06002E12 RID: 11794 RVA: 0x0016A238 File Offset: 0x00168438
	private int lpy(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 4294967262U)
		{
			if (num != 4294967262U)
			{
				if (num != 4294967243U)
				{
					if (num == 4294967204U)
					{
						if (a == a.vox())
						{
							return -19;
						}
					}
				}
				else if (a == a.vpa())
				{
					return -57;
				}
			}
			else if (a == a.voy())
			{
				return 66;
			}
		}
		else if (num <= 66U)
		{
			if (num != 4294967204U)
			{
				if (num == 30U)
				{
					if (a == a.voz())
					{
						return 38;
					}
				}
			}
			else if (a == a.vpb())
			{
				return 87;
			}
		}
		else if (num != 10U)
		{
			if (num == 2U)
			{
				if (a == a.vow())
				{
					return 62;
				}
			}
		}
		else if (a == a.vov())
		{
			return 22;
		}
		return 0;
	}

	// Token: 0x06002E13 RID: 11795 RVA: 0x0016A318 File Offset: 0x00168518
	public void cag()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.lhg)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		int num = 0;
		foreach (SpecialAbility specialAbility in this.cur_hero.heroUnit.abilityUnits)
		{
			PnHeroInfo.hy hy = new PnHeroInfo.hy();
			hy.lgg = this;
			if (num < this.lhg.Count && this.lhg[num] != null)
			{
				hy.lgf = this.lhg[num];
				hy.lgf.SetActive(true);
			}
			else
			{
				hy.lgf = global::UnityEngine.Object.Instantiate<GameObject>(this.specialAbilityIcon_prefab, this.specialAbilityContentTrans);
				this.lhg.Add(hy.lgf);
				InfoMouseEvent infoMouseEvent = hy.lgf.GetComponent<InfoMouseEvent>();
				if (infoMouseEvent == null)
				{
					infoMouseEvent = hy.lgf.AddComponent<InfoMouseEvent>();
				}
				infoMouseEvent.OnEnterChanged += hy.esm;
				infoMouseEvent.OnExitChanged += PnHeroInfo.<>c.<>9.esl;
			}
			string text = (string.IsNullOrEmpty(specialAbility.sourceId) ? specialAbility.id : (specialAbility.id + a.vpc() + specialAbility.sourceId));
			this.lhh[hy.lgf] = text;
			Transform transform = hy.lgf.transform.Find(a.vpd());
			if (transform != null)
			{
				Image component = transform.GetComponent<Image>();
				if (component != null)
				{
					if (!this.lhf.ContainsKey(specialAbility.nri))
					{
						this.lhf[specialAbility.nri] = Resources.Load<Sprite>(specialAbility.nri);
					}
					component.sprite = this.lhf[specialAbility.nri];
					component.SetNativeSize();
				}
			}
			num++;
		}
	}

	// Token: 0x06002E14 RID: 11796 RVA: 0x0016A5A8 File Offset: 0x001687A8
	private void bha(string a, Transform b)
	{
		PnHeroInfo.hz hz = new PnHeroInfo.hz();
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogWarning(a.vpe());
			return;
		}
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogWarning(a.vpf());
			return;
		}
		hz.lgh = a;
		hz.lgi = null;
		if (a.Contains(a.vpg()))
		{
			string[] array = a.Split('V', StringSplitOptions.None);
			hz.lgh = array[0];
			hz.lgi = ((array.Length > 1) ? array[1] : null);
		}
		lm lm = ln.gwc(hz.lgh);
		if (lm == null)
		{
			Debug.LogWarning(a.vph() + hz.lgh);
			return;
		}
		string text = MainController.kfg.i18N_Controller.dhe(lm.mfh, null);
		SpecialAbility specialAbility;
		if (string.IsNullOrEmpty(hz.lgi))
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esn));
		}
		else
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.eso));
		}
		if (specialAbility == null)
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esp));
		}
		if (specialAbility == null)
		{
			Debug.LogWarning(a.vpi() + hz.lgh + a.vpj() + hz.lgi);
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			a.vpk(),
			specialAbility.id,
			a.vpl(),
			specialAbility.sourceId,
			a.vpm(),
			specialAbility.nrg,
			a.vpn(),
			specialAbility.nrh
		}));
		string text2 = specialAbility.chance.ToString();
		string text3 = specialAbility.nrh;
		string text4 = string.Format(text, text2, text3);
		Debug.Log(string.Concat(new string[]
		{
			a.vpo(),
			text,
			a.vpp(),
			text2,
			a.vpq(),
			text3
		}));
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, text4, a.vpr(), new Vector3(-2392f, -4496f, 6996f), b);
	}

	// Token: 0x06002E15 RID: 11797 RVA: 0x0016A7F0 File Offset: 0x001689F0
	public void etq()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogError(a.vps());
			return;
		}
		if (this.cur_hero.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqk(), null), a.es(), null, 0f);
			return;
		}
		if (this.cur_hero.heroUnit.isInBar)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vpt(), null), a.pr(), null, 0f);
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a.fdl());
		if (gameObject == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqm(), null), a.es(), null, 0f);
			return;
		}
		DecorateBar component = gameObject.GetComponent<DecorateBar>();
		if (component == null)
		{
			Debug.LogError(a.vpu());
			return;
		}
		if (!component.data.is_build)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqm(), null), a.es(), null, 0f);
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(component.nrr) && int.TryParse(component.nrr, out num) && component.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqo(), null), a.es(), null, 0f);
			return;
		}
		if (this.cur_hero.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component2 = TownMng.kli.altar.GetComponent<AltarController>();
			if (component2 != null)
			{
				component2.zf(this.cur_hero.gameObject);
			}
		}
		if (this.cur_hero.heroUnit.isInHouse && this.cur_hero.nqi != null)
		{
			this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		}
		this.cur_hero.bmo(component);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqp(), null), a.pr(), null, 0f);
		this.ClosePanel();
	}

	// Token: 0x06002E16 RID: 11798 RVA: 0x00169D67 File Offset: 0x00167F67
	public void cmf()
	{
		if (this.t_quality_hint != null)
		{
			this.t_quality_hint.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002E17 RID: 11799 RVA: 0x0016AA64 File Offset: 0x00168C64
	public void esr()
	{
		if (this.t_quality_hint != null && this.cur_hero != null && this.cur_hero.heroUnit != null)
		{
			this.t_quality_hint.gameObject.SetActive(true);
			string quality = this.cur_hero.heroUnit.quality;
			int num = this.est(quality);
			if (num > 0 && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
			{
				this.t_quality_hint.text = MainController.kfg.i18N_Controller.dhe(num.ToString(), null);
			}
			else
			{
				this.t_quality_hint.text = quality;
			}
			this.t_quality_hint.color = gm.dxw(quality);
		}
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x0016AB31 File Offset: 0x00168D31
	[CompilerGenerated]
	private void cfh()
	{
		Debug.Log(a.vpv());
		this.cur_hero.bna();
		this.ClosePanel();
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x0016AB50 File Offset: 0x00168D50
	public void etl()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogError(a.tmq());
			return;
		}
		if (this.cur_hero.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tmr(), null), a.es(), null, 0f);
			return;
		}
		if (this.cur_hero.heroUnit.isInAltar)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tms(), null), a.es(), null, 0f);
			return;
		}
		if (TownMng.kli == null || TownMng.kli.altar == null)
		{
			Debug.LogError(a.tmt());
			return;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		if (component == null)
		{
			Debug.LogError(a.tmu());
			return;
		}
		bool flag = component.yk(this.cur_hero.gameObject);
		if (!flag)
		{
			return;
		}
		if (flag && this.cur_hero.heroUnit.isInHouse && this.cur_hero.bmq(true, false))
		{
			Collider component2 = this.cur_hero.GetComponent<Collider>();
			if (component2 != null)
			{
				component2.excludeLayers = 256;
			}
		}
		this.cur_hero.fsm.bga(m.grab);
		this.cur_hero.GetComponent<Collider>().excludeLayers = 768;
		component.yj(this.cur_hero.gameObject);
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x0016ACE8 File Offset: 0x00168EE8
	public void ete(HeroManager a, bool b, Transform c)
	{
		this.etf(a);
		this.lhk = b;
		this.uiElement = c;
		if (b)
		{
			if (a.heroUnit.isBlessed)
			{
				this.gene_bless_count_bg.SetActive(true);
			}
			else
			{
				this.gene_bless_count_bg.SetActive(false);
			}
			this.btn_rename.gameObject.SetActive(false);
			this.btn_sacrifice.gameObject.SetActive(false);
			this.btn_bury.gameObject.SetActive(false);
			this.btn_kickout.gameObject.SetActive(false);
			this.interact_circle.SetActive(false);
		}
	}

	// Token: 0x06002E1B RID: 11803 RVA: 0x0016AD84 File Offset: 0x00168F84
	public void etn()
	{
		this.rename_input.SetActive(true);
		this.heroName.transform.localPosition = new Vector3(0f, this.heroName.transform.localPosition.y, this.heroName.transform.localPosition.z);
		this.rename_input.GetComponent<RenameController>().fbs(this.cur_hero);
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x0016ADF8 File Offset: 0x00168FF8
	public void eto()
	{
		if (this.cur_hero == null)
		{
			Debug.LogError(a.tmv());
		}
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.tmw(), null), a.jcz(), new Action(this.eub), null, 510f);
	}

	// Token: 0x06002E1D RID: 11805 RVA: 0x0016AE60 File Offset: 0x00169060
	public void etp()
	{
		PnHeroInfo.ia ia = new PnHeroInfo.ia();
		ia.lgk = this;
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogError(a.tmv());
			return;
		}
		ia.lgj = this.cur_hero;
		PnPopupComfirm component = UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>();
		string text = MainController.kfg.i18N_Controller.dhe(a.tnb(), null);
		string text2 = a.jcz();
		Action action = new Action(ia.esq);
		Action action2 = null;
		int width = Screen.width;
		component.eyy(text, text2, action, action2, (float)0);
	}

	// Token: 0x06002E1E RID: 11806 RVA: 0x0016AEF0 File Offset: 0x001690F0
	public void fs()
	{
		this.interact_circle.SetActive(false);
		this.lgn = false;
		this.interact_circle.transform.Find(a.vpw()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vpx()).gameObject.SetActive(true);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E1F RID: 11807 RVA: 0x0016AF58 File Offset: 0x00169158
	private void gru()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		if (this.t_a != null)
		{
			this.t_a.text = this.cur_hero.heroUnit.bqj(a.vpy()).ToString();
		}
		if (this.t_b != null)
		{
			this.t_b.text = this.cur_hero.heroUnit.bqj(a.vpz()).ToString();
		}
		if (this.t_c != null)
		{
			this.t_c.text = this.cur_hero.heroUnit.bqj(a.vqa()).ToString();
		}
		if (this.t_d != null)
		{
			this.t_d.text = this.cur_hero.heroUnit.bqj(a.vqb()).ToString();
		}
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x0016B05C File Offset: 0x0016925C
	public void nms()
	{
		this.interact_circle.SetActive(true);
		this.lgl = -3935f;
		this.lgn = true;
		this.interact_circle.transform.Find(a.vqc()).gameObject.SetActive(true);
		this.interact_circle.transform.Find(a.vqd()).gameObject.SetActive(false);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E21 RID: 11809 RVA: 0x0016947D File Offset: 0x0016767D
	public void hfo()
	{
		if (Input.GetMouseButtonUp(0))
		{
			this.etd();
		}
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x0016B0D0 File Offset: 0x001692D0
	private void esm(string a, Transform b)
	{
		PnHeroInfo.hz hz = new PnHeroInfo.hz();
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogWarning(a.vqe());
			return;
		}
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogWarning(a.vqf());
			return;
		}
		hz.lgh = a;
		hz.lgi = null;
		if (a.Contains(a.vqg()))
		{
			string[] array = a.Split('\'', StringSplitOptions.None);
			hz.lgh = array[0];
			hz.lgi = ((array.Length > 1) ? array[1] : null);
		}
		lm lm = ln.gwc(hz.lgh);
		if (lm == null)
		{
			Debug.LogWarning(a.vqh() + hz.lgh);
			return;
		}
		string text = MainController.kfg.i18N_Controller.dhe(lm.mfh, null);
		SpecialAbility specialAbility;
		if (string.IsNullOrEmpty(hz.lgi))
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esn));
		}
		else
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.eso));
		}
		if (specialAbility == null)
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esp));
		}
		if (specialAbility == null)
		{
			Debug.LogWarning(a.vqi() + hz.lgh + a.vqj() + hz.lgi);
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			a.vqk(),
			specialAbility.id,
			a.vql(),
			specialAbility.sourceId,
			a.vqm(),
			specialAbility.nrg,
			a.vqn(),
			specialAbility.nrh
		}));
		string text2 = specialAbility.chance.ToString();
		string text3 = specialAbility.nrh;
		string text4 = string.Format(text, text2, text3);
		Debug.Log(string.Concat(new string[]
		{
			a.vqo(),
			text,
			a.vqp(),
			text2,
			a.vqq(),
			text3
		}));
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, text4, a.vqr(), new Vector3(5022f, -6374f, -9920f), b);
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x0016B318 File Offset: 0x00169518
	public void dss()
	{
		if (this.cur_hero == null)
		{
			return;
		}
		if (this.cur_hero.heroUnit != null && this.cur_hero.heroUnit.isInHouse)
		{
			return;
		}
		if (this.lhb)
		{
			return;
		}
		this.lhb = true;
		this.lhc = Time.time;
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x0016B370 File Offset: 0x00169570
	public void bfn()
	{
		if (this.cur_hero.nqi == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vqs(), null), a.vqt(), null, -8548f);
			return;
		}
		this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vqu(), null), a.vqv(), null, 6676f);
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etz();
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x0016B414 File Offset: 0x00169614
	public void esu()
	{
		this.adult_bg.transform.Find(a.vnt()).gameObject.SetActive(true);
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x0016B438 File Offset: 0x00169638
	public void etx()
	{
		if (this.cur_hero == null)
		{
			this.ClosePanel();
			return;
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(0f, -30f, 0f);
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x0016B518 File Offset: 0x00169718
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		if (this.cur_hero != null)
		{
			this.cur_hero.bmg();
		}
		this.rename_input.SetActive(false);
		this.ess();
		if (this.lgw != null)
		{
			this.lgw.alpha = 0f;
			this.lgw.interactable = false;
			this.lgw.blocksRaycasts = false;
		}
		else
		{
			base.gameObject.SetActive(false);
		}
		this.cur_hero = null;
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.ewk();
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fck(base.gameObject);
		this.lgv = false;
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(false);
		}
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x0016B618 File Offset: 0x00169818
	private void eth(string a, Transform b)
	{
		PnHeroInfo.hz hz = new PnHeroInfo.hz();
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogWarning(a.vqw());
			return;
		}
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogWarning(a.vqx());
			return;
		}
		hz.lgh = a;
		hz.lgi = null;
		if (a.Contains(a.fss()))
		{
			string[] array = a.Split('|', StringSplitOptions.None);
			hz.lgh = array[0];
			hz.lgi = ((array.Length > 1) ? array[1] : null);
		}
		lm lm = ln.gwc(hz.lgh);
		if (lm == null)
		{
			Debug.LogWarning(a.vqy() + hz.lgh);
			return;
		}
		string text = MainController.kfg.i18N_Controller.dhe(lm.mfh, null);
		SpecialAbility specialAbility;
		if (string.IsNullOrEmpty(hz.lgi))
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esn));
		}
		else
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.eso));
		}
		if (specialAbility == null)
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esp));
		}
		if (specialAbility == null)
		{
			Debug.LogWarning(a.vqz() + hz.lgh + a.vra() + hz.lgi);
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			a.vrb(),
			specialAbility.id,
			a.vrc(),
			specialAbility.sourceId,
			a.ggz(),
			specialAbility.nrg,
			a.vrd(),
			specialAbility.nrh
		}));
		string text2 = specialAbility.chance.ToString();
		string text3 = specialAbility.nrh;
		string text4 = string.Format(text, text2, text3);
		Debug.Log(string.Concat(new string[]
		{
			a.vre(),
			text,
			a.bl(),
			text2,
			a.bl(),
			text3
		}));
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, text4, a.s(), new Vector3(0f, 0f, 0f), b);
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x0016B85F File Offset: 0x00169A5F
	public void eua()
	{
		if (this.uiElement == null)
		{
			return;
		}
		base.transform.position = this.uiElement.position + new Vector3(0f, 50f, 0f);
	}

	// Token: 0x06002E2A RID: 11818 RVA: 0x0016B8A0 File Offset: 0x00169AA0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		if (this.lhb && this.cur_hero != null)
		{
			float num = Time.time - this.lhc;
			if (!Input.GetMouseButton(0))
			{
				if (this.cur_hero.isMouseDown)
				{
					this.cur_hero.bng(false);
				}
				this.lhb = false;
				return;
			}
			if (num >= 0.15f)
			{
				if (this.cur_hero.heroUnit != null && this.cur_hero.heroUnit.isDead)
				{
					this.lhb = false;
					return;
				}
				if ((this.cur_hero.heroUnit == null || !this.cur_hero.heroUnit.isInHouse) && !this.cur_hero.isMouseDown)
				{
					this.cur_hero.bnf(true);
					PlayerController playerController = MainController.kfg.playerController;
					if (playerController != null)
					{
						playerController.mouseDownHero = this.cur_hero.gameObject;
						if (!this.cur_hero.heroUnit.isInHouse && !this.cur_hero.heroUnit.isInBar)
						{
							playerController.GrabGobj = this.cur_hero.gameObject;
						}
						else if (!this.cur_hero.heroUnit.isInBar)
						{
							playerController.GrabGobj = this.cur_hero.gameObject;
						}
					}
					this.cur_hero.mousePortraitDownTime = Time.time - 0.54f;
				}
			}
		}
		if (this.lgw != null && this.lgw.alpha > 0f)
		{
			if (this.cur_hero == null)
			{
				this.ClosePanel();
				return;
			}
			if (!this.lhk)
			{
				this.etx();
			}
			else
			{
				this.eua();
			}
			this.ety();
			this.lhi++;
			if (this.lhi >= 3)
			{
				this.lhi = 0;
				this.ett();
			}
		}
		if (MainController.kfg.isOpenDebugMode && Input.GetKeyDown(KeyCode.T))
		{
			this.OnBtnDebugAgeAddClick();
		}
		if (MainController.kfg.isOpenDebugMode && Input.GetKeyDown(KeyCode.Y))
		{
			this.OnBtnDebugLvAddClick();
		}
		if (MainController.kfg.isOpenDebugMode && Input.GetKeyDown(KeyCode.U))
		{
			this.OnBtnDebugSpFullClick();
		}
		if (this.t_quality_hint != null && this.cur_hero != null && this.cur_hero.heroUnit != null)
		{
			if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
			{
				if (!this.t_quality_hint.gameObject.activeSelf)
				{
					this.esr();
					return;
				}
			}
			else if (this.t_quality_hint.gameObject.activeSelf)
			{
				this.ess();
			}
		}
	}

	// Token: 0x06002E2B RID: 11819 RVA: 0x0016BB3C File Offset: 0x00169D3C
	private void cxi()
	{
		if (this.cur_hero == null)
		{
			return;
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_age_add.SetActive(true);
			this.btn_debug_lv_add.SetActive(true);
			this.btn_debug_sp_full.SetActive(true);
			this.btn_debug_gene_add.SetActive(true);
		}
		else
		{
			this.btn_debug_age_add.SetActive(false);
			this.btn_debug_lv_add.SetActive(false);
			this.btn_debug_sp_full.SetActive(false);
			this.btn_debug_gene_add.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			this.adult_bg.SetActive(false);
			this.child_bg.SetActive(true);
			this.adult_content.SetActive(false);
			this.child_bg.transform.Find(a.vrf()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.child_bg.transform.Find(a.vrg()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		else
		{
			this.adult_bg.SetActive(true);
			this.child_bg.SetActive(false);
			this.adult_content.SetActive(true);
			this.adult_bg.transform.Find(a.vrh()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.adult_bg.transform.Find(a.vri()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		string text;
		if (this.cur_hero.heroUnit.custom_name == a.vrj())
		{
			text = MainController.kfg.i18N_Controller.dhe(this.cur_hero.heroUnit.heroName, this.heroName);
		}
		else
		{
			text = this.cur_hero.heroUnit.custom_name;
		}
		string quality = this.cur_hero.heroUnit.quality;
		if (text != this.lgo || quality != this.lgs)
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = text;
			this.lgo = text;
			this.heroName.GetComponent<TextMeshProUGUI>().color = gm.dxw(quality);
			this.lgs = quality;
		}
		string text2 = ((this.cur_hero.heroUnit.age >= -37) ? a.vrk() : this.cur_hero.heroUnit.age.ToString());
		if (text2 != this.lgp)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = text2 + a.vrl() + MainController.kfg.i18N_Controller.dhe(a.vrm(), null);
			this.lgp = text2;
		}
		if (this.cur_hero.heroUnit.isHeroicSpirit || this.lhk)
		{
			this.btn_rename.gameObject.SetActive(false);
			this.btn_sacrifice.gameObject.SetActive(false);
			this.btn_bury.gameObject.SetActive(false);
			this.btn_kickout.gameObject.SetActive(false);
		}
		else
		{
			this.btn_rename.gameObject.SetActive(true);
			if (this.cur_hero.heroUnit.isChild)
			{
				this.btn_sacrifice.gameObject.SetActive(false);
			}
			else
			{
				this.btn_sacrifice.gameObject.SetActive(true);
			}
			this.btn_bury.gameObject.SetActive(true);
			this.btn_kickout.gameObject.SetActive(true);
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.cur_hero.heroUnit.bpo(this.cur_hero.heroUnit.quality)) >= 6 && !this.cur_hero.heroUnit.isChild;
		}
		if (flag)
		{
			this.btn_bless.gameObject.SetActive(true);
			if (this.lgz == null)
			{
				this.lgz = this.btn_bless.transform.Find(a.vrn()).GetComponent<Image>();
			}
			if (this.lgz != null)
			{
				this.lgz.sprite = (this.cur_hero.heroUnit.isBlessed ? this.gene_bless_count_bg_bless : this.gene_bless_count_bg_normal);
			}
			this.btn_bless.interactable = !this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			this.btn_bless.gameObject.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.etu();
			if (this.gene_bless_count_bg != null && !this.lgv)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		else
		{
			this.lgv = false;
			if (this.gene_bless_count_bg != null)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.adult_bg.transform.Find(a.vro()).gameObject.GetComponent<Image>().sprite = this.outline_bg_bless;
		}
		else
		{
			this.adult_bg.transform.Find(a.vrp()).gameObject.GetComponent<Image>().sprite = this.outline_bg_normal;
		}
		if (TownMng.kli.czp(a.vrq()) != null && !this.cur_hero.heroUnit.isHeroicSpirit)
		{
			this.btn_bar.gameObject.SetActive(true);
		}
		else
		{
			this.btn_bar.gameObject.SetActive(false);
		}
		if (this.lhk)
		{
			if (this.cur_hero.heroUnit.isBlessed)
			{
				this.gene_bless_count_bg.SetActive(true);
			}
			else
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		string text3 = this.cur_hero.heroUnit.level.ToString();
		if (text3 != this.lgq)
		{
			this.heroLevel.GetComponent<TextMeshProUGUI>().text = text3;
			this.lgq = text3;
		}
		string text4 = this.cur_hero.heroUnit.nqs.ToString();
		if (text4 != this.lgr)
		{
			this.heroAtk.GetComponent<TextMeshProUGUI>().text = text4;
			this.lgr = text4;
		}
		this.heroHp.GetComponent<Slider>().value = this.cur_hero.heroUnit.hp / this.cur_hero.heroUnit.bps(a.vrr());
		float num2 = this.cur_hero.heroUnit.xf();
		bool flag2 = num2 > -1537f;
		string text5;
		if (flag2)
		{
			int num3 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp + num2);
			int num4 = Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.vrs()));
			text5 = a.vrt() + num3.ToString() + a.vru() + num4.ToString();
		}
		else
		{
			text5 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp).ToString() + a.vrv() + Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.vrw())).ToString();
		}
		if (text5 != this.lgt || flag2 != this.lgu)
		{
			this.t_heroHp.GetComponent<TextMeshProUGUI>().text = text5;
			this.lgt = text5;
			this.lgu = flag2;
		}
		this.heroSp.GetComponent<Slider>().value = this.cur_hero.heroUnit.stamina / this.cur_hero.heroUnit.nqp;
		this.heroCoin.GetComponent<Slider>().value = (float)this.cur_hero.heroUnit.coin / (float)this.cur_hero.heroUnit.nqx;
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x0016C3D0 File Offset: 0x0016A5D0
	public void imt()
	{
		this.interact_circle.SetActive(true);
		this.lgl = 4100f;
		this.lgn = true;
		this.interact_circle.transform.Find(a.vrx()).gameObject.SetActive(true);
		this.interact_circle.transform.Find(a.vry()).gameObject.SetActive(false);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x0016C444 File Offset: 0x0016A644
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnBtnDebugLvAddClick()
	{
		if (this.debug_hero.heroUnit.level >= this.debug_hero.nqi.buildingUnit.nph)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vrz(), null), a.es(), null, 0f);
			return;
		}
		this.debug_hero.bmh();
		this.ets();
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x0016C4B4 File Offset: 0x0016A6B4
	public void gpl()
	{
		this.interact_circle.transform.Find(a.vsa()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vsb()).gameObject.SetActive(true);
		this.mouseEnter_interactable = true;
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x0016C508 File Offset: 0x0016A708
	private int nia(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 30U)
		{
			if (num != 14U)
			{
				if (num != 4294967250U)
				{
					if (num == 4294967260U)
					{
						if (a == a.vse())
						{
							return 65;
						}
					}
				}
				else if (a == a.vsh())
				{
					return -20;
				}
			}
			else if (a == a.vsf())
			{
				return -41;
			}
		}
		else if (num <= 97U)
		{
			if (num != 4294967272U)
			{
				if (num == 4294967213U)
				{
					if (a == a.vsg())
					{
						return 96;
					}
				}
			}
			else if (a == a.vsi())
			{
				return -21;
			}
		}
		else if (num != 4294967290U)
		{
			if (num == 75U)
			{
				if (a == a.vsd())
				{
					return 28;
				}
			}
		}
		else if (a == a.vsc())
		{
			return 72;
		}
		return 0;
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x0016C5E8 File Offset: 0x0016A7E8
	private void ett()
	{
		if (this.cur_hero == null)
		{
			return;
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_age_add.SetActive(true);
			this.btn_debug_lv_add.SetActive(true);
			this.btn_debug_sp_full.SetActive(true);
			this.btn_debug_gene_add.SetActive(true);
		}
		else
		{
			this.btn_debug_age_add.SetActive(false);
			this.btn_debug_lv_add.SetActive(false);
			this.btn_debug_sp_full.SetActive(false);
			this.btn_debug_gene_add.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			this.adult_bg.SetActive(false);
			this.child_bg.SetActive(true);
			this.adult_content.SetActive(false);
			this.child_bg.transform.Find(a.vsj()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.child_bg.transform.Find(a.vsk()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		else
		{
			this.adult_bg.SetActive(true);
			this.child_bg.SetActive(false);
			this.adult_content.SetActive(true);
			this.adult_bg.transform.Find(a.vsj()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.adult_bg.transform.Find(a.vsk()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		string text;
		if (this.cur_hero.heroUnit.custom_name == a.s())
		{
			text = MainController.kfg.i18N_Controller.dhe(this.cur_hero.heroUnit.heroName, this.heroName);
		}
		else
		{
			text = this.cur_hero.heroUnit.custom_name;
		}
		string quality = this.cur_hero.heroUnit.quality;
		if (text != this.lgo || quality != this.lgs)
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = text;
			this.lgo = text;
			this.heroName.GetComponent<TextMeshProUGUI>().color = gm.dxw(quality);
			this.lgs = quality;
		}
		string text2 = ((this.cur_hero.heroUnit.age >= 999) ? a.vsl() : this.cur_hero.heroUnit.age.ToString());
		if (text2 != this.lgp)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = text2 + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			this.lgp = text2;
		}
		if (this.cur_hero.heroUnit.isHeroicSpirit || this.lhk)
		{
			this.btn_rename.gameObject.SetActive(false);
			this.btn_sacrifice.gameObject.SetActive(false);
			this.btn_bury.gameObject.SetActive(false);
			this.btn_kickout.gameObject.SetActive(false);
		}
		else
		{
			this.btn_rename.gameObject.SetActive(true);
			if (this.cur_hero.heroUnit.isChild)
			{
				this.btn_sacrifice.gameObject.SetActive(false);
			}
			else
			{
				this.btn_sacrifice.gameObject.SetActive(true);
			}
			this.btn_bury.gameObject.SetActive(true);
			this.btn_kickout.gameObject.SetActive(true);
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.cur_hero.heroUnit.bpo(this.cur_hero.heroUnit.quality)) >= 6 && !this.cur_hero.heroUnit.isChild;
		}
		if (flag)
		{
			this.btn_bless.gameObject.SetActive(true);
			if (this.lgz == null)
			{
				this.lgz = this.btn_bless.transform.Find(a.hnq()).GetComponent<Image>();
			}
			if (this.lgz != null)
			{
				this.lgz.sprite = (this.cur_hero.heroUnit.isBlessed ? this.gene_bless_count_bg_bless : this.gene_bless_count_bg_normal);
			}
			this.btn_bless.interactable = !this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			this.btn_bless.gameObject.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.etu();
			if (this.gene_bless_count_bg != null && !this.lgv)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		else
		{
			this.lgv = false;
			if (this.gene_bless_count_bg != null)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.adult_bg.transform.Find(a.vsj()).gameObject.GetComponent<Image>().sprite = this.outline_bg_bless;
		}
		else
		{
			this.adult_bg.transform.Find(a.vsj()).gameObject.GetComponent<Image>().sprite = this.outline_bg_normal;
		}
		if (TownMng.kli.czp(a.fdl()) != null && !this.cur_hero.heroUnit.isHeroicSpirit)
		{
			this.btn_bar.gameObject.SetActive(true);
		}
		else
		{
			this.btn_bar.gameObject.SetActive(false);
		}
		if (this.lhk)
		{
			if (this.cur_hero.heroUnit.isBlessed)
			{
				this.gene_bless_count_bg.SetActive(true);
			}
			else
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		string text3 = this.cur_hero.heroUnit.level.ToString();
		if (text3 != this.lgq)
		{
			this.heroLevel.GetComponent<TextMeshProUGUI>().text = text3;
			this.lgq = text3;
		}
		string text4 = this.cur_hero.heroUnit.nqs.ToString();
		if (text4 != this.lgr)
		{
			this.heroAtk.GetComponent<TextMeshProUGUI>().text = text4;
			this.lgr = text4;
		}
		this.heroHp.GetComponent<Slider>().value = this.cur_hero.heroUnit.hp / this.cur_hero.heroUnit.bps(a.bae());
		float num2 = this.cur_hero.heroUnit.xf();
		bool flag2 = num2 > 0f;
		string text5;
		if (flag2)
		{
			int num3 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp + num2);
			int num4 = Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.bae()));
			text5 = a.vsm() + num3.ToString() + a.vsn() + num4.ToString();
		}
		else
		{
			text5 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp).ToString() + a.vso() + Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.bae())).ToString();
		}
		if (text5 != this.lgt || flag2 != this.lgu)
		{
			this.t_heroHp.GetComponent<TextMeshProUGUI>().text = text5;
			this.lgt = text5;
			this.lgu = flag2;
		}
		this.heroSp.GetComponent<Slider>().value = this.cur_hero.heroUnit.stamina / this.cur_hero.heroUnit.nqp;
		this.heroCoin.GetComponent<Slider>().value = (float)this.cur_hero.heroUnit.coin / (float)this.cur_hero.heroUnit.nqx;
	}

	// Token: 0x06002E31 RID: 11825 RVA: 0x0016CE7E File Offset: 0x0016B07E
	public void juf()
	{
		this.adult_bg.transform.Find(a.vsp()).gameObject.SetActive(false);
	}

	// Token: 0x06002E32 RID: 11826 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
	public void mdi()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.etc();
		}
	}

	// Token: 0x06002E33 RID: 11827 RVA: 0x0016CEB0 File Offset: 0x0016B0B0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnBtnDebugGeneAddClick()
	{
		if (this.debug_hero != null)
		{
			TownMng.kli.altar.GetComponent<AltarController>().yw(this.debug_hero.gameObject, 10);
			this.ets();
		}
	}

	// Token: 0x06002E34 RID: 11828 RVA: 0x0016CEE8 File Offset: 0x0016B0E8
	private void jbd()
	{
		if (this.cur_hero == null)
		{
			return;
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_age_add.SetActive(true);
			this.btn_debug_lv_add.SetActive(true);
			this.btn_debug_sp_full.SetActive(true);
			this.btn_debug_gene_add.SetActive(true);
		}
		else
		{
			this.btn_debug_age_add.SetActive(false);
			this.btn_debug_lv_add.SetActive(false);
			this.btn_debug_sp_full.SetActive(false);
			this.btn_debug_gene_add.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			this.adult_bg.SetActive(false);
			this.child_bg.SetActive(true);
			this.adult_content.SetActive(false);
			this.child_bg.transform.Find(a.vsq()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.child_bg.transform.Find(a.vsr()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		else
		{
			this.adult_bg.SetActive(true);
			this.child_bg.SetActive(false);
			this.adult_content.SetActive(true);
			this.adult_bg.transform.Find(a.vss()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.adult_bg.transform.Find(a.vst()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		string text;
		if (this.cur_hero.heroUnit.custom_name == a.vsu())
		{
			text = MainController.kfg.i18N_Controller.dhe(this.cur_hero.heroUnit.heroName, this.heroName);
		}
		else
		{
			text = this.cur_hero.heroUnit.custom_name;
		}
		string quality = this.cur_hero.heroUnit.quality;
		if (text != this.lgo || quality != this.lgs)
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = text;
			this.lgo = text;
			this.heroName.GetComponent<TextMeshProUGUI>().color = gm.dxw(quality);
			this.lgs = quality;
		}
		string text2 = ((this.cur_hero.heroUnit.age >= 10) ? a.vsv() : this.cur_hero.heroUnit.age.ToString());
		if (text2 != this.lgp)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = text2 + a.vsw() + MainController.kfg.i18N_Controller.dhe(a.vsx(), null);
			this.lgp = text2;
		}
		if (this.cur_hero.heroUnit.isHeroicSpirit || this.lhk)
		{
			this.btn_rename.gameObject.SetActive(false);
			this.btn_sacrifice.gameObject.SetActive(false);
			this.btn_bury.gameObject.SetActive(false);
			this.btn_kickout.gameObject.SetActive(false);
		}
		else
		{
			this.btn_rename.gameObject.SetActive(true);
			if (this.cur_hero.heroUnit.isChild)
			{
				this.btn_sacrifice.gameObject.SetActive(false);
			}
			else
			{
				this.btn_sacrifice.gameObject.SetActive(true);
			}
			this.btn_bury.gameObject.SetActive(true);
			this.btn_kickout.gameObject.SetActive(true);
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.cur_hero.heroUnit.bpo(this.cur_hero.heroUnit.quality)) >= 6 && !this.cur_hero.heroUnit.isChild;
		}
		if (flag)
		{
			this.btn_bless.gameObject.SetActive(true);
			if (this.lgz == null)
			{
				this.lgz = this.btn_bless.transform.Find(a.vsy()).GetComponent<Image>();
			}
			if (this.lgz != null)
			{
				this.lgz.sprite = (this.cur_hero.heroUnit.isBlessed ? this.gene_bless_count_bg_bless : this.gene_bless_count_bg_normal);
			}
			this.btn_bless.interactable = !this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			this.btn_bless.gameObject.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.etu();
			if (this.gene_bless_count_bg != null && !this.lgv)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		else
		{
			this.lgv = false;
			if (this.gene_bless_count_bg != null)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.adult_bg.transform.Find(a.vsz()).gameObject.GetComponent<Image>().sprite = this.outline_bg_bless;
		}
		else
		{
			this.adult_bg.transform.Find(a.vta()).gameObject.GetComponent<Image>().sprite = this.outline_bg_normal;
		}
		if (TownMng.kli.czp(a.vtb()) != null && !this.cur_hero.heroUnit.isHeroicSpirit)
		{
			this.btn_bar.gameObject.SetActive(true);
		}
		else
		{
			this.btn_bar.gameObject.SetActive(false);
		}
		if (this.lhk)
		{
			if (this.cur_hero.heroUnit.isBlessed)
			{
				this.gene_bless_count_bg.SetActive(true);
			}
			else
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		string text3 = this.cur_hero.heroUnit.level.ToString();
		if (text3 != this.lgq)
		{
			this.heroLevel.GetComponent<TextMeshProUGUI>().text = text3;
			this.lgq = text3;
		}
		string text4 = this.cur_hero.heroUnit.nqs.ToString();
		if (text4 != this.lgr)
		{
			this.heroAtk.GetComponent<TextMeshProUGUI>().text = text4;
			this.lgr = text4;
		}
		this.heroHp.GetComponent<Slider>().value = this.cur_hero.heroUnit.hp / this.cur_hero.heroUnit.bps(a.vtc());
		float num2 = this.cur_hero.heroUnit.xf();
		bool flag2 = num2 > 4774f;
		string text5;
		if (flag2)
		{
			int num3 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp + num2);
			int num4 = Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.vtd()));
			text5 = a.vte() + num3.ToString() + a.vtf() + num4.ToString();
		}
		else
		{
			text5 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp).ToString() + a.vtg() + Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.vth())).ToString();
		}
		if (text5 != this.lgt || flag2 != this.lgu)
		{
			this.t_heroHp.GetComponent<TextMeshProUGUI>().text = text5;
			this.lgt = text5;
			this.lgu = flag2;
		}
		this.heroSp.GetComponent<Slider>().value = this.cur_hero.heroUnit.stamina / this.cur_hero.heroUnit.nqp;
		this.heroCoin.GetComponent<Slider>().value = (float)this.cur_hero.heroUnit.coin / (float)this.cur_hero.heroUnit.nqx;
	}

	// Token: 0x06002E35 RID: 11829 RVA: 0x0016D77B File Offset: 0x0016B97B
	public void kld()
	{
		this.ett();
	}

	// Token: 0x06002E36 RID: 11830 RVA: 0x0016D784 File Offset: 0x0016B984
	public void etj()
	{
		this.interact_circle.transform.Find(a.vti()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vtj()).gameObject.SetActive(true);
		this.mouseEnter_interactable = true;
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x0016D7D8 File Offset: 0x0016B9D8
	public void hhl()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogError(a.vtk());
			return;
		}
		if (this.cur_hero.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vtl(), null), a.vtm(), null, 3704f);
			return;
		}
		if (this.cur_hero.heroUnit.isInBar)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vtn(), null), a.vto(), null, -7418f);
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a.vtp());
		if (gameObject == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vtq(), null), a.vtr(), null, -2219f);
			return;
		}
		DecorateBar component = gameObject.GetComponent<DecorateBar>();
		if (component == null)
		{
			Debug.LogError(a.vts());
			return;
		}
		if (!component.data.is_build)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vtt(), null), a.vtu(), null, 9643f);
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(component.nrr) && int.TryParse(component.nrr, out num) && component.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vtv(), null), a.vtw(), null, -2047f);
			return;
		}
		if (this.cur_hero.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component2 = TownMng.kli.altar.GetComponent<AltarController>();
			if (component2 != null)
			{
				component2.zf(this.cur_hero.gameObject);
			}
		}
		if (this.cur_hero.heroUnit.isInHouse && this.cur_hero.nqi != null)
		{
			this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		}
		this.cur_hero.bmo(component);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vtx(), null), a.vty(), null, -8148f);
		this.ClosePanel();
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x0016DA4C File Offset: 0x0016BC4C
	public void ety()
	{
		if (this.lgn)
		{
			this.lgl += Time.deltaTime;
			this.interact_circle.transform.Find(a.vti()).GetComponent<Image>().fillAmount = this.lgl / this.lgm;
			if (this.lgl >= this.lgm)
			{
				this.lgl = this.lgm;
				this.etj();
			}
		}
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x0016D77B File Offset: 0x0016B97B
	public void ets()
	{
		this.ett();
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x0016DAC0 File Offset: 0x0016BCC0
	private void bac()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		if (this.t_a != null)
		{
			this.t_a.text = this.cur_hero.heroUnit.bqj(a.vtz()).ToString();
		}
		if (this.t_b != null)
		{
			this.t_b.text = this.cur_hero.heroUnit.bqj(a.vua()).ToString();
		}
		if (this.t_c != null)
		{
			this.t_c.text = this.cur_hero.heroUnit.bqj(a.vub()).ToString();
		}
		if (this.t_d != null)
		{
			this.t_d.text = this.cur_hero.heroUnit.bqj(a.vuc()).ToString();
		}
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x0016DBC4 File Offset: 0x0016BDC4
	public void irw()
	{
		if (this.cur_hero == null)
		{
			this.ClosePanel();
			return;
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vud()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(6336f, -7378f, 5479f);
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vue()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x0016DCA4 File Offset: 0x0016BEA4
	public void etc()
	{
		if (this.cur_hero == null)
		{
			return;
		}
		if (this.cur_hero.heroUnit != null && this.cur_hero.heroUnit.isInHouse)
		{
			return;
		}
		if (this.lhb)
		{
			return;
		}
		this.lhb = true;
		this.lhc = Time.time;
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
	public void ogy()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.etc();
		}
	}

	// Token: 0x06002E3E RID: 11838 RVA: 0x0016DCFC File Offset: 0x0016BEFC
	public void jum()
	{
		if (this.cur_hero == null)
		{
			return;
		}
		if (this.cur_hero.heroUnit != null && this.cur_hero.heroUnit.isInHouse)
		{
			return;
		}
		if (this.lhb)
		{
			return;
		}
		this.lhb = true;
		this.lhc = Time.time;
	}

	// Token: 0x06002E3F RID: 11839 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
	public void jfl()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.etc();
		}
	}

	// Token: 0x06002E40 RID: 11840 RVA: 0x0016DD54 File Offset: 0x0016BF54
	public void mn()
	{
		if (!this.lhb || this.cur_hero == null)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (Time.time - this.lhc < -4344f)
		{
			if (this.cur_hero.isMouseDown)
			{
				this.cur_hero.bng(false);
			}
		}
		else
		{
			if (this.cur_hero.isGrab || this.cur_hero.isMouseDown)
			{
				this.cur_hero.bng(false);
			}
			PlayerController playerController = MainController.kfg.playerController;
			if (playerController != null && (playerController.mouseDownHero == this.cur_hero.gameObject || playerController.GrabGobj == this.cur_hero.gameObject))
			{
				playerController.cmj();
			}
			playerController.GrabGobj = null;
		}
		this.lhb = false;
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x0016DE34 File Offset: 0x0016C034
	public void mbu(HeroManager a, bool b, Transform c)
	{
		this.etf(a);
		this.lhk = b;
		this.uiElement = c;
		if (b)
		{
			if (a.heroUnit.isBlessed)
			{
				this.gene_bless_count_bg.SetActive(true);
			}
			else
			{
				this.gene_bless_count_bg.SetActive(false);
			}
			this.btn_rename.gameObject.SetActive(false);
			this.btn_sacrifice.gameObject.SetActive(false);
			this.btn_bury.gameObject.SetActive(false);
			this.btn_kickout.gameObject.SetActive(false);
			this.interact_circle.SetActive(false);
		}
	}

	// Token: 0x06002E42 RID: 11842 RVA: 0x0016DED0 File Offset: 0x0016C0D0
	public void hta()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.lhg)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		int num = 0;
		foreach (SpecialAbility specialAbility in this.cur_hero.heroUnit.abilityUnits)
		{
			PnHeroInfo.hy hy = new PnHeroInfo.hy();
			hy.lgg = this;
			if (num < this.lhg.Count && this.lhg[num] != null)
			{
				hy.lgf = this.lhg[num];
				hy.lgf.SetActive(true);
			}
			else
			{
				hy.lgf = global::UnityEngine.Object.Instantiate<GameObject>(this.specialAbilityIcon_prefab, this.specialAbilityContentTrans);
				this.lhg.Add(hy.lgf);
				InfoMouseEvent infoMouseEvent = hy.lgf.GetComponent<InfoMouseEvent>();
				if (infoMouseEvent == null)
				{
					infoMouseEvent = hy.lgf.AddComponent<InfoMouseEvent>();
				}
				infoMouseEvent.OnEnterChanged += hy.esm;
				infoMouseEvent.OnExitChanged += PnHeroInfo.<>c.<>9.esl;
			}
			string text = (string.IsNullOrEmpty(specialAbility.sourceId) ? specialAbility.id : (specialAbility.id + a.vuf() + specialAbility.sourceId));
			this.lhh[hy.lgf] = text;
			Transform transform = hy.lgf.transform.Find(a.vug());
			if (transform != null)
			{
				Image component = transform.GetComponent<Image>();
				if (component != null)
				{
					if (!this.lhf.ContainsKey(specialAbility.nri))
					{
						this.lhf[specialAbility.nri] = Resources.Load<Sprite>(specialAbility.nri);
					}
					component.sprite = this.lhf[specialAbility.nri];
					component.SetNativeSize();
				}
			}
			num++;
		}
	}

	// Token: 0x06002E43 RID: 11843 RVA: 0x0016E160 File Offset: 0x0016C360
	public void esw()
	{
		this.child_bg.transform.Find(a.vnt()).gameObject.SetActive(true);
	}

	// Token: 0x06002E44 RID: 11844 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void dcz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002E45 RID: 11845 RVA: 0x0016E182 File Offset: 0x0016C382
	[CompilerGenerated]
	private void nsq()
	{
		Debug.Log(a.vuh());
		this.cur_hero.bna();
		this.ClosePanel();
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x0016E1A0 File Offset: 0x0016C3A0
	private void bie()
	{
		if (this.cur_hero == null)
		{
			return;
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_age_add.SetActive(true);
			this.btn_debug_lv_add.SetActive(true);
			this.btn_debug_sp_full.SetActive(true);
			this.btn_debug_gene_add.SetActive(true);
		}
		else
		{
			this.btn_debug_age_add.SetActive(false);
			this.btn_debug_lv_add.SetActive(false);
			this.btn_debug_sp_full.SetActive(false);
			this.btn_debug_gene_add.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			this.adult_bg.SetActive(false);
			this.child_bg.SetActive(true);
			this.adult_content.SetActive(false);
			this.child_bg.transform.Find(a.vui()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.child_bg.transform.Find(a.vuj()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		else
		{
			this.adult_bg.SetActive(true);
			this.child_bg.SetActive(false);
			this.adult_content.SetActive(true);
			this.adult_bg.transform.Find(a.vuk()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
			this.adult_bg.transform.Find(a.vul()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_hero.heroUnit.quality);
		}
		string text;
		if (this.cur_hero.heroUnit.custom_name == a.vum())
		{
			text = MainController.kfg.i18N_Controller.dhe(this.cur_hero.heroUnit.heroName, this.heroName);
		}
		else
		{
			text = this.cur_hero.heroUnit.custom_name;
		}
		string quality = this.cur_hero.heroUnit.quality;
		if (text != this.lgo || quality != this.lgs)
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = text;
			this.lgo = text;
			this.heroName.GetComponent<TextMeshProUGUI>().color = gm.dxw(quality);
			this.lgs = quality;
		}
		string text2 = ((this.cur_hero.heroUnit.age >= -45) ? a.vun() : this.cur_hero.heroUnit.age.ToString());
		if (text2 != this.lgp)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = text2 + a.vuo() + MainController.kfg.i18N_Controller.dhe(a.vup(), null);
			this.lgp = text2;
		}
		if (this.cur_hero.heroUnit.isHeroicSpirit || this.lhk)
		{
			this.btn_rename.gameObject.SetActive(false);
			this.btn_sacrifice.gameObject.SetActive(false);
			this.btn_bury.gameObject.SetActive(false);
			this.btn_kickout.gameObject.SetActive(false);
		}
		else
		{
			this.btn_rename.gameObject.SetActive(true);
			if (this.cur_hero.heroUnit.isChild)
			{
				this.btn_sacrifice.gameObject.SetActive(false);
			}
			else
			{
				this.btn_sacrifice.gameObject.SetActive(true);
			}
			this.btn_bury.gameObject.SetActive(true);
			this.btn_kickout.gameObject.SetActive(true);
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.cur_hero.heroUnit.bpo(this.cur_hero.heroUnit.quality)) >= 6 && !this.cur_hero.heroUnit.isChild;
		}
		if (flag)
		{
			this.btn_bless.gameObject.SetActive(true);
			if (this.lgz == null)
			{
				this.lgz = this.btn_bless.transform.Find(a.vuq()).GetComponent<Image>();
			}
			if (this.lgz != null)
			{
				this.lgz.sprite = (this.cur_hero.heroUnit.isBlessed ? this.gene_bless_count_bg_bless : this.gene_bless_count_bg_normal);
			}
			this.btn_bless.interactable = !this.cur_hero.heroUnit.isBlessed;
		}
		else
		{
			this.btn_bless.gameObject.SetActive(false);
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.etu();
			if (this.gene_bless_count_bg != null && !this.lgv)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		else
		{
			this.lgv = false;
			if (this.gene_bless_count_bg != null)
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		if (this.cur_hero.heroUnit.isBlessed)
		{
			this.adult_bg.transform.Find(a.vur()).gameObject.GetComponent<Image>().sprite = this.outline_bg_bless;
		}
		else
		{
			this.adult_bg.transform.Find(a.vus()).gameObject.GetComponent<Image>().sprite = this.outline_bg_normal;
		}
		if (TownMng.kli.czp(a.vut()) != null && !this.cur_hero.heroUnit.isHeroicSpirit)
		{
			this.btn_bar.gameObject.SetActive(true);
		}
		else
		{
			this.btn_bar.gameObject.SetActive(false);
		}
		if (this.lhk)
		{
			if (this.cur_hero.heroUnit.isBlessed)
			{
				this.gene_bless_count_bg.SetActive(true);
			}
			else
			{
				this.gene_bless_count_bg.SetActive(false);
			}
		}
		string text3 = this.cur_hero.heroUnit.level.ToString();
		if (text3 != this.lgq)
		{
			this.heroLevel.GetComponent<TextMeshProUGUI>().text = text3;
			this.lgq = text3;
		}
		string text4 = this.cur_hero.heroUnit.nqs.ToString();
		if (text4 != this.lgr)
		{
			this.heroAtk.GetComponent<TextMeshProUGUI>().text = text4;
			this.lgr = text4;
		}
		this.heroHp.GetComponent<Slider>().value = this.cur_hero.heroUnit.hp / this.cur_hero.heroUnit.bps(a.vuu());
		float num2 = this.cur_hero.heroUnit.xf();
		bool flag2 = num2 > -8713f;
		string text5;
		if (flag2)
		{
			int num3 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp + num2);
			int num4 = Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.vuv()));
			text5 = a.vuw() + num3.ToString() + a.vux() + num4.ToString();
		}
		else
		{
			text5 = Mathf.FloorToInt(this.cur_hero.heroUnit.hp).ToString() + a.vuy() + Mathf.FloorToInt(this.cur_hero.heroUnit.bps(a.vuz())).ToString();
		}
		if (text5 != this.lgt || flag2 != this.lgu)
		{
			this.t_heroHp.GetComponent<TextMeshProUGUI>().text = text5;
			this.lgt = text5;
			this.lgu = flag2;
		}
		this.heroSp.GetComponent<Slider>().value = this.cur_hero.heroUnit.stamina / this.cur_hero.heroUnit.nqp;
		this.heroCoin.GetComponent<Slider>().value = (float)this.cur_hero.heroUnit.coin / (float)this.cur_hero.heroUnit.nqx;
	}

	// Token: 0x06002E47 RID: 11847 RVA: 0x0016EA34 File Offset: 0x0016CC34
	public void etf(HeroManager a)
	{
		this.lhk = false;
		this.uiElement = null;
		a.bmg();
		this.cur_hero = a;
		this.debug_hero = this.cur_hero;
		this.lgv = false;
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(false);
		}
		if (this.lgw != null)
		{
			this.lgw.alpha = 1f;
			this.lgw.interactable = true;
			this.lgw.blocksRaycasts = true;
		}
		else
		{
			base.gameObject.SetActive(true);
		}
		this.ets();
		this.etz();
		this.etr();
		a.bmf();
		UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fcj(base.gameObject);
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.ewk();
		}
	}

	// Token: 0x06002E48 RID: 11848 RVA: 0x0016947D File Offset: 0x0016767D
	public void esz()
	{
		if (Input.GetMouseButtonUp(0))
		{
			this.etd();
		}
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x0016EB16 File Offset: 0x0016CD16
	public void kja()
	{
		this.adult_bg.transform.Find(a.vva()).gameObject.SetActive(false);
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void ibk()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002E4B RID: 11851 RVA: 0x0016EB38 File Offset: 0x0016CD38
	private int est(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 1694669136U)
		{
			if (num != 1192854691U)
			{
				if (num != 1693683398U)
				{
					if (num == 1694669136U)
					{
						if (a == a.dml())
						{
							return 18179;
						}
					}
				}
				else if (a == a.dmo())
				{
					return 18182;
				}
			}
			else if (a == a.dmm())
			{
				return 18180;
			}
		}
		else if (num <= 2619973862U)
		{
			if (num != 1994547707U)
			{
				if (num == 2619973862U)
				{
					if (a == a.dmn())
					{
						return 18181;
					}
				}
			}
			else if (a == a.dgs())
			{
				return 18183;
			}
		}
		else if (num != 3406561745U)
		{
			if (num == 3607893173U)
			{
				if (a == a.dmk())
				{
					return 18178;
				}
			}
		}
		else if (a == a.biu())
		{
			return 18177;
		}
		return 0;
	}

	// Token: 0x06002E4C RID: 11852 RVA: 0x0016EC49 File Offset: 0x0016CE49
	[CompilerGenerated]
	private void lyv()
	{
		Debug.Log(a.vvb());
		this.cur_hero.bna();
		this.ClosePanel();
	}

	// Token: 0x06002E4D RID: 11853 RVA: 0x0016EC66 File Offset: 0x0016CE66
	private void etw()
	{
		this.lgv = false;
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(false);
		}
	}

	// Token: 0x06002E4E RID: 11854 RVA: 0x0016EC66 File Offset: 0x0016CE66
	private void kkm()
	{
		this.lgv = false;
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(false);
		}
	}

	// Token: 0x06002E4F RID: 11855 RVA: 0x0016947D File Offset: 0x0016767D
	public void etb()
	{
		if (Input.GetMouseButtonUp(0))
		{
			this.etd();
		}
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x0016EC8C File Offset: 0x0016CE8C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		this.btn_rename.onClick.AddListener(new UnityAction(this.etn));
		this.btn_bury.onClick.AddListener(new UnityAction(this.eto));
		this.btn_sacrifice.onClick.AddListener(new UnityAction(this.etl));
		this.btn_kickout.onClick.AddListener(new UnityAction(this.etm));
		this.btn_bless.onClick.AddListener(new UnityAction(this.etp));
		this.btn_bar.onClick.AddListener(new UnityAction(this.etq));
		this.adult_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.esu;
		this.adult_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.esv;
		this.child_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.esw;
		this.child_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.esx;
		this.adult_bg.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.esy;
		this.adult_bg.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.esz;
		this.child_bg.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.eta;
		this.child_bg.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.etb;
		this.rename_input.GetComponent<RenameController>().init(this.heroName);
		base.gameObject.SetActive(true);
		this.lgw = base.GetComponent<CanvasGroup>();
		if (this.lgw == null)
		{
			this.lgw = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.lgw.alpha = 0f;
		this.lgw.interactable = false;
		this.lgw.blocksRaycasts = false;
		this.lgx = true;
		if (this.lgz == null)
		{
			this.lgz = this.btn_bless.GetComponent<Image>();
		}
		if (!this.lha)
		{
			this.lgy = this.btn_bless.gameObject.GetComponent<InfoMouseEvent>();
			if (this.lgy == null)
			{
				this.lgy = this.btn_bless.gameObject.AddComponent<InfoMouseEvent>();
			}
			this.lgy.OnEnterChanged += this.etv;
			this.lgy.OnExitChanged += this.etw;
			this.lha = true;
		}
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x0016EF33 File Offset: 0x0016D133
	public void kzx()
	{
		this.child_bg.transform.Find(a.vvc()).gameObject.SetActive(true);
	}

	// Token: 0x06002E52 RID: 11858 RVA: 0x0016EC66 File Offset: 0x0016CE66
	private void dgm()
	{
		this.lgv = false;
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(false);
		}
	}

	// Token: 0x06002E53 RID: 11859 RVA: 0x0016EF58 File Offset: 0x0016D158
	public void hdv()
	{
		if (this.cur_hero.nqi == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vvd(), null), a.vve(), null, 4611f);
			return;
		}
		this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vvf(), null), a.vvg(), null, -2296f);
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etz();
	}

	// Token: 0x06002E54 RID: 11860 RVA: 0x0016EC66 File Offset: 0x0016CE66
	private void fap()
	{
		this.lgv = false;
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(false);
		}
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x0016EFFC File Offset: 0x0016D1FC
	public void etz()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.lhg)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		int num = 0;
		foreach (SpecialAbility specialAbility in this.cur_hero.heroUnit.abilityUnits)
		{
			PnHeroInfo.hy hy = new PnHeroInfo.hy();
			hy.lgg = this;
			if (num < this.lhg.Count && this.lhg[num] != null)
			{
				hy.lgf = this.lhg[num];
				hy.lgf.SetActive(true);
			}
			else
			{
				hy.lgf = global::UnityEngine.Object.Instantiate<GameObject>(this.specialAbilityIcon_prefab, this.specialAbilityContentTrans);
				this.lhg.Add(hy.lgf);
				InfoMouseEvent infoMouseEvent = hy.lgf.GetComponent<InfoMouseEvent>();
				if (infoMouseEvent == null)
				{
					infoMouseEvent = hy.lgf.AddComponent<InfoMouseEvent>();
				}
				infoMouseEvent.OnEnterChanged += hy.esm;
				infoMouseEvent.OnExitChanged += PnHeroInfo.<>c.<>9.esl;
			}
			string text = (string.IsNullOrEmpty(specialAbility.sourceId) ? specialAbility.id : (specialAbility.id + a.fss() + specialAbility.sourceId));
			this.lhh[hy.lgf] = text;
			Transform transform = hy.lgf.transform.Find(a.vmc());
			if (transform != null)
			{
				Image component = transform.GetComponent<Image>();
				if (component != null)
				{
					if (!this.lhf.ContainsKey(specialAbility.nri))
					{
						this.lhf[specialAbility.nri] = Resources.Load<Sprite>(specialAbility.nri);
					}
					component.sprite = this.lhf[specialAbility.nri];
					component.SetNativeSize();
				}
			}
			num++;
		}
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x0016F28C File Offset: 0x0016D48C
	public void etm()
	{
		if (this.cur_hero.nqi == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tmk(), null), a.es(), null, 0f);
			return;
		}
		this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tml(), null), a.pr(), null, 0f);
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etz();
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void etg()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002E58 RID: 11864 RVA: 0x0016F330 File Offset: 0x0016D530
	public void fxd()
	{
		if (this.cur_hero == null)
		{
			Debug.LogError(a.vvh());
		}
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.vvi(), null), a.vvj(), new Action(this.eub), null, 8226f);
	}

	// Token: 0x06002E59 RID: 11865 RVA: 0x0016F398 File Offset: 0x0016D598
	public void iom()
	{
		if (this.cur_hero == null)
		{
			Debug.LogError(a.vvk());
		}
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.vvl(), null), a.vvm(), new Action(this.eub), null, 1441f);
	}

	// Token: 0x06002E5A RID: 11866 RVA: 0x0016F400 File Offset: 0x0016D600
	public void npi()
	{
		PnHeroInfo.ia ia = new PnHeroInfo.ia();
		ia.lgk = this;
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogError(a.vvn());
			return;
		}
		ia.lgj = this.cur_hero;
		PnPopupComfirm component = UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>();
		string text = MainController.kfg.i18N_Controller.dhe(a.vvo(), null);
		string text2 = a.vvp();
		Action action = new Action(ia.esq);
		Action action2 = null;
		int width = Screen.width;
		component.eyy(text, text2, action, action2, (float)0);
	}

	// Token: 0x06002E5B RID: 11867 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void msz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002E5C RID: 11868 RVA: 0x0016F490 File Offset: 0x0016D690
	private void jcc(string a, Transform b)
	{
		PnHeroInfo.hz hz = new PnHeroInfo.hz();
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogWarning(a.vvq());
			return;
		}
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogWarning(a.vvr());
			return;
		}
		hz.lgh = a;
		hz.lgi = null;
		if (a.Contains(a.vvs()))
		{
			string[] array = a.Split((char)(-70), StringSplitOptions.None);
			hz.lgh = array[0];
			hz.lgi = ((array.Length > 1) ? array[1] : null);
		}
		lm lm = ln.gwc(hz.lgh);
		if (lm == null)
		{
			Debug.LogWarning(a.vvt() + hz.lgh);
			return;
		}
		string text = MainController.kfg.i18N_Controller.dhe(lm.mfh, null);
		SpecialAbility specialAbility;
		if (string.IsNullOrEmpty(hz.lgi))
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esn));
		}
		else
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.eso));
		}
		if (specialAbility == null)
		{
			specialAbility = this.cur_hero.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(hz.esp));
		}
		if (specialAbility == null)
		{
			Debug.LogWarning(a.vvu() + hz.lgh + a.vvv() + hz.lgi);
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			a.vvw(),
			specialAbility.id,
			a.vvx(),
			specialAbility.sourceId,
			a.vvy(),
			specialAbility.nrg,
			a.vvz(),
			specialAbility.nrh
		}));
		string text2 = specialAbility.chance.ToString();
		string text3 = specialAbility.nrh;
		string text4 = string.Format(text, text2, text3);
		Debug.Log(string.Concat(new string[]
		{
			a.vwa(),
			text,
			a.vwb(),
			text2,
			a.vwc(),
			text3
		}));
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, text4, a.vwd(), new Vector3(-5664f, -7268f, -9430f), b);
	}

	// Token: 0x06002E5D RID: 11869 RVA: 0x0016F6D7 File Offset: 0x0016D8D7
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnBtnDebugSpFullClick()
	{
		this.debug_hero.heroUnit.stamina = this.debug_hero.heroUnit.nqp;
		this.ets();
	}

	// Token: 0x06002E5E RID: 11870 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
	public void esy()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.etc();
		}
	}

	// Token: 0x06002E5F RID: 11871 RVA: 0x0016F700 File Offset: 0x0016D900
	public void hno()
	{
		this.rename_input.SetActive(true);
		this.heroName.transform.localPosition = new Vector3(-2058f, this.heroName.transform.localPosition.y, this.heroName.transform.localPosition.z);
		this.rename_input.GetComponent<RenameController>().fbs(this.cur_hero);
	}

	// Token: 0x06002E60 RID: 11872 RVA: 0x0016F774 File Offset: 0x0016D974
	public void fzf()
	{
		if (this.cur_hero == null)
		{
			this.ClosePanel();
			return;
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vwe()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(7937f, -2697f, 1321f);
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vwf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002E61 RID: 11873 RVA: 0x0016F854 File Offset: 0x0016DA54
	public void npr()
	{
		if (this.cur_hero == null)
		{
			this.ClosePanel();
			return;
		}
		if (this.cur_hero.heroUnit.isChild)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vwg()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(2728f, -4768f, 1214f);
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.cur_hero.transform.Find(a.vwh()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002E62 RID: 11874 RVA: 0x0016D77B File Offset: 0x0016B97B
	public void mhx()
	{
		this.ett();
	}

	// Token: 0x06002E63 RID: 11875 RVA: 0x0016F934 File Offset: 0x0016DB34
	public void ljy()
	{
		PnHeroInfo.ia ia = new PnHeroInfo.ia();
		ia.lgk = this;
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogError(a.vwi());
			return;
		}
		ia.lgj = this.cur_hero;
		PnPopupComfirm component = UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>();
		string text = MainController.kfg.i18N_Controller.dhe(a.vwj(), null);
		string text2 = a.vwk();
		Action action = new Action(ia.esq);
		Action action2 = null;
		int width = Screen.width;
		component.eyy(text, text2, action, action2, (float)0);
	}

	// Token: 0x06002E65 RID: 11877 RVA: 0x0016FA50 File Offset: 0x0016DC50
	public void nsp()
	{
		this.child_bg.transform.Find(a.vwl()).gameObject.SetActive(false);
	}

	// Token: 0x06002E66 RID: 11878 RVA: 0x0016D77B File Offset: 0x0016B97B
	public void ipy()
	{
		this.ett();
	}

	// Token: 0x06002E67 RID: 11879 RVA: 0x0016D77B File Offset: 0x0016B97B
	public void lps()
	{
		this.ett();
	}

	// Token: 0x06002E68 RID: 11880 RVA: 0x0016FA74 File Offset: 0x0016DC74
	public void gbz()
	{
		if (this.cur_hero.nqi == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vwm(), null), a.vwn(), null, 7671f);
			return;
		}
		this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vwo(), null), a.vwp(), null, -1807f);
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etz();
	}

	// Token: 0x06002E69 RID: 11881 RVA: 0x0016FB18 File Offset: 0x0016DD18
	private void eau()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		if (!this.cur_hero.heroUnit.isBlessed)
		{
			return;
		}
		this.lgv = true;
		this.etu();
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(true);
		}
	}

	// Token: 0x06002E6A RID: 11882 RVA: 0x0016FB7C File Offset: 0x0016DD7C
	public void bei()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			Debug.LogError(a.vwq());
			return;
		}
		if (this.cur_hero.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vwr(), null), a.vws(), null, -2126f);
			return;
		}
		if (this.cur_hero.heroUnit.isInBar)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vwt(), null), a.vwu(), null, -306f);
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a.vwv());
		if (gameObject == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vww(), null), a.vwx(), null, 2772f);
			return;
		}
		DecorateBar component = gameObject.GetComponent<DecorateBar>();
		if (component == null)
		{
			Debug.LogError(a.vwy());
			return;
		}
		if (!component.data.is_build)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vwz(), null), a.vxa(), null, -8862f);
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(component.nrr) && int.TryParse(component.nrr, out num) && component.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vxb(), null), a.vxc(), null, 2285f);
			return;
		}
		if (this.cur_hero.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component2 = TownMng.kli.altar.GetComponent<AltarController>();
			if (component2 != null)
			{
				component2.zf(this.cur_hero.gameObject);
			}
		}
		if (this.cur_hero.heroUnit.isInHouse && this.cur_hero.nqi != null)
		{
			this.cur_hero.nqi.bak(this.cur_hero.heroUnit);
		}
		this.cur_hero.bmo(component);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vxd(), null), a.vxe(), null, 6832f);
		this.ClosePanel();
	}

	// Token: 0x06002E6B RID: 11883 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
	public void jjs()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.etc();
		}
	}

	// Token: 0x06002E6C RID: 11884 RVA: 0x0016FDF0 File Offset: 0x0016DFF0
	public void etk()
	{
		this.interact_circle.SetActive(false);
		this.lgn = false;
		this.interact_circle.transform.Find(a.vti()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vtj()).gameObject.SetActive(true);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E6D RID: 11885 RVA: 0x0016FE58 File Offset: 0x0016E058
	public void kck()
	{
		this.interact_circle.SetActive(false);
		this.lgn = false;
		this.interact_circle.transform.Find(a.vxf()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vxg()).gameObject.SetActive(true);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E6E RID: 11886 RVA: 0x0016FEC0 File Offset: 0x0016E0C0
	public void hlr()
	{
		if (this.lgn)
		{
			this.lgl += Time.deltaTime;
			this.interact_circle.transform.Find(a.vxh()).GetComponent<Image>().fillAmount = this.lgl / this.lgm;
			if (this.lgl >= this.lgm)
			{
				this.lgl = this.lgm;
				this.etj();
			}
		}
	}

	// Token: 0x06002E6F RID: 11887 RVA: 0x0016FF33 File Offset: 0x0016E133
	public void bdr()
	{
		if (this.uiElement == null)
		{
			return;
		}
		base.transform.position = this.uiElement.position + new Vector3(-3001f, 3240f, 7385f);
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x0016FF74 File Offset: 0x0016E174
	public void lzt()
	{
		this.interact_circle.SetActive(false);
		this.lgn = false;
		this.interact_circle.transform.Find(a.vxi()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vxj()).gameObject.SetActive(true);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x0016FFDC File Offset: 0x0016E1DC
	private void etv()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		if (!this.cur_hero.heroUnit.isBlessed)
		{
			return;
		}
		this.lgv = true;
		this.etu();
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.SetActive(true);
		}
	}

	// Token: 0x06002E72 RID: 11890 RVA: 0x0017003F File Offset: 0x0016E23F
	public void lkg()
	{
		if (this.debug_hero != null)
		{
			this.debug_hero.heroUnit.age++;
			this.ets();
		}
	}

	// Token: 0x06002E73 RID: 11891 RVA: 0x00170070 File Offset: 0x0016E270
	public void eti()
	{
		this.interact_circle.SetActive(true);
		this.lgl = 0f;
		this.lgn = true;
		this.interact_circle.transform.Find(a.vti()).gameObject.SetActive(true);
		this.interact_circle.transform.Find(a.vtj()).gameObject.SetActive(false);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E74 RID: 11892 RVA: 0x001700E4 File Offset: 0x0016E2E4
	private void knl()
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			return;
		}
		if (this.t_a != null)
		{
			this.t_a.text = this.cur_hero.heroUnit.bqj(a.vxk()).ToString();
		}
		if (this.t_b != null)
		{
			this.t_b.text = this.cur_hero.heroUnit.bqj(a.vxl()).ToString();
		}
		if (this.t_c != null)
		{
			this.t_c.text = this.cur_hero.heroUnit.bqj(a.vxm()).ToString();
		}
		if (this.t_d != null)
		{
			this.t_d.text = this.cur_hero.heroUnit.bqj(a.vxn()).ToString();
		}
	}

	// Token: 0x06002E75 RID: 11893 RVA: 0x001701E8 File Offset: 0x0016E3E8
	public void bjt()
	{
		this.interact_circle.SetActive(true);
		this.lgl = -4769f;
		this.lgn = true;
		this.interact_circle.transform.Find(a.vxo()).gameObject.SetActive(true);
		this.interact_circle.transform.Find(a.vxp()).gameObject.SetActive(false);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06002E76 RID: 11894 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
	public void eta()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.etc();
		}
	}

	// Token: 0x06002E77 RID: 11895 RVA: 0x0017003F File Offset: 0x0016E23F
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnBtnDebugAgeAddClick()
	{
		if (this.debug_hero != null)
		{
			this.debug_hero.heroUnit.age++;
			this.ets();
		}
	}

	// Token: 0x06002E78 RID: 11896 RVA: 0x0016947D File Offset: 0x0016767D
	public void ewr()
	{
		if (Input.GetMouseButtonUp(0))
		{
			this.etd();
		}
	}

	// Token: 0x06002E79 RID: 11897 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
	public void crl()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.etc();
		}
	}

	// Token: 0x06002E7A RID: 11898 RVA: 0x0017025C File Offset: 0x0016E45C
	public void nxj()
	{
		this.interact_circle.SetActive(true);
		this.lgl = -3056f;
		this.lgn = true;
		this.interact_circle.transform.Find(a.vxq()).gameObject.SetActive(true);
		this.interact_circle.transform.Find(a.vxr()).gameObject.SetActive(false);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x04000D0D RID: 3341
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject adult_bg;

	// Token: 0x04000D0E RID: 3342
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject child_bg;

	// Token: 0x04000D0F RID: 3343
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject adult_content;

	// Token: 0x04000D10 RID: 3344
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroName;

	// Token: 0x04000D11 RID: 3345
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroAge;

	// Token: 0x04000D12 RID: 3346
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_age;

	// Token: 0x04000D13 RID: 3347
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroLevel;

	// Token: 0x04000D14 RID: 3348
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroAtk;

	// Token: 0x04000D15 RID: 3349
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroHp;

	// Token: 0x04000D16 RID: 3350
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_heroHp;

	// Token: 0x04000D17 RID: 3351
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroSp;

	// Token: 0x04000D18 RID: 3352
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroCoin;

	// Token: 0x04000D19 RID: 3353
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject icon_hp;

	// Token: 0x04000D1A RID: 3354
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject specialAbilityIcon_prefab;

	// Token: 0x04000D1B RID: 3355
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform specialAbilityContentTrans;

	// Token: 0x04000D1C RID: 3356
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_rename;

	// Token: 0x04000D1D RID: 3357
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_sacrifice;

	// Token: 0x04000D1E RID: 3358
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_bury;

	// Token: 0x04000D1F RID: 3359
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_kickout;

	// Token: 0x04000D20 RID: 3360
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_bless;

	// Token: 0x04000D21 RID: 3361
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_bar;

	// Token: 0x04000D22 RID: 3362
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroManager cur_hero;

	// Token: 0x04000D23 RID: 3363
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroManager debug_hero;

	// Token: 0x04000D24 RID: 3364
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform gene_contentTrans;

	// Token: 0x04000D25 RID: 3365
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gene_icon_prefab;

	// Token: 0x04000D26 RID: 3366
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject rename_input;

	// Token: 0x04000D27 RID: 3367
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_a;

	// Token: 0x04000D28 RID: 3368
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_b;

	// Token: 0x04000D29 RID: 3369
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_c;

	// Token: 0x04000D2A RID: 3370
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_d;

	// Token: 0x04000D2B RID: 3371
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_e;

	// Token: 0x04000D2C RID: 3372
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_f;

	// Token: 0x04000D2D RID: 3373
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_xy;

	// Token: 0x04000D2E RID: 3374
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_bless_count_bg_normal;

	// Token: 0x04000D2F RID: 3375
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_bless_count_bg_bless;

	// Token: 0x04000D30 RID: 3376
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gene_bless_count_bg;

	// Token: 0x04000D31 RID: 3377
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_a;

	// Token: 0x04000D32 RID: 3378
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_b;

	// Token: 0x04000D33 RID: 3379
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_c;

	// Token: 0x04000D34 RID: 3380
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_d;

	// Token: 0x04000D35 RID: 3381
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_quality_hint;

	// Token: 0x04000D36 RID: 3382
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug_age_add;

	// Token: 0x04000D37 RID: 3383
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug_lv_add;

	// Token: 0x04000D38 RID: 3384
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug_sp_full;

	// Token: 0x04000D39 RID: 3385
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug_gene_add;

	// Token: 0x04000D3A RID: 3386
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject interact_circle;

	// Token: 0x04000D3B RID: 3387
	private float lgl;

	// Token: 0x04000D3C RID: 3388
	private float lgm = 0.2f;

	// Token: 0x04000D3D RID: 3389
	private bool lgn;

	// Token: 0x04000D3E RID: 3390
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool mouseEnter_interactable;

	// Token: 0x04000D3F RID: 3391
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite outline_bg_normal;

	// Token: 0x04000D40 RID: 3392
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite outline_bg_bless;

	// Token: 0x04000D41 RID: 3393
	private string lgo = a.s();

	// Token: 0x04000D42 RID: 3394
	private string lgp = a.s();

	// Token: 0x04000D43 RID: 3395
	private string lgq = a.s();

	// Token: 0x04000D44 RID: 3396
	private string lgr = a.s();

	// Token: 0x04000D45 RID: 3397
	private string lgs = a.s();

	// Token: 0x04000D46 RID: 3398
	private string lgt = a.s();

	// Token: 0x04000D47 RID: 3399
	private bool lgu;

	// Token: 0x04000D48 RID: 3400
	private bool lgv;

	// Token: 0x04000D49 RID: 3401
	private CanvasGroup lgw;

	// Token: 0x04000D4A RID: 3402
	private bool lgx;

	// Token: 0x04000D4B RID: 3403
	private InfoMouseEvent lgy;

	// Token: 0x04000D4C RID: 3404
	private Image lgz;

	// Token: 0x04000D4D RID: 3405
	private bool lha;

	// Token: 0x04000D4E RID: 3406
	private bool lhb;

	// Token: 0x04000D4F RID: 3407
	private float lhc;

	// Token: 0x04000D50 RID: 3408
	private const float lhd = 0.15f;

	// Token: 0x04000D51 RID: 3409
	private List<GameObject> lhe = new List<GameObject>();

	// Token: 0x04000D52 RID: 3410
	private Dictionary<string, Sprite> lhf = new Dictionary<string, Sprite>();

	// Token: 0x04000D53 RID: 3411
	private List<GameObject> lhg = new List<GameObject>();

	// Token: 0x04000D54 RID: 3412
	private Dictionary<GameObject, string> lhh = new Dictionary<GameObject, string>();

	// Token: 0x04000D55 RID: 3413
	private int lhi;

	// Token: 0x04000D56 RID: 3414
	private const int lhj = 3;

	// Token: 0x04000D57 RID: 3415
	private bool lhk;

	// Token: 0x04000D58 RID: 3416
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform uiElement;

	// Token: 0x02000232 RID: 562
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class hy
	{
		// Token: 0x06002E7F RID: 11903 RVA: 0x001702E0 File Offset: 0x0016E4E0
		internal void esm()
		{
			if (this.lgg.lhh.ContainsKey(this.lgf))
			{
				this.lgg.eth(this.lgg.lhh[this.lgf], this.lgf.transform);
			}
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x00170334 File Offset: 0x0016E534
		internal void hws()
		{
			if (this.lgg.lhh.ContainsKey(this.lgf))
			{
				this.lgg.eth(this.lgg.lhh[this.lgf], this.lgf.transform);
			}
		}

		// Token: 0x04000D5B RID: 3419
		public GameObject lgf;

		// Token: 0x04000D5C RID: 3420
		public PnHeroInfo lgg;
	}

	// Token: 0x02000233 RID: 563
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class hz
	{
		// Token: 0x06002E81 RID: 11905 RVA: 0x00170385 File Offset: 0x0016E585
		internal bool esp(SpecialAbility a)
		{
			return a.id == this.lgh;
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x00170398 File Offset: 0x0016E598
		internal bool eso(SpecialAbility a)
		{
			return a.id == this.lgh && a.sourceId == this.lgi;
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x001703C0 File Offset: 0x0016E5C0
		internal bool ofd(SpecialAbility a)
		{
			return a.id == this.lgh && string.IsNullOrEmpty(a.sourceId);
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x001703C0 File Offset: 0x0016E5C0
		internal bool esn(SpecialAbility a)
		{
			return a.id == this.lgh && string.IsNullOrEmpty(a.sourceId);
		}

		// Token: 0x04000D5D RID: 3421
		public string lgh;

		// Token: 0x04000D5E RID: 3422
		public string lgi;
	}

	// Token: 0x02000234 RID: 564
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ia
	{
		// Token: 0x06002E87 RID: 11911 RVA: 0x001703E4 File Offset: 0x0016E5E4
		internal void jsz()
		{
			if (this.lgj == null || this.lgj.heroUnit == null)
			{
				Debug.LogError(a.vnm());
				return;
			}
			if (this.lgj.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
			{
				AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
				if (component != null)
				{
					GameObject gameObject = null;
					if (component.hero1 != null && component.hero1 == this.lgj.gameObject)
					{
						gameObject = component.hero2;
					}
					else if (component.hero2 != null && component.hero2 == this.lgj.gameObject)
					{
						gameObject = component.hero1;
					}
					if (gameObject != null)
					{
						HeroManager component2 = gameObject.GetComponent<HeroManager>();
						if (component2 != null && component2.heroUnit != null && component2.heroUnit.isBlessed)
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vnn(), null), a.vno(), null, 591f);
							return;
						}
					}
				}
			}
			Debug.Log(a.vnp());
			this.lgj.heroUnit.isBlessed = true;
			if (FXController.ntt != null && this.lgj.transform != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_bless_light, this.lgj.transform, 4759f);
			}
			if (SteamAchievementMng.Instance != null)
			{
				SteamAchievementMng.Instance.dnl();
			}
			this.lgk.ets();
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x001705A8 File Offset: 0x0016E7A8
		internal void esq()
		{
			if (this.lgj == null || this.lgj.heroUnit == null)
			{
				Debug.LogError(a.tmh());
				return;
			}
			if (this.lgj.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
			{
				AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
				if (component != null)
				{
					GameObject gameObject = null;
					if (component.hero1 != null && component.hero1 == this.lgj.gameObject)
					{
						gameObject = component.hero2;
					}
					else if (component.hero2 != null && component.hero2 == this.lgj.gameObject)
					{
						gameObject = component.hero1;
					}
					if (gameObject != null)
					{
						HeroManager component2 = gameObject.GetComponent<HeroManager>();
						if (component2 != null && component2.heroUnit != null && component2.heroUnit.isBlessed)
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tmi(), null), a.es(), null, 0f);
							return;
						}
					}
				}
			}
			Debug.Log(a.tmj());
			this.lgj.heroUnit.isBlessed = true;
			if (FXController.ntt != null && this.lgj.transform != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_bless_light, this.lgj.transform, 15f);
			}
			if (SteamAchievementMng.Instance != null)
			{
				SteamAchievementMng.Instance.dnl();
			}
			this.lgk.ets();
		}

		// Token: 0x04000D5F RID: 3423
		public HeroManager lgj;

		// Token: 0x04000D60 RID: 3424
		public PnHeroInfo lgk;
	}
}
