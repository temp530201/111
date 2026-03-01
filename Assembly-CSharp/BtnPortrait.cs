using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020001F2 RID: 498
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnPortrait : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler
{
	// Token: 0x0600284E RID: 10318 RVA: 0x0014081C File Offset: 0x0013EA1C
	private void egv()
	{
		this.egx();
		if (this.pnBuildingPortrait != null)
		{
			this.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emx(2f);
		}
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x0600284F RID: 10319 RVA: 0x0014087C File Offset: 0x0013EA7C
	private void dnx()
	{
		this.egw();
		if (this.pnBuildingPortrait != null)
		{
			this.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emx(-120f);
		}
		this.egr();
		if (this.target == null)
		{
			return;
		}
		if (this.kzg != null)
		{
			this.fx_finger = FXController.ntt.chc(FXController.ntt.fx_finger, this.kzg.bubbleAnchor);
			if (this.kzj)
			{
				this.egt();
			}
		}
		if (this.kzh != null)
		{
			this.fx_finger = FXController.ntt.chc(FXController.ntt.fx_finger, this.kzh.bubbleAnchor);
		}
		if (!(MainController.kfg.playerController.mouseDownHero != null))
		{
			this.c_GrabHero = null;
			return;
		}
		HeroManager component = MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>();
		if (component != null && !component.heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
			return;
		}
		this.c_GrabHero = null;
	}

	// Token: 0x06002850 RID: 10320 RVA: 0x001409A2 File Offset: 0x0013EBA2
	private void egb()
	{
		this.egr();
		if (this.kzg != null)
		{
			this.kzg.bnd();
		}
	}

	// Token: 0x06002851 RID: 10321 RVA: 0x001409C4 File Offset: 0x0013EBC4
	private void vb()
	{
		if (this.kzg != null && this.kzg.heroUnit != null)
		{
			bool isDead = this.kzg.heroUnit.isDead;
			bool isBlessed = this.kzg.heroUnit.isBlessed;
			if (isDead && !this.CacheDeadState)
			{
				this.egy(true);
				this.CacheDeadState = true;
			}
			else if (!isDead && this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzp != null)
			{
				if (isBlessed && !this.kzo)
				{
					if (this.kzr != null)
					{
						this.kzp.sprite = this.kzr;
					}
					this.kzo = true;
					return;
				}
				if (!isBlessed && this.kzo)
				{
					if (this.kzq != null)
					{
						this.kzp.sprite = this.kzq;
					}
					this.kzo = false;
					return;
				}
			}
		}
		else
		{
			if (this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzo && this.kzp != null && this.kzq != null)
			{
				this.kzp.sprite = this.kzq;
				this.kzo = false;
			}
		}
	}

	// Token: 0x06002852 RID: 10322 RVA: 0x00140B18 File Offset: 0x0013ED18
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseUp()
	{
		if (!this.kzc || this.kzf == null)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (Time.time - this.kzd < 0.16f)
		{
			if (this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
		}
		else
		{
			PlayerController playerController = MainController.kfg.playerController;
			if (this.kzf.isGrab || this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
			if (playerController != null && (playerController.mouseDownHero == this.kzf.gameObject || playerController.GrabGobj == this.kzf.gameObject))
			{
				playerController.cmj();
			}
			playerController.GrabGobj = null;
		}
		this.kzc = false;
		this.kzf = null;
	}

	// Token: 0x06002853 RID: 10323 RVA: 0x00140BFE File Offset: 0x0013EDFE
	private void egw()
	{
		this.highlight.SetActive(true);
	}

	// Token: 0x06002854 RID: 10324 RVA: 0x00140C0C File Offset: 0x0013EE0C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseDown()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.egr();
			if (this.target == null)
			{
				return;
			}
			this.OnClick();
			if (this.kzg != null)
			{
				this.kzc = true;
				this.kzd = Time.time;
				this.kzf = this.kzg;
			}
		}
	}

	// Token: 0x06002855 RID: 10325 RVA: 0x00140C68 File Offset: 0x0013EE68
	public void ntk()
	{
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
		this.egr();
		if (this.target == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ubd(), null), a.ube(), null, 4976f);
			return;
		}
		if (this.kzg != null)
		{
			this.kzg.bnb();
			return;
		}
		if (this.kzh != null)
		{
			this.kzh.bfg();
		}
	}

	// Token: 0x06002856 RID: 10326 RVA: 0x00140D00 File Offset: 0x0013EF00
	private void egr()
	{
		if (this.target != this.kzi)
		{
			this.kzi = this.target;
			if (this.target != null)
			{
				this.kzg = this.target.GetComponent<HeroManager>();
				this.kzh = this.target.GetComponent<EggManager>();
				return;
			}
			this.kzg = null;
			this.kzh = null;
		}
	}

	// Token: 0x06002857 RID: 10327 RVA: 0x001409A2 File Offset: 0x0013EBA2
	private void egq()
	{
		this.egr();
		if (this.kzg != null)
		{
			this.kzg.bnd();
		}
	}

	// Token: 0x06002858 RID: 10328 RVA: 0x00140D6C File Offset: 0x0013EF6C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.egr();
		this.ehb();
		if (this.kzc && this.kzf != null)
		{
			float num = Time.time - this.kzd;
			if (!Input.GetMouseButton(0))
			{
				if (this.kzf.isMouseDown)
				{
					this.kzf.bng(false);
				}
				this.kzc = false;
				this.kzf = null;
				return;
			}
			if (num >= 0.16f)
			{
				if (this.kzf.heroUnit != null && this.kzf.heroUnit.isDead)
				{
					this.kzc = false;
					this.kzf = null;
					return;
				}
				if ((this.kzf.heroUnit == null || !this.kzf.heroUnit.isInHouse) && !this.kzf.isMouseDown)
				{
					this.kzf.bnf(true);
					PlayerController playerController = MainController.kfg.playerController;
					if (playerController != null)
					{
						playerController.mouseDownHero = this.kzf.gameObject;
						if (!this.kzf.heroUnit.isInHouse && !this.kzf.heroUnit.isInBar)
						{
							playerController.GrabGobj = this.kzf.gameObject;
						}
						else if (!this.kzf.heroUnit.isInBar)
						{
							playerController.GrabGobj = this.kzf.gameObject;
						}
					}
					this.kzf.mousePortraitDownTime = Time.time - 0.54f;
				}
			}
		}
		this.kzm += Time.deltaTime;
		if (this.kzm >= 0.1f)
		{
			this.kzm = 0f;
			if (this.kzg != null && this.kzg.heroUnit != null)
			{
				this.kzb.gameObject.SetActive(true);
				this.kza.gameObject.SetActive(true);
				this.kzb.text = this.kzg.heroUnit.level.ToString();
				this.kza.value = this.kzg.heroUnit.hp / this.kzg.heroUnit.bps(a.bae());
				return;
			}
			this.kzb.gameObject.SetActive(false);
			this.kza.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002859 RID: 10329 RVA: 0x00140FCC File Offset: 0x0013F1CC
	private void egu()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		string text = this.kzg.heroUnit.nqy;
		int num = this.gene_content.childCount;
		int num2 = 0;
		foreach (char c in text)
		{
			Transform transform;
			if (num2 < num)
			{
				transform = this.gene_content.GetChild(num2);
				transform.gameObject.SetActive(true);
			}
			else
			{
				transform = global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_content).transform;
				num++;
			}
			transform.Find(a.hnq()).GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ubf() + c.ToString());
			num2++;
		}
		for (int j = num2; j < num; j++)
		{
			this.gene_content.GetChild(j).gameObject.SetActive(false);
		}
	}

	// Token: 0x0600285A RID: 10330 RVA: 0x001410C4 File Offset: 0x0013F2C4
	private void pm()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.egs;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.egv;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.egq;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kza = this.hp_slider_gobj.GetComponent<Slider>();
		this.kzb = this.lv.GetComponent<TextMeshProUGUI>();
		this.egr();
		this.egz();
	}

	// Token: 0x0600285B RID: 10331 RVA: 0x0014118C File Offset: 0x0013F38C
	private void xu()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.egs;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.egv;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.egq;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kza = this.hp_slider_gobj.GetComponent<Slider>();
		this.kzb = this.lv.GetComponent<TextMeshProUGUI>();
		this.egr();
		this.egz();
	}

	// Token: 0x0600285C RID: 10332 RVA: 0x00141254 File Offset: 0x0013F454
	private void lzr()
	{
		if (this.target != this.kzi)
		{
			this.kzi = this.target;
			if (this.target != null)
			{
				this.kzg = this.target.GetComponent<HeroManager>();
				this.kzh = this.target.GetComponent<EggManager>();
				return;
			}
			this.kzg = null;
			this.kzh = null;
		}
	}

	// Token: 0x0600285D RID: 10333 RVA: 0x001412BF File Offset: 0x0013F4BF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x0600285E RID: 10334 RVA: 0x001412EB File Offset: 0x0013F4EB
	public void ego()
	{
		if (this.quality_hint != null)
		{
			this.quality_hint.SetActive(false);
		}
	}

	// Token: 0x0600285F RID: 10335 RVA: 0x00141308 File Offset: 0x0013F508
	private void gsu()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		string text = this.kzg.heroUnit.nqy;
		int num = this.gene_content.childCount;
		int num2 = 0;
		foreach (char c in text)
		{
			Transform transform;
			if (num2 < num)
			{
				transform = this.gene_content.GetChild(num2);
				transform.gameObject.SetActive(true);
			}
			else
			{
				transform = global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_content).transform;
				num++;
			}
			transform.Find(a.ubg()).GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ubh() + c.ToString());
			num2++;
		}
		for (int j = num2; j < num; j++)
		{
			this.gene_content.GetChild(j).gameObject.SetActive(false);
		}
	}

	// Token: 0x06002860 RID: 10336 RVA: 0x001409A2 File Offset: 0x0013EBA2
	private void jfp()
	{
		this.egr();
		if (this.kzg != null)
		{
			this.kzg.bnd();
		}
	}

	// Token: 0x06002861 RID: 10337 RVA: 0x00141400 File Offset: 0x0013F600
	private void egz()
	{
		if (this.quality_frame != null && this.kzp == null)
		{
			this.kzp = this.quality_frame.GetComponent<Image>();
			if (this.kzp != null)
			{
				this.kzq = this.kzp.sprite;
				this.kzr = Resources.Load<Sprite>(a.ubi());
			}
		}
	}

	// Token: 0x06002862 RID: 10338 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnDrag(PointerEventData eventData)
	{
	}

	// Token: 0x06002863 RID: 10339 RVA: 0x0014146C File Offset: 0x0013F66C
	public void egn()
	{
		if (this.quality_hint != null)
		{
			this.quality_hint.SetActive(true);
			if (this.quality_hint_text != null)
			{
				this.egr();
				if (this.kzg != null && this.kzg.heroUnit != null)
				{
					string quality = this.kzg.heroUnit.quality;
					int num = this.egp(quality);
					if (num > 0 && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
					{
						this.quality_hint_text.text = MainController.kfg.i18N_Controller.dhe(num.ToString(), null);
					}
					else
					{
						this.quality_hint_text.text = quality;
					}
					this.quality_hint_text.color = gm.dxw(quality);
					return;
				}
				this.quality_hint_text.text = a.s();
			}
		}
	}

	// Token: 0x06002864 RID: 10340 RVA: 0x0014155C File Offset: 0x0013F75C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.egs;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.egv;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.egq;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kza = this.hp_slider_gobj.GetComponent<Slider>();
		this.kzb = this.lv.GetComponent<TextMeshProUGUI>();
		this.egr();
		this.egz();
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x00141623 File Offset: 0x0013F823
	private void oi()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		this.gene_content.gameObject.SetActive(true);
		this.egu();
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x00141654 File Offset: 0x0013F854
	private void lv()
	{
		if (this.kzg != null && this.kzg.heroUnit != null)
		{
			bool isDead = this.kzg.heroUnit.isDead;
			bool isBlessed = this.kzg.heroUnit.isBlessed;
			if (isDead && !this.CacheDeadState)
			{
				this.egy(true);
				this.CacheDeadState = true;
			}
			else if (!isDead && this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzp != null)
			{
				if (isBlessed && !this.kzo)
				{
					if (this.kzr != null)
					{
						this.kzp.sprite = this.kzr;
					}
					this.kzo = true;
					return;
				}
				if (!isBlessed && this.kzo)
				{
					if (this.kzq != null)
					{
						this.kzp.sprite = this.kzq;
					}
					this.kzo = false;
					return;
				}
			}
		}
		else
		{
			if (this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzo && this.kzp != null && this.kzq != null)
			{
				this.kzp.sprite = this.kzq;
				this.kzo = false;
			}
		}
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x001417A8 File Offset: 0x0013F9A8
	public void bhm()
	{
		if (this.quality_hint != null)
		{
			this.quality_hint.SetActive(true);
			if (this.quality_hint_text != null)
			{
				this.egr();
				if (this.kzg != null && this.kzg.heroUnit != null)
				{
					string quality = this.kzg.heroUnit.quality;
					int num = this.egp(quality);
					if (num > 0 && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
					{
						this.quality_hint_text.text = MainController.kfg.i18N_Controller.dhe(num.ToString(), null);
					}
					else
					{
						this.quality_hint_text.text = quality;
					}
					this.quality_hint_text.color = gm.dxw(quality);
					return;
				}
				this.quality_hint_text.text = a.ubj();
			}
		}
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x00141898 File Offset: 0x0013FA98
	private void ehb()
	{
		if (this.kzg != null && this.kzg.heroUnit != null)
		{
			bool isDead = this.kzg.heroUnit.isDead;
			bool isBlessed = this.kzg.heroUnit.isBlessed;
			if (isDead && !this.CacheDeadState)
			{
				this.egy(true);
				this.CacheDeadState = true;
			}
			else if (!isDead && this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzp != null)
			{
				if (isBlessed && !this.kzo)
				{
					if (this.kzr != null)
					{
						this.kzp.sprite = this.kzr;
					}
					this.kzo = true;
					return;
				}
				if (!isBlessed && this.kzo)
				{
					if (this.kzq != null)
					{
						this.kzp.sprite = this.kzq;
					}
					this.kzo = false;
					return;
				}
			}
		}
		else
		{
			if (this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzo && this.kzp != null && this.kzq != null)
			{
				this.kzp.sprite = this.kzq;
				this.kzo = false;
			}
		}
	}

	// Token: 0x0600286A RID: 10346 RVA: 0x00140BFE File Offset: 0x0013EDFE
	private void ibw()
	{
		this.highlight.SetActive(true);
	}

	// Token: 0x0600286B RID: 10347 RVA: 0x001412BF File Offset: 0x0013F4BF
	private void lbt()
	{
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x0600286C RID: 10348 RVA: 0x001419EC File Offset: 0x0013FBEC
	private void ckd()
	{
		this.egx();
		if (this.pnBuildingPortrait != null)
		{
			this.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emx(-979f);
		}
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x0600286D RID: 10349 RVA: 0x001412BF File Offset: 0x0013F4BF
	private void kre()
	{
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x0600286E RID: 10350 RVA: 0x00141A4C File Offset: 0x0013FC4C
	public void hqd()
	{
		if (this.quality_hint != null)
		{
			this.quality_hint.SetActive(true);
			if (this.quality_hint_text != null)
			{
				this.egr();
				if (this.kzg != null && this.kzg.heroUnit != null)
				{
					string quality = this.kzg.heroUnit.quality;
					int num = this.egp(quality);
					if (num > 0 && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
					{
						this.quality_hint_text.text = MainController.kfg.i18N_Controller.dhe(num.ToString(), null);
					}
					else
					{
						this.quality_hint_text.text = quality;
					}
					this.quality_hint_text.color = gm.dxw(quality);
					return;
				}
				this.quality_hint_text.text = a.ubk();
			}
		}
	}

	// Token: 0x0600286F RID: 10351 RVA: 0x00141B3C File Offset: 0x0013FD3C
	public void lq()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.egr();
			if (this.target == null)
			{
				return;
			}
			this.OnClick();
			if (this.kzg != null)
			{
				this.kzc = true;
				this.kzd = Time.time;
				this.kzf = this.kzg;
			}
		}
	}

	// Token: 0x06002870 RID: 10352 RVA: 0x00141623 File Offset: 0x0013F823
	private void egt()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		this.gene_content.gameObject.SetActive(true);
		this.egu();
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x00141B98 File Offset: 0x0013FD98
	private void mhn()
	{
		this.egx();
		if (this.pnBuildingPortrait != null)
		{
			this.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emx(-2966f);
		}
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x00141BF8 File Offset: 0x0013FDF8
	public void die()
	{
		if (!this.kzc || this.kzf == null)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (Time.time - this.kzd < 4854f)
		{
			if (this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
		}
		else
		{
			PlayerController playerController = MainController.kfg.playerController;
			if (this.kzf.isGrab || this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
			if (playerController != null && (playerController.mouseDownHero == this.kzf.gameObject || playerController.GrabGobj == this.kzf.gameObject))
			{
				playerController.cmj();
			}
			playerController.GrabGobj = null;
		}
		this.kzc = false;
		this.kzf = null;
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x00141CE0 File Offset: 0x0013FEE0
	public void dra()
	{
		if (!this.kzc || this.kzf == null)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (Time.time - this.kzd < 7600f)
		{
			if (this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
		}
		else
		{
			PlayerController playerController = MainController.kfg.playerController;
			if (this.kzf.isGrab || this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
			if (playerController != null && (playerController.mouseDownHero == this.kzf.gameObject || playerController.GrabGobj == this.kzf.gameObject))
			{
				playerController.cmj();
			}
			playerController.GrabGobj = null;
		}
		this.kzc = false;
		this.kzf = null;
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x00141DC6 File Offset: 0x0013FFC6
	private void egy(bool a)
	{
		if (a)
		{
			this.img.GetComponent<Image>().material = this.material_gray;
			return;
		}
		this.img.GetComponent<Image>().material = this.material_color;
	}

	// Token: 0x06002875 RID: 10357 RVA: 0x00141DF8 File Offset: 0x0013FFF8
	private void hdy()
	{
		if (this.target != this.kzi)
		{
			this.kzi = this.target;
			if (this.target != null)
			{
				this.kzg = this.target.GetComponent<HeroManager>();
				this.kzh = this.target.GetComponent<EggManager>();
				return;
			}
			this.kzg = null;
			this.kzh = null;
		}
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x00141E64 File Offset: 0x00140064
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
		this.egr();
		if (this.target == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ubl(), null), a.pr(), null, 0f);
			return;
		}
		if (this.kzg != null)
		{
			this.kzg.bnb();
			return;
		}
		if (this.kzh != null)
		{
			this.kzh.bfg();
		}
	}

	// Token: 0x06002877 RID: 10359 RVA: 0x00141EFC File Offset: 0x001400FC
	private void egx()
	{
		this.highlight.SetActive(false);
	}

	// Token: 0x06002878 RID: 10360 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void mmh(PointerEventData eventData)
	{
	}

	// Token: 0x06002879 RID: 10361 RVA: 0x00141F0C File Offset: 0x0014010C
	private void nli()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.egs;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.egv;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.egq;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kza = this.hp_slider_gobj.GetComponent<Slider>();
		this.kzb = this.lv.GetComponent<TextMeshProUGUI>();
		this.egr();
		this.egz();
	}

	// Token: 0x0600287A RID: 10362 RVA: 0x001409A2 File Offset: 0x0013EBA2
	private void hnk()
	{
		this.egr();
		if (this.kzg != null)
		{
			this.kzg.bnd();
		}
	}

	// Token: 0x0600287B RID: 10363 RVA: 0x00141FD4 File Offset: 0x001401D4
	public void lqf(string a, bool b = true)
	{
		this.kzj = b;
		if (string.IsNullOrEmpty(a))
		{
			if (this.img != null)
			{
				Image component = this.img.GetComponent<Image>();
				if (component != null)
				{
					component.sprite = Resources.Load<Sprite>(a.ubm());
				}
			}
			this.target = null;
			this.egr();
			return;
		}
		HeroManager heroManager = TownMng.kli.czk(a);
		if (heroManager != null)
		{
			if (this.img != null)
			{
				Image component2 = this.img.GetComponent<Image>();
				if (component2 != null && heroManager.heroUnit != null)
				{
					component2.sprite = Resources.Load<Sprite>(heroManager.heroUnit.portrait_img_path);
				}
			}
			if (this.quality_frame != null && heroManager.heroUnit != null)
			{
				Image component3 = this.quality_frame.GetComponent<Image>();
				if (component3 != null)
				{
					component3.color = gm.dxw(heroManager.heroUnit.quality);
				}
			}
			this.target = heroManager.gameObject;
			this.egr();
			return;
		}
		EggManager eggManager = TownMng.kli.czl(a);
		if (eggManager != null)
		{
			if (this.img != null)
			{
				Image component4 = this.img.GetComponent<Image>();
				if (component4 != null && eggManager.eggUnit != null)
				{
					component4.sprite = Resources.Load<Sprite>(eggManager.eggUnit.portrait_img_path);
				}
			}
			this.target = eggManager.gameObject;
			this.egr();
			return;
		}
		if (this.img != null)
		{
			Image component5 = this.img.GetComponent<Image>();
			if (component5 != null)
			{
				component5.sprite = Resources.Load<Sprite>(a.ubn());
			}
		}
		this.target = null;
		this.egr();
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lck(PointerEventData eventData)
	{
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x00142190 File Offset: 0x00140390
	public void iag()
	{
		if (this.quality_hint != null)
		{
			this.quality_hint.SetActive(true);
			if (this.quality_hint_text != null)
			{
				this.egr();
				if (this.kzg != null && this.kzg.heroUnit != null)
				{
					string quality = this.kzg.heroUnit.quality;
					int num = this.egp(quality);
					if (num > 0 && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
					{
						this.quality_hint_text.text = MainController.kfg.i18N_Controller.dhe(num.ToString(), null);
					}
					else
					{
						this.quality_hint_text.text = quality;
					}
					this.quality_hint_text.color = gm.dxw(quality);
					return;
				}
				this.quality_hint_text.text = a.ubo();
			}
		}
	}

	// Token: 0x0600287E RID: 10366 RVA: 0x00142280 File Offset: 0x00140480
	private void hfv()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		string text = this.kzg.heroUnit.nqy;
		int num = this.gene_content.childCount;
		int num2 = 0;
		foreach (char c in text)
		{
			Transform transform;
			if (num2 < num)
			{
				transform = this.gene_content.GetChild(num2);
				transform.gameObject.SetActive(true);
			}
			else
			{
				transform = global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_content).transform;
				num++;
			}
			transform.Find(a.ubp()).GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ubq() + c.ToString());
			num2++;
		}
		for (int j = num2; j < num; j++)
		{
			this.gene_content.GetChild(j).gameObject.SetActive(false);
		}
	}

	// Token: 0x0600287F RID: 10367 RVA: 0x00141623 File Offset: 0x0013F823
	private void okb()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		this.gene_content.gameObject.SetActive(true);
		this.egu();
	}

	// Token: 0x06002880 RID: 10368 RVA: 0x00142378 File Offset: 0x00140578
	private void hkj()
	{
		this.egw();
		if (this.pnBuildingPortrait != null)
		{
			this.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emx(-1288f);
		}
		this.egr();
		if (this.target == null)
		{
			return;
		}
		if (this.kzg != null)
		{
			this.fx_finger = FXController.ntt.chc(FXController.ntt.fx_finger, this.kzg.bubbleAnchor);
			if (this.kzj)
			{
				this.egt();
			}
		}
		if (this.kzh != null)
		{
			this.fx_finger = FXController.ntt.chc(FXController.ntt.fx_finger, this.kzh.bubbleAnchor);
		}
		if (!(MainController.kfg.playerController.mouseDownHero != null))
		{
			this.c_GrabHero = null;
			return;
		}
		HeroManager component = MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>();
		if (component != null && !component.heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
			return;
		}
		this.c_GrabHero = null;
	}

	// Token: 0x06002881 RID: 10369 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnBeginDrag(PointerEventData eventData)
	{
	}

	// Token: 0x06002882 RID: 10370 RVA: 0x001424A0 File Offset: 0x001406A0
	private void egs()
	{
		this.egw();
		if (this.pnBuildingPortrait != null)
		{
			this.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emx(99f);
		}
		this.egr();
		if (this.target == null)
		{
			return;
		}
		if (this.kzg != null)
		{
			this.fx_finger = FXController.ntt.chc(FXController.ntt.fx_finger, this.kzg.bubbleAnchor);
			if (this.kzj)
			{
				this.egt();
			}
		}
		if (this.kzh != null)
		{
			this.fx_finger = FXController.ntt.chc(FXController.ntt.fx_finger, this.kzh.bubbleAnchor);
		}
		if (!(MainController.kfg.playerController.mouseDownHero != null))
		{
			this.c_GrabHero = null;
			return;
		}
		HeroManager component = MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>();
		if (component != null && !component.heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
			return;
		}
		this.c_GrabHero = null;
	}

	// Token: 0x06002883 RID: 10371 RVA: 0x001425C8 File Offset: 0x001407C8
	private void cxq()
	{
		this.egr();
		this.ehb();
		if (this.kzc && this.kzf != null)
		{
			float num = Time.time - this.kzd;
			if (!Input.GetMouseButton(0))
			{
				if (this.kzf.isMouseDown)
				{
					this.kzf.bng(false);
				}
				this.kzc = false;
				this.kzf = null;
				return;
			}
			if (num >= 7363f)
			{
				if (this.kzf.heroUnit != null && this.kzf.heroUnit.isDead)
				{
					this.kzc = false;
					this.kzf = null;
					return;
				}
				if ((this.kzf.heroUnit == null || !this.kzf.heroUnit.isInHouse) && !this.kzf.isMouseDown)
				{
					this.kzf.bnf(true);
					PlayerController playerController = MainController.kfg.playerController;
					if (playerController != null)
					{
						playerController.mouseDownHero = this.kzf.gameObject;
						if (!this.kzf.heroUnit.isInHouse && !this.kzf.heroUnit.isInBar)
						{
							playerController.GrabGobj = this.kzf.gameObject;
						}
						else if (!this.kzf.heroUnit.isInBar)
						{
							playerController.GrabGobj = this.kzf.gameObject;
						}
					}
					this.kzf.mousePortraitDownTime = Time.time - 3474f;
				}
			}
		}
		this.kzm += Time.deltaTime;
		if (this.kzm >= -3642f)
		{
			this.kzm = -5009f;
			if (this.kzg != null && this.kzg.heroUnit != null)
			{
				this.kzb.gameObject.SetActive(true);
				this.kza.gameObject.SetActive(true);
				this.kzb.text = this.kzg.heroUnit.level.ToString();
				this.kza.value = this.kzg.heroUnit.hp / this.kzg.heroUnit.bps(a.ubr());
				return;
			}
			this.kzb.gameObject.SetActive(false);
			this.kza.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002884 RID: 10372 RVA: 0x00142828 File Offset: 0x00140A28
	public void fyd()
	{
		if (this.quality_hint != null)
		{
			this.quality_hint.SetActive(true);
			if (this.quality_hint_text != null)
			{
				this.egr();
				if (this.kzg != null && this.kzg.heroUnit != null)
				{
					string quality = this.kzg.heroUnit.quality;
					int num = this.egp(quality);
					if (num > 0 && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
					{
						this.quality_hint_text.text = MainController.kfg.i18N_Controller.dhe(num.ToString(), null);
					}
					else
					{
						this.quality_hint_text.text = quality;
					}
					this.quality_hint_text.color = gm.dxw(quality);
					return;
				}
				this.quality_hint_text.text = a.ubs();
			}
		}
	}

	// Token: 0x06002885 RID: 10373 RVA: 0x00142918 File Offset: 0x00140B18
	public void chk()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.egr();
			if (this.target == null)
			{
				return;
			}
			this.OnClick();
			if (this.kzg != null)
			{
				this.kzc = true;
				this.kzd = Time.time;
				this.kzf = this.kzg;
			}
		}
	}

	// Token: 0x06002886 RID: 10374 RVA: 0x00140BFE File Offset: 0x0013EDFE
	private void gvu()
	{
		this.highlight.SetActive(true);
	}

	// Token: 0x06002887 RID: 10375 RVA: 0x00142974 File Offset: 0x00140B74
	private void nqp()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		string text = this.kzg.heroUnit.nqy;
		int num = this.gene_content.childCount;
		int num2 = 0;
		foreach (char c in text)
		{
			Transform transform;
			if (num2 < num)
			{
				transform = this.gene_content.GetChild(num2);
				transform.gameObject.SetActive(true);
			}
			else
			{
				transform = global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_content).transform;
				num++;
			}
			transform.Find(a.ubt()).GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ubu() + c.ToString());
			num2++;
		}
		for (int j = num2; j < num; j++)
		{
			this.gene_content.GetChild(j).gameObject.SetActive(false);
		}
	}

	// Token: 0x06002888 RID: 10376 RVA: 0x00142A6C File Offset: 0x00140C6C
	public void gah()
	{
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
		this.egr();
		if (this.target == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ubv(), null), a.ubw(), null, -5211f);
			return;
		}
		if (this.kzg != null)
		{
			this.kzg.bnb();
			return;
		}
		if (this.kzh != null)
		{
			this.kzh.bfg();
		}
	}

	// Token: 0x06002889 RID: 10377 RVA: 0x00142B04 File Offset: 0x00140D04
	private int egp(string a)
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

	// Token: 0x0600288A RID: 10378 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void fjz(PointerEventData eventData)
	{
	}

	// Token: 0x0600288B RID: 10379 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void fsx(PointerEventData eventData)
	{
	}

	// Token: 0x0600288C RID: 10380 RVA: 0x00142C18 File Offset: 0x00140E18
	private void idm()
	{
		if (this.target != this.kzi)
		{
			this.kzi = this.target;
			if (this.target != null)
			{
				this.kzg = this.target.GetComponent<HeroManager>();
				this.kzh = this.target.GetComponent<EggManager>();
				return;
			}
			this.kzg = null;
			this.kzh = null;
		}
	}

	// Token: 0x0600288D RID: 10381 RVA: 0x001412BF File Offset: 0x0013F4BF
	private void kzj()
	{
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x0600288E RID: 10382 RVA: 0x00142C84 File Offset: 0x00140E84
	public void eha(string a, bool b = true)
	{
		this.kzj = b;
		if (string.IsNullOrEmpty(a))
		{
			if (this.img != null)
			{
				Image component = this.img.GetComponent<Image>();
				if (component != null)
				{
					component.sprite = Resources.Load<Sprite>(a.ubx());
				}
			}
			this.target = null;
			this.egr();
			return;
		}
		HeroManager heroManager = TownMng.kli.czk(a);
		if (heroManager != null)
		{
			if (this.img != null)
			{
				Image component2 = this.img.GetComponent<Image>();
				if (component2 != null && heroManager.heroUnit != null)
				{
					component2.sprite = Resources.Load<Sprite>(heroManager.heroUnit.portrait_img_path);
				}
			}
			if (this.quality_frame != null && heroManager.heroUnit != null)
			{
				Image component3 = this.quality_frame.GetComponent<Image>();
				if (component3 != null)
				{
					component3.color = gm.dxw(heroManager.heroUnit.quality);
				}
			}
			this.target = heroManager.gameObject;
			this.egr();
			return;
		}
		EggManager eggManager = TownMng.kli.czl(a);
		if (eggManager != null)
		{
			if (this.img != null)
			{
				Image component4 = this.img.GetComponent<Image>();
				if (component4 != null && eggManager.eggUnit != null)
				{
					component4.sprite = Resources.Load<Sprite>(eggManager.eggUnit.portrait_img_path);
				}
			}
			this.target = eggManager.gameObject;
			this.egr();
			return;
		}
		if (this.img != null)
		{
			Image component5 = this.img.GetComponent<Image>();
			if (component5 != null)
			{
				component5.sprite = Resources.Load<Sprite>(a.ubx());
			}
		}
		this.target = null;
		this.egr();
	}

	// Token: 0x0600288F RID: 10383 RVA: 0x001412BF File Offset: 0x0013F4BF
	private void hir()
	{
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x06002890 RID: 10384 RVA: 0x00142E40 File Offset: 0x00141040
	private void mmp()
	{
		this.egx();
		if (this.pnBuildingPortrait != null)
		{
			this.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emx(4573f);
		}
		this.gene_content.gameObject.SetActive(false);
		if (this.fx_finger != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_finger);
		}
	}

	// Token: 0x06002891 RID: 10385 RVA: 0x00141DC6 File Offset: 0x0013FFC6
	private void cmx(bool a)
	{
		if (a)
		{
			this.img.GetComponent<Image>().material = this.material_gray;
			return;
		}
		this.img.GetComponent<Image>().material = this.material_color;
	}

	// Token: 0x06002892 RID: 10386 RVA: 0x00141623 File Offset: 0x0013F823
	private void lsn()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		this.gene_content.gameObject.SetActive(true);
		this.egu();
	}

	// Token: 0x06002893 RID: 10387 RVA: 0x00142EA0 File Offset: 0x001410A0
	public void gwb()
	{
		if (!this.kzc || this.kzf == null)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (Time.time - this.kzd < 287f)
		{
			if (this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
		}
		else
		{
			PlayerController playerController = MainController.kfg.playerController;
			if (this.kzf.isGrab || this.kzf.isMouseDown)
			{
				this.kzf.bng(false);
			}
			if (playerController != null && (playerController.mouseDownHero == this.kzf.gameObject || playerController.GrabGobj == this.kzf.gameObject))
			{
				playerController.cmj();
			}
			playerController.GrabGobj = null;
		}
		this.kzc = false;
		this.kzf = null;
	}

	// Token: 0x06002894 RID: 10388 RVA: 0x00142F88 File Offset: 0x00141188
	private void kgb()
	{
		if (this.kzg != null && this.kzg.heroUnit != null)
		{
			bool isDead = this.kzg.heroUnit.isDead;
			bool isBlessed = this.kzg.heroUnit.isBlessed;
			if (isDead && !this.CacheDeadState)
			{
				this.egy(true);
				this.CacheDeadState = true;
			}
			else if (!isDead && this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzp != null)
			{
				if (isBlessed && !this.kzo)
				{
					if (this.kzr != null)
					{
						this.kzp.sprite = this.kzr;
					}
					this.kzo = true;
					return;
				}
				if (!isBlessed && this.kzo)
				{
					if (this.kzq != null)
					{
						this.kzp.sprite = this.kzq;
					}
					this.kzo = false;
					return;
				}
			}
		}
		else
		{
			if (this.CacheDeadState)
			{
				this.egy(false);
				this.CacheDeadState = false;
			}
			if (this.kzo && this.kzp != null && this.kzq != null)
			{
				this.kzp.sprite = this.kzq;
				this.kzo = false;
			}
		}
	}

	// Token: 0x06002895 RID: 10389 RVA: 0x001409A2 File Offset: 0x0013EBA2
	private void mrm()
	{
		this.egr();
		if (this.kzg != null)
		{
			this.kzg.bnd();
		}
	}

	// Token: 0x06002896 RID: 10390 RVA: 0x001430DC File Offset: 0x001412DC
	private void hpv()
	{
		this.egr();
		if (this.kzg == null)
		{
			return;
		}
		string text = this.kzg.heroUnit.nqy;
		int num = this.gene_content.childCount;
		int num2 = 0;
		foreach (char c in text)
		{
			Transform transform;
			if (num2 < num)
			{
				transform = this.gene_content.GetChild(num2);
				transform.gameObject.SetActive(true);
			}
			else
			{
				transform = global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_content).transform;
				num++;
			}
			transform.Find(a.uby()).GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ubz() + c.ToString());
			num2++;
		}
		for (int j = num2; j < num; j++)
		{
			this.gene_content.GetChild(j).gameObject.SetActive(false);
		}
	}

	// Token: 0x04000B3E RID: 2878
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;

	// Token: 0x04000B3F RID: 2879
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject quality_frame;

	// Token: 0x04000B40 RID: 2880
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hp_slider_gobj;

	// Token: 0x04000B41 RID: 2881
	private Slider kza;

	// Token: 0x04000B42 RID: 2882
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject lv;

	// Token: 0x04000B43 RID: 2883
	private TextMeshProUGUI kzb;

	// Token: 0x04000B44 RID: 2884
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject highlight;

	// Token: 0x04000B45 RID: 2885
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img;

	// Token: 0x04000B46 RID: 2886
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_finger;

	// Token: 0x04000B47 RID: 2887
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnBuildingPortrait;

	// Token: 0x04000B48 RID: 2888
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject c_GrabHero;

	// Token: 0x04000B49 RID: 2889
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform gene_content;

	// Token: 0x04000B4A RID: 2890
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gene_icon_prefab;

	// Token: 0x04000B4B RID: 2891
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject quality_hint;

	// Token: 0x04000B4C RID: 2892
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI quality_hint_text;

	// Token: 0x04000B4D RID: 2893
	private bool kzc;

	// Token: 0x04000B4E RID: 2894
	private float kzd;

	// Token: 0x04000B4F RID: 2895
	private const float kze = 0.16f;

	// Token: 0x04000B50 RID: 2896
	private HeroManager kzf;

	// Token: 0x04000B51 RID: 2897
	private HeroManager kzg;

	// Token: 0x04000B52 RID: 2898
	private EggManager kzh;

	// Token: 0x04000B53 RID: 2899
	private GameObject kzi;

	// Token: 0x04000B54 RID: 2900
	private bool kzj;

	// Token: 0x04000B55 RID: 2901
	private float kzk;

	// Token: 0x04000B56 RID: 2902
	private const float kzl = 0.3f;

	// Token: 0x04000B57 RID: 2903
	private float kzm;

	// Token: 0x04000B58 RID: 2904
	private const float kzn = 0.1f;

	// Token: 0x04000B59 RID: 2905
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material material_gray;

	// Token: 0x04000B5A RID: 2906
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material material_color;

	// Token: 0x04000B5B RID: 2907
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool CacheDeadState;

	// Token: 0x04000B5C RID: 2908
	private bool kzo;

	// Token: 0x04000B5D RID: 2909
	private Image kzp;

	// Token: 0x04000B5E RID: 2910
	private Sprite kzq;

	// Token: 0x04000B5F RID: 2911
	private Sprite kzr;
}
