using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x020001F3 RID: 499
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnPortraitBar : MonoBehaviour
{
	// Token: 0x06002897 RID: 10391 RVA: 0x001431D2 File Offset: 0x001413D2
	private void nqc()
	{
		this.ehg();
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
	}

	// Token: 0x06002898 RID: 10392 RVA: 0x001431F0 File Offset: 0x001413F0
	private void giz()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ehd;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.ehe;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.ehc;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kzs = this.lv.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x06002899 RID: 10393 RVA: 0x0014329A File Offset: 0x0014149A
	private void ehg()
	{
		this.highlight.SetActive(false);
	}

	// Token: 0x0600289A RID: 10394 RVA: 0x001432A8 File Offset: 0x001414A8
	private void cma()
	{
		this.ehf();
		if (this.target == null)
		{
			return;
		}
		if (MainController.kfg.playerController.mouseDownHero != null && !MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
		}
		else
		{
			this.c_GrabHero = null;
		}
		if (this.target != null && this.target.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.target.GetComponent<HeroManager>();
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ete(component, true, base.transform);
		}
	}

	// Token: 0x0600289B RID: 10395 RVA: 0x00143368 File Offset: 0x00141568
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ehd;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.ehe;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.ehc;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kzs = this.lv.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x0600289C RID: 10396 RVA: 0x00143414 File Offset: 0x00141614
	private void ehd()
	{
		this.ehf();
		if (this.target == null)
		{
			return;
		}
		if (MainController.kfg.playerController.mouseDownHero != null && !MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
		}
		else
		{
			this.c_GrabHero = null;
		}
		if (this.target != null && this.target.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.target.GetComponent<HeroManager>();
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ete(component, true, base.transform);
		}
	}

	// Token: 0x0600289D RID: 10397 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void fxe()
	{
	}

	// Token: 0x0600289E RID: 10398 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void ehc()
	{
	}

	// Token: 0x0600289F RID: 10399 RVA: 0x001434D4 File Offset: 0x001416D4
	private void ehf()
	{
		this.highlight.SetActive(true);
	}

	// Token: 0x060028A0 RID: 10400 RVA: 0x001434E4 File Offset: 0x001416E4
	private void fys()
	{
		if (Input.GetMouseButtonUp(0))
		{
			if (this.kzw != null)
			{
				this.kzw.bng(false);
			}
			this.kzt = false;
			this.kzw = null;
		}
		if (this.kzt && this.kzw != null && Time.time - this.kzu >= 3812f)
		{
			if (this.kzw.heroUnit != null && this.kzw.heroUnit.isInBar && this.kzw.bmr(false) && this.pnDecorateDefault != null)
			{
				this.pnDecorateDefault.GetComponent<PnDecorateDefault>().epc();
				this.ehe();
			}
			if (this.pnDecorateDefault != null)
			{
				this.pnDecorateDefault.GetComponent<PnDecorateDefault>().eph(this.kzw);
				this.kzw.mousePortraitDownTime = Time.time - -769f;
			}
			this.kzt = false;
			this.kzw = null;
		}
		this.kzx += Time.deltaTime;
		if (this.kzx >= 2834f)
		{
			this.kzx = -5139f;
			if (this.target != null && this.target.GetComponent<HeroManager>() != null)
			{
				this.kzs.gameObject.SetActive(true);
				this.kzs.text = this.target.GetComponent<HeroManager>().heroUnit.level.ToString();
				return;
			}
			this.kzs.gameObject.SetActive(false);
		}
	}

	// Token: 0x060028A1 RID: 10401 RVA: 0x00143680 File Offset: 0x00141880
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseDown()
	{
		if (Input.GetMouseButtonDown(0))
		{
			if (this.target == null)
			{
				return;
			}
			if (this.target.GetComponent<HeroManager>() != null)
			{
				HeroManager component = this.target.GetComponent<HeroManager>();
				if (component == null)
				{
					return;
				}
				this.kzt = true;
				this.kzu = Time.time;
				this.kzw = component;
			}
		}
	}

	// Token: 0x060028A2 RID: 10402 RVA: 0x001436E8 File Offset: 0x001418E8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		if (this.target == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ubl(), null), a.pr(), null, 0f);
			return;
		}
		if (this.target.GetComponent<HeroManager>() != null)
		{
			this.target.GetComponent<HeroManager>().bnb();
			return;
		}
		if (this.target.GetComponent<EggManager>() != null)
		{
			this.target.GetComponent<EggManager>().bfg();
		}
	}

	// Token: 0x060028A3 RID: 10403 RVA: 0x00143778 File Offset: 0x00141978
	private void hsu()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ehd;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.ehe;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.ehc;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kzs = this.lv.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x060028A4 RID: 10404 RVA: 0x00143824 File Offset: 0x00141A24
	public void dzi()
	{
		if (Input.GetMouseButtonDown(0))
		{
			if (this.target == null)
			{
				return;
			}
			if (this.target.GetComponent<HeroManager>() != null)
			{
				HeroManager component = this.target.GetComponent<HeroManager>();
				if (component == null)
				{
					return;
				}
				this.kzt = true;
				this.kzu = Time.time;
				this.kzw = component;
			}
		}
	}

	// Token: 0x060028A5 RID: 10405 RVA: 0x0014388C File Offset: 0x00141A8C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (Input.GetMouseButtonUp(0))
		{
			if (this.kzw != null)
			{
				this.kzw.bng(false);
			}
			this.kzt = false;
			this.kzw = null;
		}
		if (this.kzt && this.kzw != null && Time.time - this.kzu >= 0.16f)
		{
			if (this.kzw.heroUnit != null && this.kzw.heroUnit.isInBar && this.kzw.bmr(false) && this.pnDecorateDefault != null)
			{
				this.pnDecorateDefault.GetComponent<PnDecorateDefault>().epc();
				this.ehe();
			}
			if (this.pnDecorateDefault != null)
			{
				this.pnDecorateDefault.GetComponent<PnDecorateDefault>().eph(this.kzw);
				this.kzw.mousePortraitDownTime = Time.time - 1f;
			}
			this.kzt = false;
			this.kzw = null;
		}
		this.kzx += Time.deltaTime;
		if (this.kzx >= 0.1f)
		{
			this.kzx = 0f;
			if (this.target != null && this.target.GetComponent<HeroManager>() != null)
			{
				this.kzs.gameObject.SetActive(true);
				this.kzs.text = this.target.GetComponent<HeroManager>().heroUnit.level.ToString();
				return;
			}
			this.kzs.gameObject.SetActive(false);
		}
	}

	// Token: 0x060028A6 RID: 10406 RVA: 0x00143A28 File Offset: 0x00141C28
	public void mde()
	{
		if (!this.kzt || this.kzw == null)
		{
			return;
		}
		float num = Time.time - this.kzu;
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (num < 7934f && this.kzw.heroUnit != null && this.kzw.heroUnit.isInBar && this.kzw.bmr(true) && this.pnDecorateDefault != null)
		{
			this.pnDecorateDefault.GetComponent<PnDecorateDefault>().epc();
		}
		this.kzw.bng(false);
		this.kzt = false;
		this.kzw = null;
	}

	// Token: 0x060028A7 RID: 10407 RVA: 0x00143AD0 File Offset: 0x00141CD0
	private void mrx()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ehd;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.ehe;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.ehc;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kzs = this.lv.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x060028A8 RID: 10408 RVA: 0x0014329A File Offset: 0x0014149A
	private void kwr()
	{
		this.highlight.SetActive(false);
	}

	// Token: 0x060028A9 RID: 10409 RVA: 0x00143B7C File Offset: 0x00141D7C
	public void nnc()
	{
		if (!this.kzt || this.kzw == null)
		{
			return;
		}
		float num = Time.time - this.kzu;
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (num < -8710f && this.kzw.heroUnit != null && this.kzw.heroUnit.isInBar && this.kzw.bmr(true) && this.pnDecorateDefault != null)
		{
			this.pnDecorateDefault.GetComponent<PnDecorateDefault>().epc();
		}
		this.kzw.bng(false);
		this.kzt = false;
		this.kzw = null;
	}

	// Token: 0x060028AA RID: 10410 RVA: 0x00143C24 File Offset: 0x00141E24
	private void ihx()
	{
		if (Input.GetMouseButtonUp(0))
		{
			if (this.kzw != null)
			{
				this.kzw.bng(false);
			}
			this.kzt = false;
			this.kzw = null;
		}
		if (this.kzt && this.kzw != null && Time.time - this.kzu >= -4934f)
		{
			if (this.kzw.heroUnit != null && this.kzw.heroUnit.isInBar && this.kzw.bmr(false) && this.pnDecorateDefault != null)
			{
				this.pnDecorateDefault.GetComponent<PnDecorateDefault>().epc();
				this.ehe();
			}
			if (this.pnDecorateDefault != null)
			{
				this.pnDecorateDefault.GetComponent<PnDecorateDefault>().eph(this.kzw);
				this.kzw.mousePortraitDownTime = Time.time - -3075f;
			}
			this.kzt = false;
			this.kzw = null;
		}
		this.kzx += Time.deltaTime;
		if (this.kzx >= -7026f)
		{
			this.kzx = 7442f;
			if (this.target != null && this.target.GetComponent<HeroManager>() != null)
			{
				this.kzs.gameObject.SetActive(true);
				this.kzs.text = this.target.GetComponent<HeroManager>().heroUnit.level.ToString();
				return;
			}
			this.kzs.gameObject.SetActive(false);
		}
	}

	// Token: 0x060028AB RID: 10411 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void fwl()
	{
	}

	// Token: 0x060028AC RID: 10412 RVA: 0x00143DC0 File Offset: 0x00141FC0
	private void nca()
	{
		this.img.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ehd;
		this.img.GetComponent<InfoMouseEvent>().OnExitChanged += this.ehe;
		this.img.GetComponent<InfoMouseEvent>().OnRightClick += this.ehc;
		this.img.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.OnMouseDown;
		this.img.GetComponent<InfoMouseEvent>().OnPointerUpChanged += this.OnMouseUp;
		this.kzs = this.lv.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x060028AD RID: 10413 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
	}

	// Token: 0x060028AE RID: 10414 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void fbl()
	{
	}

	// Token: 0x060028AF RID: 10415 RVA: 0x00143E6C File Offset: 0x0014206C
	private void mzq()
	{
		this.ehf();
		if (this.target == null)
		{
			return;
		}
		if (MainController.kfg.playerController.mouseDownHero != null && !MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
		}
		else
		{
			this.c_GrabHero = null;
		}
		if (this.target != null && this.target.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.target.GetComponent<HeroManager>();
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ete(component, true, base.transform);
		}
	}

	// Token: 0x060028B0 RID: 10416 RVA: 0x00143F2C File Offset: 0x0014212C
	public void dvl()
	{
		if (Input.GetMouseButtonDown(0))
		{
			if (this.target == null)
			{
				return;
			}
			if (this.target.GetComponent<HeroManager>() != null)
			{
				HeroManager component = this.target.GetComponent<HeroManager>();
				if (component == null)
				{
					return;
				}
				this.kzt = true;
				this.kzu = Time.time;
				this.kzw = component;
			}
		}
	}

	// Token: 0x060028B2 RID: 10418 RVA: 0x00143F94 File Offset: 0x00142194
	private void bwh()
	{
		this.ehf();
		if (this.target == null)
		{
			return;
		}
		if (MainController.kfg.playerController.mouseDownHero != null && !MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
		}
		else
		{
			this.c_GrabHero = null;
		}
		if (this.target != null && this.target.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.target.GetComponent<HeroManager>();
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ete(component, true, base.transform);
		}
	}

	// Token: 0x060028B3 RID: 10419 RVA: 0x001431D2 File Offset: 0x001413D2
	private void ojv()
	{
		this.ehg();
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
	}

	// Token: 0x060028B4 RID: 10420 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void dzx()
	{
	}

	// Token: 0x060028B5 RID: 10421 RVA: 0x00144054 File Offset: 0x00142254
	public void bzs()
	{
		if (!this.kzt || this.kzw == null)
		{
			return;
		}
		float num = Time.time - this.kzu;
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (num < 4019f && this.kzw.heroUnit != null && this.kzw.heroUnit.isInBar && this.kzw.bmr(true) && this.pnDecorateDefault != null)
		{
			this.pnDecorateDefault.GetComponent<PnDecorateDefault>().epc();
		}
		this.kzw.bng(false);
		this.kzt = false;
		this.kzw = null;
	}

	// Token: 0x060028B6 RID: 10422 RVA: 0x001431D2 File Offset: 0x001413D2
	private void het()
	{
		this.ehg();
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
	}

	// Token: 0x060028B7 RID: 10423 RVA: 0x001431D2 File Offset: 0x001413D2
	private void eje()
	{
		this.ehg();
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
	}

	// Token: 0x060028B8 RID: 10424 RVA: 0x001434D4 File Offset: 0x001416D4
	private void dig()
	{
		this.highlight.SetActive(true);
	}

	// Token: 0x060028B9 RID: 10425 RVA: 0x001440FC File Offset: 0x001422FC
	private void hwj()
	{
		this.ehf();
		if (this.target == null)
		{
			return;
		}
		if (MainController.kfg.playerController.mouseDownHero != null && !MainController.kfg.playerController.mouseDownHero.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			this.c_GrabHero = MainController.kfg.playerController.mouseDownHero;
		}
		else
		{
			this.c_GrabHero = null;
		}
		if (this.target != null && this.target.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.target.GetComponent<HeroManager>();
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ete(component, true, base.transform);
		}
	}

	// Token: 0x060028BA RID: 10426 RVA: 0x001431D2 File Offset: 0x001413D2
	private void ehe()
	{
		this.ehg();
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
	}

	// Token: 0x060028BB RID: 10427 RVA: 0x001441BC File Offset: 0x001423BC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseUp()
	{
		if (!this.kzt || this.kzw == null)
		{
			return;
		}
		float num = Time.time - this.kzu;
		if (Input.GetMouseButton(0))
		{
			return;
		}
		if (num < 0.16f && this.kzw.heroUnit != null && this.kzw.heroUnit.isInBar && this.kzw.bmr(true) && this.pnDecorateDefault != null)
		{
			this.pnDecorateDefault.GetComponent<PnDecorateDefault>().epc();
		}
		this.kzw.bng(false);
		this.kzt = false;
		this.kzw = null;
	}

	// Token: 0x04000B60 RID: 2912
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;

	// Token: 0x04000B61 RID: 2913
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject quality_frame;

	// Token: 0x04000B62 RID: 2914
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject lv;

	// Token: 0x04000B63 RID: 2915
	private TextMeshProUGUI kzs;

	// Token: 0x04000B64 RID: 2916
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject highlight;

	// Token: 0x04000B65 RID: 2917
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img;

	// Token: 0x04000B66 RID: 2918
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_finger;

	// Token: 0x04000B67 RID: 2919
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnDecorateDefault;

	// Token: 0x04000B68 RID: 2920
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject c_GrabHero;

	// Token: 0x04000B69 RID: 2921
	private bool kzt;

	// Token: 0x04000B6A RID: 2922
	private float kzu;

	// Token: 0x04000B6B RID: 2923
	private const float kzv = 0.16f;

	// Token: 0x04000B6C RID: 2924
	private HeroManager kzw;

	// Token: 0x04000B6D RID: 2925
	private float kzx;

	// Token: 0x04000B6E RID: 2926
	private const float kzy = 0.1f;
}
