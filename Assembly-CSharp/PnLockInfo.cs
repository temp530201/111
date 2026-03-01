using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200023E RID: 574
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnLockInfo : MonoBehaviour
{
	// Token: 0x06002FBA RID: 12218 RVA: 0x00178345 File Offset: 0x00176545
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (this.current_condition_id != a.s() && this.monster_id != a.s())
		{
			this.exv(this.current_condition_id, this.monster_id);
		}
	}

	// Token: 0x06002FBB RID: 12219 RVA: 0x00178380 File Offset: 0x00176580
	public void bqm(string a, string b)
	{
		if (a == a.wbz())
		{
			return;
		}
		MainController.kfg.i18N_Controller.dhb(this.t_desc);
		UnlockConditionMng.kln.dce(b).dbz();
		UnlockCondition.Unit_Condition unit_Condition = UnlockConditionMng.kln.dcd(a, b);
		this.exs(MainController.kfg.i18N_Controller.dhe(unit_Condition.nvu, null), unit_Condition.nvs, unit_Condition.nvt.ToString(), unit_Condition.current_value.ToString());
		this.ext(unit_Condition.current_value / unit_Condition.nvt);
	}

	// Token: 0x06002FBC RID: 12220 RVA: 0x0017841C File Offset: 0x0017661C
	public void ext(float a)
	{
		this.slider.GetComponent<Slider>().value = a;
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x0017842F File Offset: 0x0017662F
	public void exw()
	{
		this.exu(this.current_condition_id, this.monster_id);
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002FBF RID: 12223 RVA: 0x0017844F File Offset: 0x0017664F
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		this.current_condition_id = a.s();
		this.monster_id = a.s();
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x00178473 File Offset: 0x00176673
	public void kkj()
	{
		if (this.current_condition_id != a.wca() && this.monster_id != a.wcb())
		{
			this.exv(this.current_condition_id, this.monster_id);
		}
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x001784AB File Offset: 0x001766AB
	public void ldw(string a, string b)
	{
		this.exv(a, b);
		this.current_condition_id = a;
		this.monster_id = b;
	}

	// Token: 0x06002FC2 RID: 12226 RVA: 0x001784C3 File Offset: 0x001766C3
	public void kgh(string a, string b, string c, string d)
	{
		this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Format(a, MainController.kfg.i18N_Controller.dhe(cs.nrp.bur(b), null), c, d);
	}

	// Token: 0x06002FC3 RID: 12227 RVA: 0x001784AB File Offset: 0x001766AB
	public void exu(string a, string b)
	{
		this.exv(a, b);
		this.current_condition_id = a;
		this.monster_id = b;
	}

	// Token: 0x06002FC4 RID: 12228 RVA: 0x001784C3 File Offset: 0x001766C3
	public void exs(string a, string b, string c, string d)
	{
		this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Format(a, MainController.kfg.i18N_Controller.dhe(cs.nrp.bur(b), null), c, d);
	}

	// Token: 0x06002FC5 RID: 12229 RVA: 0x001784F9 File Offset: 0x001766F9
	public void kll()
	{
		if (this.current_condition_id != a.wcc() && this.monster_id != a.wcd())
		{
			this.exv(this.current_condition_id, this.monster_id);
		}
	}

	// Token: 0x06002FC6 RID: 12230 RVA: 0x00178531 File Offset: 0x00176731
	public void khb()
	{
		base.gameObject.SetActive(false);
		this.current_condition_id = a.wce();
		this.monster_id = a.wcf();
	}

	// Token: 0x06002FC7 RID: 12231 RVA: 0x001784AB File Offset: 0x001766AB
	public void hri(string a, string b)
	{
		this.exv(a, b);
		this.current_condition_id = a;
		this.monster_id = b;
	}

	// Token: 0x06002FC8 RID: 12232 RVA: 0x00178555 File Offset: 0x00176755
	public void ict()
	{
		base.gameObject.SetActive(false);
		this.current_condition_id = a.wcg();
		this.monster_id = a.wch();
	}

	// Token: 0x06002FC9 RID: 12233 RVA: 0x00178579 File Offset: 0x00176779
	public void mgh()
	{
		base.gameObject.SetActive(false);
		this.current_condition_id = a.wci();
		this.monster_id = a.wcj();
	}

	// Token: 0x06002FCA RID: 12234 RVA: 0x001785A0 File Offset: 0x001767A0
	public void exv(string a, string b)
	{
		if (a == a.s())
		{
			return;
		}
		MainController.kfg.i18N_Controller.dhb(this.t_desc);
		UnlockConditionMng.kln.dce(b).dbz();
		UnlockCondition.Unit_Condition unit_Condition = UnlockConditionMng.kln.dcd(a, b);
		this.exs(MainController.kfg.i18N_Controller.dhe(unit_Condition.nvu, null), unit_Condition.nvs, unit_Condition.nvt.ToString(), unit_Condition.current_value.ToString());
		this.ext(unit_Condition.current_value / unit_Condition.nvt);
	}

	// Token: 0x06002FCB RID: 12235 RVA: 0x0017863C File Offset: 0x0017683C
	public void ktz()
	{
		base.gameObject.SetActive(false);
		this.current_condition_id = a.wck();
		this.monster_id = a.wcl();
	}

	// Token: 0x06002FCC RID: 12236 RVA: 0x0017842F File Offset: 0x0017662F
	public void cti()
	{
		this.exu(this.current_condition_id, this.monster_id);
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002FCD RID: 12237 RVA: 0x00178660 File Offset: 0x00176860
	public void hky(string a, string b)
	{
		if (a == a.wcm())
		{
			return;
		}
		MainController.kfg.i18N_Controller.dhb(this.t_desc);
		UnlockConditionMng.kln.dce(b).dbz();
		UnlockCondition.Unit_Condition unit_Condition = UnlockConditionMng.kln.dcd(a, b);
		this.exs(MainController.kfg.i18N_Controller.dhe(unit_Condition.nvu, null), unit_Condition.nvs, unit_Condition.nvt.ToString(), unit_Condition.current_value.ToString());
		this.ext(unit_Condition.current_value / unit_Condition.nvt);
	}

	// Token: 0x06002FCE RID: 12238 RVA: 0x001786FC File Offset: 0x001768FC
	public void fgf(string a, string b)
	{
		if (a == a.wcn())
		{
			return;
		}
		MainController.kfg.i18N_Controller.dhb(this.t_desc);
		UnlockConditionMng.kln.dce(b).dbz();
		UnlockCondition.Unit_Condition unit_Condition = UnlockConditionMng.kln.dcd(a, b);
		this.exs(MainController.kfg.i18N_Controller.dhe(unit_Condition.nvu, null), unit_Condition.nvs, unit_Condition.nvt.ToString(), unit_Condition.current_value.ToString());
		this.ext(unit_Condition.current_value / unit_Condition.nvt);
	}

	// Token: 0x04000DB0 RID: 3504
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc;

	// Token: 0x04000DB1 RID: 3505
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject slider;

	// Token: 0x04000DB2 RID: 3506
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string current_condition_id;

	// Token: 0x04000DB3 RID: 3507
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string monster_id;
}
