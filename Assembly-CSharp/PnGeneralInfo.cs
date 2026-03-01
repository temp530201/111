using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200022C RID: 556
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnGeneralInfo : MonoBehaviour
{
	// Token: 0x06002DBB RID: 11707 RVA: 0x00167714 File Offset: 0x00165914
	public void ese()
	{
		if (base.gameObject.activeSelf)
		{
			this.erz(this.is_coin_cost, this.is_gem_cost, this.is_honor_cost, this.lfz, this.lga);
		}
	}

	// Token: 0x06002DBC RID: 11708 RVA: 0x00167747 File Offset: 0x00165947
	public void esb(bool a, bool b, string c, string d, Vector3 e)
	{
		this.esd(a, b, false, c, d, e, null);
	}

	// Token: 0x06002DBD RID: 11709 RVA: 0x00167747 File Offset: 0x00165947
	public void krf(bool a, bool b, string c, string d, Vector3 e)
	{
		this.esd(a, b, false, c, d, e, null);
	}

	// Token: 0x06002DBE RID: 11710 RVA: 0x00167758 File Offset: 0x00165958
	private IEnumerator eml()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.t_desc.transform.parent.transform.parent.GetComponent<RectTransform>());
		yield break;
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x00167768 File Offset: 0x00165968
	public void esd(bool a = false, bool b = false, bool c = false, string d = "", string e = "", Vector3 f = default(Vector3), Transform g = null)
	{
		this.is_coin_cost = a;
		this.is_gem_cost = b;
		this.is_honor_cost = c;
		base.gameObject.SetActive(true);
		if (a && !b && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (b && !a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && !a && !b)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (b && a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && a && !b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && b && !a)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && a && b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_desc.SetActive(false);
		}
		if (!a && !b && !c)
		{
			this.t_title.SetActive(false);
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(true);
		}
		this.erz(a, b, c, d, e);
		if (g != null)
		{
			this.lgb = g;
			base.transform.position = this.lgb.position + new Vector3(0f, 27f, 0f);
			return;
		}
		base.transform.position = f + new Vector3(0f, 27f, 0f);
	}

	// Token: 0x06002DC0 RID: 11712 RVA: 0x00167AA0 File Offset: 0x00165CA0
	public void fqn(bool a, bool b, bool c, string d, string e)
	{
		this.lfz = d;
		this.lga = e;
		if (a)
		{
			this.t_coin.GetComponent<TextMeshProUGUI>().text = this.lfz;
			if (this.lfz == MainController.kfg.i18N_Controller.dhi(a.vng(), null))
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vnh(), this.t_coin);
				return;
			}
			if ((long)int.Parse(ZZTool.dxt(this.lfz)) <= TownMng.kli.nvo)
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			else
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			}
		}
		if (b)
		{
			this.t_gem.GetComponent<TextMeshProUGUI>().text = this.lga;
			if (this.lga == MainController.kfg.i18N_Controller.dhi(a.vni(), null))
			{
				this.t_gem.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vnj(), this.t_gem);
				return;
			}
			if (int.Parse(ZZTool.dxt(this.lga)) <= TownMng.kli.nvp)
			{
				this.t_gem.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			else
			{
				this.t_gem.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			}
		}
		if (c && this.t_honor != null)
		{
			this.t_honor.GetComponent<TextMeshProUGUI>().text = this.lga;
			if (this.lga == MainController.kfg.i18N_Controller.dhi(a.vnk(), null))
			{
				this.t_honor.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vnl(), this.t_honor);
				return;
			}
			if (long.Parse(ZZTool.dxt(this.lga)) <= TownMng.kli.nvn)
			{
				this.t_honor.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			else
			{
				this.t_honor.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			}
		}
		if (!a && !b && !c)
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = this.lfz;
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this.esa());
				return;
			}
			Canvas.ForceUpdateCanvases();
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.t_desc.transform.parent.transform.parent.GetComponent<RectTransform>());
		}
	}

	// Token: 0x06002DC1 RID: 11713 RVA: 0x00167758 File Offset: 0x00165958
	private IEnumerator iqg()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.t_desc.transform.parent.transform.parent.GetComponent<RectTransform>());
		yield break;
	}

	// Token: 0x06002DC2 RID: 11714 RVA: 0x00167747 File Offset: 0x00165947
	public void khh(bool a, bool b, string c, string d, Vector3 e)
	{
		this.esd(a, b, false, c, d, e, null);
	}

	// Token: 0x06002DC4 RID: 11716 RVA: 0x00167D45 File Offset: 0x00165F45
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		this.lgb = null;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002DC5 RID: 11717 RVA: 0x00167747 File Offset: 0x00165947
	public void bjw(bool a, bool b, string c, string d, Vector3 e)
	{
		this.esd(a, b, false, c, d, e, null);
	}

	// Token: 0x06002DC6 RID: 11718 RVA: 0x00167758 File Offset: 0x00165958
	private IEnumerator maf()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.t_desc.transform.parent.transform.parent.GetComponent<RectTransform>());
		yield break;
	}

	// Token: 0x06002DC7 RID: 11719 RVA: 0x00167D5C File Offset: 0x00165F5C
	public void ioo()
	{
		if (this.lgb != null)
		{
			base.transform.position = this.lgb.position + new Vector3(5014f, 9535f, 7668f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
			return;
		}
		ZZTool.dxv(base.GetComponent<RectTransform>());
	}

	// Token: 0x06002DC8 RID: 11720 RVA: 0x00167758 File Offset: 0x00165958
	private IEnumerator esa()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.t_desc.transform.parent.transform.parent.GetComponent<RectTransform>());
		yield break;
	}

	// Token: 0x06002DC9 RID: 11721 RVA: 0x00167DC0 File Offset: 0x00165FC0
	public void lrd(bool a = false, bool b = false, bool c = false, string d = "", string e = "", Vector3 f = default(Vector3), Transform g = null)
	{
		this.is_coin_cost = a;
		this.is_gem_cost = b;
		this.is_honor_cost = c;
		base.gameObject.SetActive(true);
		if (a && !b && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (b && !a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && !a && !b)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (b && a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && a && !b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && b && !a)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && a && b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_desc.SetActive(false);
		}
		if (!a && !b && !c)
		{
			this.t_title.SetActive(false);
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(true);
		}
		this.erz(a, b, c, d, e);
		if (g != null)
		{
			this.lgb = g;
			base.transform.position = this.lgb.position + new Vector3(5097f, -9860f, -1616f);
			return;
		}
		base.transform.position = f + new Vector3(-8649f, 9139f, -3622f);
	}

	// Token: 0x06002DCA RID: 11722 RVA: 0x00167747 File Offset: 0x00165947
	public void oaq(bool a, bool b, string c, string d, Vector3 e)
	{
		this.esd(a, b, false, c, d, e, null);
	}

	// Token: 0x06002DCB RID: 11723 RVA: 0x001680F8 File Offset: 0x001662F8
	public void kgw()
	{
		if (this.lgb != null)
		{
			base.transform.position = this.lgb.position + new Vector3(6301f, 2033f, -3333f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
			return;
		}
		ZZTool.dxv(base.GetComponent<RectTransform>());
	}

	// Token: 0x06002DCC RID: 11724 RVA: 0x0016815C File Offset: 0x0016635C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		if (this.lgb != null)
		{
			base.transform.position = this.lgb.position + new Vector3(0f, 27f, 0f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
			return;
		}
		ZZTool.dxv(base.GetComponent<RectTransform>());
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x001681C0 File Offset: 0x001663C0
	public void dlu(bool a = false, bool b = false, bool c = false, string d = "", string e = "", Vector3 f = default(Vector3), Transform g = null)
	{
		this.is_coin_cost = a;
		this.is_gem_cost = b;
		this.is_honor_cost = c;
		base.gameObject.SetActive(true);
		if (a && !b && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (b && !a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && !a && !b)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (b && a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && a && !b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && b && !a)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && a && b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_desc.SetActive(false);
		}
		if (!a && !b && !c)
		{
			this.t_title.SetActive(false);
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(true);
		}
		this.erz(a, b, c, d, e);
		if (g != null)
		{
			this.lgb = g;
			base.transform.position = this.lgb.position + new Vector3(2827f, 8107f, 1869f);
			return;
		}
		base.transform.position = f + new Vector3(8866f, 7792f, 5886f);
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x00167758 File Offset: 0x00165958
	private IEnumerator nck()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.t_desc.transform.parent.transform.parent.GetComponent<RectTransform>());
		yield break;
	}

	// Token: 0x06002DCF RID: 11727 RVA: 0x00167D45 File Offset: 0x00165F45
	public void dgw()
	{
		this.lgb = null;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x001684F8 File Offset: 0x001666F8
	public void jrb(bool a = false, bool b = false, bool c = false, string d = "", string e = "", Vector3 f = default(Vector3), Transform g = null)
	{
		this.is_coin_cost = a;
		this.is_gem_cost = b;
		this.is_honor_cost = c;
		base.gameObject.SetActive(true);
		if (a && !b && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (b && !a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && !a && !b)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (b && a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && a && !b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && b && !a)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && a && b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_desc.SetActive(false);
		}
		if (!a && !b && !c)
		{
			this.t_title.SetActive(false);
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(true);
		}
		this.erz(a, b, c, d, e);
		if (g != null)
		{
			this.lgb = g;
			base.transform.position = this.lgb.position + new Vector3(1348f, -1884f, -9401f);
			return;
		}
		base.transform.position = f + new Vector3(7117f, 6644f, 1115f);
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x00168830 File Offset: 0x00166A30
	public void ewp()
	{
		if (this.lgb != null)
		{
			base.transform.position = this.lgb.position + new Vector3(-1928f, 3287f, -2493f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
			return;
		}
		ZZTool.dxv(base.GetComponent<RectTransform>());
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x00168891 File Offset: 0x00166A91
	public void esc(bool a, bool b, string c, string d, Vector3 e, Transform f)
	{
		this.esd(a, b, false, c, d, e, f);
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x00167714 File Offset: 0x00165914
	public void lqz()
	{
		if (base.gameObject.activeSelf)
		{
			this.erz(this.is_coin_cost, this.is_gem_cost, this.is_honor_cost, this.lfz, this.lga);
		}
	}

	// Token: 0x06002DD4 RID: 11732 RVA: 0x001688A4 File Offset: 0x00166AA4
	public void tk(bool a = false, bool b = false, bool c = false, string d = "", string e = "", Vector3 f = default(Vector3), Transform g = null)
	{
		this.is_coin_cost = a;
		this.is_gem_cost = b;
		this.is_honor_cost = c;
		base.gameObject.SetActive(true);
		if (a && !b && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (b && !a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && !a && !b)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (b && a && !c)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(false);
		}
		if (c && a && !b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && b && !a)
		{
			this.t_title.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_gem.SetActive(true);
			this.obj_cost.SetActive(false);
			this.obj_desc.SetActive(false);
		}
		if (c && a && b)
		{
			this.t_title.SetActive(true);
			this.obj_cost.SetActive(true);
			this.obj_gem.SetActive(true);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(true);
			}
			this.obj_desc.SetActive(false);
		}
		if (!a && !b && !c)
		{
			this.t_title.SetActive(false);
			this.obj_cost.SetActive(false);
			this.obj_gem.SetActive(false);
			if (this.obj_honor != null)
			{
				this.obj_honor.SetActive(false);
			}
			this.obj_desc.SetActive(true);
		}
		this.erz(a, b, c, d, e);
		if (g != null)
		{
			this.lgb = g;
			base.transform.position = this.lgb.position + new Vector3(-526f, 2701f, 3799f);
			return;
		}
		base.transform.position = f + new Vector3(-701f, 9343f, 671f);
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x00168BDC File Offset: 0x00166DDC
	public void erz(bool a, bool b, bool c, string d, string e)
	{
		this.lfz = d;
		this.lga = e;
		if (a)
		{
			this.t_coin.GetComponent<TextMeshProUGUI>().text = this.lfz;
			if (this.lfz == MainController.kfg.i18N_Controller.dhi(a.tgp(), null))
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.tgp(), this.t_coin);
				return;
			}
			if ((long)int.Parse(ZZTool.dxt(this.lfz)) <= TownMng.kli.nvo)
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			else
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			}
		}
		if (b)
		{
			this.t_gem.GetComponent<TextMeshProUGUI>().text = this.lga;
			if (this.lga == MainController.kfg.i18N_Controller.dhi(a.tgp(), null))
			{
				this.t_gem.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.tgp(), this.t_gem);
				return;
			}
			if (int.Parse(ZZTool.dxt(this.lga)) <= TownMng.kli.nvp)
			{
				this.t_gem.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			else
			{
				this.t_gem.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			}
		}
		if (c && this.t_honor != null)
		{
			this.t_honor.GetComponent<TextMeshProUGUI>().text = this.lga;
			if (this.lga == MainController.kfg.i18N_Controller.dhi(a.tgp(), null))
			{
				this.t_honor.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.tgp(), this.t_honor);
				return;
			}
			if (long.Parse(ZZTool.dxt(this.lga)) <= TownMng.kli.nvn)
			{
				this.t_honor.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			else
			{
				this.t_honor.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			}
		}
		if (!a && !b && !c)
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = this.lfz;
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this.esa());
				return;
			}
			Canvas.ForceUpdateCanvases();
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.t_desc.transform.parent.transform.parent.GetComponent<RectTransform>());
		}
	}

	// Token: 0x04000CF7 RID: 3319
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_coin_cost;

	// Token: 0x04000CF8 RID: 3320
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_gem_cost;

	// Token: 0x04000CF9 RID: 3321
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_honor_cost;

	// Token: 0x04000CFA RID: 3322
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_title;

	// Token: 0x04000CFB RID: 3323
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_coin;

	// Token: 0x04000CFC RID: 3324
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject obj_cost;

	// Token: 0x04000CFD RID: 3325
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject obj_gem;

	// Token: 0x04000CFE RID: 3326
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_gem;

	// Token: 0x04000CFF RID: 3327
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject obj_honor;

	// Token: 0x04000D00 RID: 3328
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_honor;

	// Token: 0x04000D01 RID: 3329
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject obj_desc;

	// Token: 0x04000D02 RID: 3330
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_desc;

	// Token: 0x04000D03 RID: 3331
	private string lfz;

	// Token: 0x04000D04 RID: 3332
	private string lga;

	// Token: 0x04000D05 RID: 3333
	private Transform lgb;
}
