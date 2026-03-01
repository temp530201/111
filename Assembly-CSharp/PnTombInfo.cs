using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000249 RID: 585
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnTombInfo : MonoBehaviour
{
	// Token: 0x0600312A RID: 12586 RVA: 0x00180C94 File Offset: 0x0017EE94
	private bool mwf()
	{
		if (this.cur_tomb == null || this.cur_tomb.heroUnit == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.cur_tomb.heroUnit.nqy))
		{
			return true;
		}
		Tomb tomb = this.cur_tomb;
		Debug.Log(a.wnm() + tomb.name + a.wnn());
		this.ClosePanel();
		if (tomb != null)
		{
			TownMng.kli.tombs.Remove(tomb.gameObject);
			global::UnityEngine.Object.Destroy(tomb.gameObject);
		}
		return false;
	}

	// Token: 0x0600312B RID: 12587 RVA: 0x00180D29 File Offset: 0x0017EF29
	public void fbe(Tomb a)
	{
		this.cur_tomb = a;
		if (!this.fbn())
		{
			return;
		}
		this.fbk();
		this.fbj();
		base.gameObject.SetActive(true);
		this.fbf();
	}

	// Token: 0x0600312C RID: 12588 RVA: 0x00180D59 File Offset: 0x0017EF59
	public void fbf()
	{
		this.lka = 0.1f;
	}

	// Token: 0x0600312D RID: 12589 RVA: 0x00180D68 File Offset: 0x0017EF68
	public void fbj()
	{
		foreach (object obj in this.gene_contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (!this.fbn())
		{
			return;
		}
		foreach (char c in this.cur_tomb.heroUnit.nqy)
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
	}

	// Token: 0x0600312E RID: 12590 RVA: 0x00180EA8 File Offset: 0x0017F0A8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		this.cur_tomb = null;
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fck(base.gameObject);
	}

	// Token: 0x0600312F RID: 12591 RVA: 0x00180EF8 File Offset: 0x0017F0F8
	public void fbh()
	{
		this.interact_circle.transform.Find(a.vti()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vtj()).gameObject.SetActive(true);
		this.mouseEnter_interactable = true;
	}

	// Token: 0x06003130 RID: 12592 RVA: 0x00180F4C File Offset: 0x0017F14C
	public void fbk()
	{
		if (this.cur_tomb == null)
		{
			return;
		}
		if (!this.fbn())
		{
			return;
		}
		this.fbl();
		this.child_bg.transform.Find(a.vsj()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		this.child_bg.transform.Find(a.vsk()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		if (this.cur_tomb.heroUnit.custom_name == a.s())
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(this.cur_tomb.heroUnit.heroName, this.heroName);
		}
		else
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.custom_name;
		}
		this.heroName.GetComponent<TextMeshProUGUI>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		if (this.cur_tomb.heroUnit.age >= 999)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = a.vsl();
		}
		else if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.language == 0)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.age.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
		}
		else
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhe(a.wno(), null),
				a.bl(),
				this.cur_tomb.heroUnit.age.ToString(),
				a.bl(),
				MainController.kfg.i18N_Controller.dhe(a.tpv(), null)
			});
		}
		this.heroLevel.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.level.ToString();
		this.heroAtk.GetComponent<TextMeshProUGUI>().text = Mathf.Round(this.cur_tomb.heroUnit.nql * this.cur_tomb.heroUnit.nqr).ToString();
	}

	// Token: 0x06003131 RID: 12593 RVA: 0x001811EC File Offset: 0x0017F3EC
	public void fuz()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.cur_tomb.transform.Find(a.wnp()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(-3722f, -8631f, -1116f);
	}

	// Token: 0x06003132 RID: 12594 RVA: 0x0018125C File Offset: 0x0017F45C
	public void fbg()
	{
		this.interact_circle.SetActive(true);
		this.ljx = 0f;
		this.ljz = true;
		this.interact_circle.transform.Find(a.vti()).gameObject.SetActive(true);
		this.interact_circle.transform.Find(a.vtj()).gameObject.SetActive(false);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06003133 RID: 12595 RVA: 0x001812D0 File Offset: 0x0017F4D0
	public void jrj()
	{
		if (this.ljz)
		{
			this.ljx += Time.deltaTime;
			this.interact_circle.transform.Find(a.wnq()).GetComponent<Image>().fillAmount = this.ljx / this.ljy;
			if (this.ljx >= this.ljy)
			{
				this.ljx = this.ljy;
				this.fbh();
			}
		}
	}

	// Token: 0x06003134 RID: 12596 RVA: 0x00181343 File Offset: 0x0017F543
	public void krk()
	{
		this.lka = 7221f;
	}

	// Token: 0x06003135 RID: 12597 RVA: 0x00181350 File Offset: 0x0017F550
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (this.lka > 0f)
		{
			this.lka -= Time.deltaTime;
			if (this.lka <= 0f)
			{
				this.ClosePanel();
			}
		}
	}

	// Token: 0x06003136 RID: 12598 RVA: 0x00181384 File Offset: 0x0017F584
	public void fr()
	{
		foreach (object obj in this.gene_contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (!this.fbn())
		{
			return;
		}
		foreach (char c in this.cur_tomb.heroUnit.nqy)
		{
			Sprite sprite = null;
			switch (c)
			{
			case '+':
				sprite = this.gene_a;
				break;
			case ',':
				sprite = this.gene_b;
				break;
			case '-':
				sprite = this.gene_c;
				break;
			case '.':
				sprite = this.gene_d;
				break;
			case '/':
				sprite = this.gene_e;
				break;
			case '0':
				sprite = this.gene_f;
				break;
			default:
				if ((int)c != -98)
				{
					if (c == '\u0006')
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
	}

	// Token: 0x06003137 RID: 12599 RVA: 0x001814C0 File Offset: 0x0017F6C0
	private bool gpz()
	{
		if (this.cur_tomb == null || this.cur_tomb.heroUnit == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.cur_tomb.heroUnit.nqy))
		{
			return true;
		}
		Tomb tomb = this.cur_tomb;
		Debug.Log(a.wnr() + tomb.name + a.wns());
		this.ClosePanel();
		if (tomb != null)
		{
			TownMng.kli.tombs.Remove(tomb.gameObject);
			global::UnityEngine.Object.Destroy(tomb.gameObject);
		}
		return false;
	}

	// Token: 0x06003138 RID: 12600 RVA: 0x00181558 File Offset: 0x0017F758
	public void gdb()
	{
		foreach (object obj in this.gene_contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (!this.fbn())
		{
			return;
		}
		foreach (char c in this.cur_tomb.heroUnit.nqy)
		{
			Sprite sprite = null;
			switch (c)
			{
			case '\ufffb':
				sprite = this.gene_a;
				break;
			case '￼':
				sprite = this.gene_b;
				break;
			case '\ufffd':
				sprite = this.gene_c;
				break;
			case '\ufffe':
				sprite = this.gene_d;
				break;
			case '\uffff':
				sprite = this.gene_e;
				break;
			case '\0':
				sprite = this.gene_f;
				break;
			default:
				if (c != 'K')
				{
					if ((int)c == -11)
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
	}

	// Token: 0x06003139 RID: 12601 RVA: 0x00181698 File Offset: 0x0017F898
	public void byw()
	{
		this.interact_circle.SetActive(false);
		this.ljz = false;
		this.interact_circle.transform.Find(a.wnt()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.wnu()).gameObject.SetActive(true);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x0600313A RID: 12602 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void nad()
	{
	}

	// Token: 0x0600313B RID: 12603 RVA: 0x00181700 File Offset: 0x0017F900
	public void hmb()
	{
		foreach (object obj in this.gene_contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (!this.fbn())
		{
			return;
		}
		foreach (char c in this.cur_tomb.heroUnit.nqy)
		{
			Sprite sprite = null;
			switch (c)
			{
			case '\a':
				sprite = this.gene_a;
				break;
			case '\b':
				sprite = this.gene_b;
				break;
			case '\t':
				sprite = this.gene_c;
				break;
			case '\n':
				sprite = this.gene_d;
				break;
			case '\v':
				sprite = this.gene_e;
				break;
			case '\f':
				sprite = this.gene_f;
				break;
			default:
				if ((int)c != -31)
				{
					if ((int)c == -60)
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
	}

	// Token: 0x0600313C RID: 12604 RVA: 0x00180D29 File Offset: 0x0017EF29
	public void xw(Tomb a)
	{
		this.cur_tomb = a;
		if (!this.fbn())
		{
			return;
		}
		this.fbk();
		this.fbj();
		base.gameObject.SetActive(true);
		this.fbf();
	}

	// Token: 0x0600313D RID: 12605 RVA: 0x00180D29 File Offset: 0x0017EF29
	public void hzs(Tomb a)
	{
		this.cur_tomb = a;
		if (!this.fbn())
		{
			return;
		}
		this.fbk();
		this.fbj();
		base.gameObject.SetActive(true);
		this.fbf();
	}

	// Token: 0x0600313E RID: 12606 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void dlt()
	{
	}

	// Token: 0x06003140 RID: 12608 RVA: 0x00181850 File Offset: 0x0017FA50
	public void ino()
	{
		base.gameObject.SetActive(false);
		this.cur_tomb = null;
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fck(base.gameObject);
	}

	// Token: 0x06003141 RID: 12609 RVA: 0x001818A0 File Offset: 0x0017FAA0
	public void bxm()
	{
		if (this.cur_tomb == null)
		{
			return;
		}
		if (!this.fbn())
		{
			return;
		}
		this.fbl();
		this.child_bg.transform.Find(a.wnv()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		this.child_bg.transform.Find(a.wnw()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		if (this.cur_tomb.heroUnit.custom_name == a.wnx())
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(this.cur_tomb.heroUnit.heroName, this.heroName);
		}
		else
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.custom_name;
		}
		this.heroName.GetComponent<TextMeshProUGUI>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		if (this.cur_tomb.heroUnit.age >= -26)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = a.wny();
		}
		else if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.language == 0)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.age.ToString() + a.wnz() + MainController.kfg.i18N_Controller.dhe(a.woa(), null);
		}
		else
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhe(a.wob(), null),
				a.woc(),
				this.cur_tomb.heroUnit.age.ToString(),
				a.wod(),
				MainController.kfg.i18N_Controller.dhe(a.woe(), null)
			});
		}
		this.heroLevel.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.level.ToString();
		this.heroAtk.GetComponent<TextMeshProUGUI>().text = Mathf.Round(this.cur_tomb.heroUnit.nql * this.cur_tomb.heroUnit.nqr).ToString();
	}

	// Token: 0x06003142 RID: 12610 RVA: 0x00181B3C File Offset: 0x0017FD3C
	public void mxo()
	{
		foreach (object obj in this.gene_contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (!this.fbn())
		{
			return;
		}
		foreach (char c in this.cur_tomb.heroUnit.nqy)
		{
			Sprite sprite = null;
			switch (c)
			{
			case 'ﾴ':
				sprite = this.gene_a;
				break;
			case 'ﾵ':
				sprite = this.gene_b;
				break;
			case 'ﾶ':
				sprite = this.gene_c;
				break;
			case 'ﾷ':
				sprite = this.gene_d;
				break;
			case 'ﾸ':
				sprite = this.gene_e;
				break;
			case 'ﾹ':
				sprite = this.gene_f;
				break;
			default:
				if (c != 'A')
				{
					if (c == 'O')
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.gene_contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
	}

	// Token: 0x06003143 RID: 12611 RVA: 0x00181C7C File Offset: 0x0017FE7C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		this.fbk();
		this.fbm();
	}

	// Token: 0x06003144 RID: 12612 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void cwv()
	{
	}

	// Token: 0x06003145 RID: 12613 RVA: 0x00181C7C File Offset: 0x0017FE7C
	public void kbo()
	{
		this.fbk();
		this.fbm();
	}

	// Token: 0x06003146 RID: 12614 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void caa()
	{
	}

	// Token: 0x06003147 RID: 12615 RVA: 0x00181C7C File Offset: 0x0017FE7C
	public void hvw()
	{
		this.fbk();
		this.fbm();
	}

	// Token: 0x06003148 RID: 12616 RVA: 0x00181C8C File Offset: 0x0017FE8C
	private bool fbn()
	{
		if (this.cur_tomb == null || this.cur_tomb.heroUnit == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.cur_tomb.heroUnit.nqy))
		{
			return true;
		}
		Tomb tomb = this.cur_tomb;
		Debug.Log(a.wof() + tomb.name + a.wog());
		this.ClosePanel();
		if (tomb != null)
		{
			TownMng.kli.tombs.Remove(tomb.gameObject);
			global::UnityEngine.Object.Destroy(tomb.gameObject);
		}
		return false;
	}

	// Token: 0x06003149 RID: 12617 RVA: 0x00181D24 File Offset: 0x0017FF24
	public void hz()
	{
		if (this.cur_tomb == null)
		{
			return;
		}
		if (!this.fbn())
		{
			return;
		}
		this.fbl();
		this.child_bg.transform.Find(a.woh()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		this.child_bg.transform.Find(a.woi()).gameObject.GetComponent<Image>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		if (this.cur_tomb.heroUnit.custom_name == a.woj())
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(this.cur_tomb.heroUnit.heroName, this.heroName);
		}
		else
		{
			this.heroName.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.custom_name;
		}
		this.heroName.GetComponent<TextMeshProUGUI>().color = gm.dxw(this.cur_tomb.heroUnit.quality);
		if (this.cur_tomb.heroUnit.age >= 3)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = a.wok();
		}
		else if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.language == 0)
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.age.ToString() + a.wol() + MainController.kfg.i18N_Controller.dhe(a.wom(), null);
		}
		else
		{
			this.heroAge.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhe(a.won(), null),
				a.woo(),
				this.cur_tomb.heroUnit.age.ToString(),
				a.wop(),
				MainController.kfg.i18N_Controller.dhe(a.woq(), null)
			});
		}
		this.heroLevel.GetComponent<TextMeshProUGUI>().text = this.cur_tomb.heroUnit.level.ToString();
		this.heroAtk.GetComponent<TextMeshProUGUI>().text = Mathf.Round(this.cur_tomb.heroUnit.nql * this.cur_tomb.heroUnit.nqr).ToString();
	}

	// Token: 0x0600314A RID: 12618 RVA: 0x00181FBD File Offset: 0x001801BD
	public void fht()
	{
		if (this.lka > -7197f)
		{
			this.lka -= Time.deltaTime;
			if (this.lka <= -1349f)
			{
				this.ClosePanel();
			}
		}
	}

	// Token: 0x0600314B RID: 12619 RVA: 0x00181FF4 File Offset: 0x001801F4
	public void hni()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.cur_tomb.transform.Find(a.wor()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(2834f, -390f, 3518f);
	}

	// Token: 0x0600314C RID: 12620 RVA: 0x00182064 File Offset: 0x00180264
	public void jdd()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.cur_tomb.transform.Find(a.wos()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(5938f, -6875f, 4405f);
	}

	// Token: 0x0600314D RID: 12621 RVA: 0x001820D4 File Offset: 0x001802D4
	private bool hzz()
	{
		if (this.cur_tomb == null || this.cur_tomb.heroUnit == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.cur_tomb.heroUnit.nqy))
		{
			return true;
		}
		Tomb tomb = this.cur_tomb;
		Debug.Log(a.wot() + tomb.name + a.wou());
		this.ClosePanel();
		if (tomb != null)
		{
			TownMng.kli.tombs.Remove(tomb.gameObject);
			global::UnityEngine.Object.Destroy(tomb.gameObject);
		}
		return false;
	}

	// Token: 0x0600314E RID: 12622 RVA: 0x0018216C File Offset: 0x0018036C
	public void fko()
	{
		base.gameObject.SetActive(false);
		this.cur_tomb = null;
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fck(base.gameObject);
	}

	// Token: 0x0600314F RID: 12623 RVA: 0x001821BC File Offset: 0x001803BC
	public void fbm()
	{
		if (this.ljz)
		{
			this.ljx += Time.deltaTime;
			this.interact_circle.transform.Find(a.vti()).GetComponent<Image>().fillAmount = this.ljx / this.ljy;
			if (this.ljx >= this.ljy)
			{
				this.ljx = this.ljy;
				this.fbh();
			}
		}
	}

	// Token: 0x06003150 RID: 12624 RVA: 0x0018222F File Offset: 0x0018042F
	public void gsu()
	{
		if (this.lka > 3595f)
		{
			this.lka -= Time.deltaTime;
			if (this.lka <= 439f)
			{
				this.ClosePanel();
			}
		}
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x00182264 File Offset: 0x00180464
	public void ini()
	{
		if (this.ljz)
		{
			this.ljx += Time.deltaTime;
			this.interact_circle.transform.Find(a.wov()).GetComponent<Image>().fillAmount = this.ljx / this.ljy;
			if (this.ljx >= this.ljy)
			{
				this.ljx = this.ljy;
				this.fbh();
			}
		}
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x001822D8 File Offset: 0x001804D8
	public void fof()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.cur_tomb.transform.Find(a.wow()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(4616f, -1449f, 6800f);
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x00182348 File Offset: 0x00180548
	public void fbi()
	{
		this.interact_circle.SetActive(false);
		this.ljz = false;
		this.interact_circle.transform.Find(a.vti()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.vtj()).gameObject.SetActive(true);
		this.mouseEnter_interactable = false;
	}

	// Token: 0x06003154 RID: 12628 RVA: 0x001823B0 File Offset: 0x001805B0
	public void fbl()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.cur_tomb.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform) + new Vector3(0f, -30f, 0f);
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x0018241F File Offset: 0x0018061F
	public void jxy()
	{
		if (this.lka > 198f)
		{
			this.lka -= Time.deltaTime;
			if (this.lka <= -9348f)
			{
				this.ClosePanel();
			}
		}
	}

	// Token: 0x06003157 RID: 12631 RVA: 0x00182454 File Offset: 0x00180654
	public void jeu()
	{
		this.interact_circle.transform.Find(a.wox()).gameObject.SetActive(false);
		this.interact_circle.transform.Find(a.woy()).gameObject.SetActive(true);
		this.mouseEnter_interactable = true;
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x00181C7C File Offset: 0x0017FE7C
	public void muu()
	{
		this.fbk();
		this.fbm();
	}

	// Token: 0x06003159 RID: 12633 RVA: 0x001824A8 File Offset: 0x001806A8
	private bool gbw()
	{
		if (this.cur_tomb == null || this.cur_tomb.heroUnit == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.cur_tomb.heroUnit.nqy))
		{
			return true;
		}
		Tomb tomb = this.cur_tomb;
		Debug.Log(a.woz() + tomb.name + a.wpa());
		this.ClosePanel();
		if (tomb != null)
		{
			TownMng.kli.tombs.Remove(tomb.gameObject);
			global::UnityEngine.Object.Destroy(tomb.gameObject);
		}
		return false;
	}

	// Token: 0x0600315A RID: 12634 RVA: 0x00181C7C File Offset: 0x0017FE7C
	public void evl()
	{
		this.fbk();
		this.fbm();
	}

	// Token: 0x04000E2D RID: 3629
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject child_bg;

	// Token: 0x04000E2E RID: 3630
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroName;

	// Token: 0x04000E2F RID: 3631
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroAge;

	// Token: 0x04000E30 RID: 3632
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroLevel;

	// Token: 0x04000E31 RID: 3633
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroAtk;

	// Token: 0x04000E32 RID: 3634
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Tomb cur_tomb;

	// Token: 0x04000E33 RID: 3635
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform gene_contentTrans;

	// Token: 0x04000E34 RID: 3636
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gene_icon_prefab;

	// Token: 0x04000E35 RID: 3637
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_a;

	// Token: 0x04000E36 RID: 3638
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_b;

	// Token: 0x04000E37 RID: 3639
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_c;

	// Token: 0x04000E38 RID: 3640
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_d;

	// Token: 0x04000E39 RID: 3641
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_e;

	// Token: 0x04000E3A RID: 3642
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_f;

	// Token: 0x04000E3B RID: 3643
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_xy;

	// Token: 0x04000E3C RID: 3644
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_heroic_spirit;

	// Token: 0x04000E3D RID: 3645
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject interact_circle;

	// Token: 0x04000E3E RID: 3646
	private float ljx;

	// Token: 0x04000E3F RID: 3647
	private float ljy = 0.2f;

	// Token: 0x04000E40 RID: 3648
	private bool ljz;

	// Token: 0x04000E41 RID: 3649
	private float lka;

	// Token: 0x04000E42 RID: 3650
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool mouseEnter_interactable;
}
