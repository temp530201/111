using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200022B RID: 555
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnEggInfo : MonoBehaviour
{
	// Token: 0x06002DA5 RID: 11685 RVA: 0x00166E7E File Offset: 0x0016507E
	public void err(EggManager a)
	{
		this.cur_egg = a;
		this.eru();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x00166E99 File Offset: 0x00165099
	public void dcl()
	{
		this.cur_egg.eggUnit.isHatchFinished = true;
		this.ers();
	}

	// Token: 0x06002DA7 RID: 11687 RVA: 0x00166EB4 File Offset: 0x001650B4
	public void cqv()
	{
		if (this.cur_egg == null)
		{
			return;
		}
		foreach (object obj in this.contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		Sprite sprite = null;
		foreach (char c in this.cur_egg.eggUnit.egg_gene.ToCharArray())
		{
			switch (c)
			{
			case '.':
				sprite = this.gene_a;
				break;
			case '/':
				sprite = this.gene_b;
				break;
			case '0':
				sprite = this.gene_c;
				break;
			case '1':
				sprite = this.gene_d;
				break;
			case '2':
				sprite = this.gene_e;
				break;
			case '3':
				sprite = this.gene_f;
				break;
			default:
				if ((int)c != -1)
				{
					if ((int)c == -46)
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
		if (this.cur_egg.eggUnit.isHatchFinished)
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = this.cur_egg.gameObject;
			this.hatch_btn.SetActive(true);
		}
		else
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = null;
			this.hatch_btn.SetActive(false);
		}
		this.contentTrans.GetComponent<GridLayoutGroup>().constraintCount = this.cur_egg.eggUnit.egg_gene.Length;
	}

	// Token: 0x06002DA8 RID: 11688 RVA: 0x001670A0 File Offset: 0x001652A0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		this.ers();
	}

	// Token: 0x06002DA9 RID: 11689 RVA: 0x001670A8 File Offset: 0x001652A8
	public void okc()
	{
		if (this.cur_egg == null)
		{
			return;
		}
		foreach (object obj in this.contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		Sprite sprite = null;
		foreach (char c in this.cur_egg.eggUnit.egg_gene.ToCharArray())
		{
			switch (c)
			{
			case 'ￓ':
				sprite = this.gene_a;
				break;
			case 'ￔ':
				sprite = this.gene_b;
				break;
			case 'ￕ':
				sprite = this.gene_c;
				break;
			case 'ￖ':
				sprite = this.gene_d;
				break;
			case 'ￗ':
				sprite = this.gene_e;
				break;
			case '\uffd8':
				sprite = this.gene_f;
				break;
			default:
				if (c != 'B')
				{
					if ((int)c == -49)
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
		if (this.cur_egg.eggUnit.isHatchFinished)
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = this.cur_egg.gameObject;
			this.hatch_btn.SetActive(true);
		}
		else
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = null;
			this.hatch_btn.SetActive(false);
		}
		this.contentTrans.GetComponent<GridLayoutGroup>().constraintCount = this.cur_egg.eggUnit.egg_gene.Length;
	}

	// Token: 0x06002DAA RID: 11690 RVA: 0x00167294 File Offset: 0x00165494
	public void ert()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.cur_egg.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		base.transform.Find(a.vnf()).localPosition = new Vector3((float)(-(float)(this.contentTrans.childCount - 1) * 8 - 3), 0f, 0f);
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x00167324 File Offset: 0x00165524
	public void eru()
	{
		if (this.cur_egg == null)
		{
			return;
		}
		foreach (object obj in this.contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		Sprite sprite = null;
		foreach (char c in this.cur_egg.eggUnit.egg_gene.ToCharArray())
		{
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
		if (this.cur_egg.eggUnit.isHatchFinished)
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = this.cur_egg.gameObject;
			this.hatch_btn.SetActive(true);
		}
		else
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = null;
			this.hatch_btn.SetActive(false);
		}
		this.contentTrans.GetComponent<GridLayoutGroup>().constraintCount = this.cur_egg.eggUnit.egg_gene.Length;
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x00167510 File Offset: 0x00165710
	public void bcv()
	{
		if (this.cur_egg == null)
		{
			return;
		}
		this.ert();
	}

	// Token: 0x06002DAD RID: 11693 RVA: 0x00167528 File Offset: 0x00165728
	public void nxl()
	{
		if (this.cur_egg == null)
		{
			return;
		}
		foreach (object obj in this.contentTrans)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		Sprite sprite = null;
		foreach (char c in this.cur_egg.eggUnit.egg_gene.ToCharArray())
		{
			switch (c)
			{
			case 'ﾫ':
				sprite = this.gene_a;
				break;
			case 'ﾬ':
				sprite = this.gene_b;
				break;
			case 'ﾭ':
				sprite = this.gene_c;
				break;
			case 'ﾮ':
				sprite = this.gene_d;
				break;
			case 'ﾯ':
				sprite = this.gene_e;
				break;
			case 'ﾰ':
				sprite = this.gene_f;
				break;
			default:
				if ((int)c != -3)
				{
					if (c == '\'')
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
				global::UnityEngine.Object.Instantiate<GameObject>(this.gene_icon_prefab, this.contentTrans).GetComponent<Image>().sprite = sprite;
			}
		}
		if (this.cur_egg.eggUnit.isHatchFinished)
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = this.cur_egg.gameObject;
			this.hatch_btn.SetActive(true);
		}
		else
		{
			this.hatch_btn.GetComponent<BtnEggHatch>().target = null;
			this.hatch_btn.SetActive(false);
		}
		this.contentTrans.GetComponent<GridLayoutGroup>().constraintCount = this.cur_egg.eggUnit.egg_gene.Length;
	}

	// Token: 0x06002DAE RID: 11694 RVA: 0x00166E7E File Offset: 0x0016507E
	public void hjg(EggManager a)
	{
		this.cur_egg = a;
		this.eru();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002DAF RID: 11695 RVA: 0x00166E99 File Offset: 0x00165099
	public void izn()
	{
		this.cur_egg.eggUnit.isHatchFinished = true;
		this.ers();
	}

	// Token: 0x06002DB0 RID: 11696 RVA: 0x00167510 File Offset: 0x00165710
	public void ers()
	{
		if (this.cur_egg == null)
		{
			return;
		}
		this.ert();
	}

	// Token: 0x06002DB1 RID: 11697 RVA: 0x00117E98 File Offset: 0x00116098
	public void ksr()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002DB2 RID: 11698 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002DB3 RID: 11699 RVA: 0x00117E98 File Offset: 0x00116098
	public void nym()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002DB5 RID: 11701 RVA: 0x00166E99 File Offset: 0x00165099
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnBtnDebugCDFinishClick()
	{
		this.cur_egg.eggUnit.isHatchFinished = true;
		this.ers();
	}

	// Token: 0x06002DB6 RID: 11702 RVA: 0x00166E99 File Offset: 0x00165099
	public void iye()
	{
		this.cur_egg.eggUnit.isHatchFinished = true;
		this.ers();
	}

	// Token: 0x06002DB7 RID: 11703 RVA: 0x00166E99 File Offset: 0x00165099
	public void hye()
	{
		this.cur_egg.eggUnit.isHatchFinished = true;
		this.ers();
	}

	// Token: 0x06002DB8 RID: 11704 RVA: 0x00166E7E File Offset: 0x0016507E
	public void evn(EggManager a)
	{
		this.cur_egg = a;
		this.eru();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002DB9 RID: 11705 RVA: 0x00166E7E File Offset: 0x0016507E
	public void cda(EggManager a)
	{
		this.cur_egg = a;
		this.eru();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002DBA RID: 11706 RVA: 0x00166E7E File Offset: 0x0016507E
	public void bfi(EggManager a)
	{
		this.cur_egg = a;
		this.eru();
		base.gameObject.SetActive(true);
	}

	// Token: 0x04000CEB RID: 3307
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public EggManager cur_egg;

	// Token: 0x04000CEC RID: 3308
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hatch_btn;

	// Token: 0x04000CED RID: 3309
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform contentTrans;

	// Token: 0x04000CEE RID: 3310
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gene_icon_prefab;

	// Token: 0x04000CEF RID: 3311
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_a;

	// Token: 0x04000CF0 RID: 3312
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_b;

	// Token: 0x04000CF1 RID: 3313
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_c;

	// Token: 0x04000CF2 RID: 3314
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_d;

	// Token: 0x04000CF3 RID: 3315
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_e;

	// Token: 0x04000CF4 RID: 3316
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_f;

	// Token: 0x04000CF5 RID: 3317
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_xy;

	// Token: 0x04000CF6 RID: 3318
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug_cd_finish;
}
