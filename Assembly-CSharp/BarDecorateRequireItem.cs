using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001DF RID: 479
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BarDecorateRequireItem : MonoBehaviour
{
	// Token: 0x060026E2 RID: 9954 RVA: 0x00133B39 File Offset: 0x00131D39
	public void gvt(string a, string b, string c)
	{
		this.require_item_id = a;
		this.require_item_count = b;
		this.decorate_id = c;
		this.eek();
	}

	// Token: 0x060026E3 RID: 9955 RVA: 0x00133B39 File Offset: 0x00131D39
	public void lxv(string a, string b, string c)
	{
		this.require_item_id = a;
		this.require_item_count = b;
		this.decorate_id = c;
		this.eek();
	}

	// Token: 0x060026E4 RID: 9956 RVA: 0x00133B58 File Offset: 0x00131D58
	private List<string> eel(string a)
	{
		List<string> list = new List<string>();
		foreach (lc lc in ld.gpy())
		{
			if (!string.IsNullOrEmpty(lc.mci))
			{
				string[] array = lc.mci.Split('|', StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Trim() == a)
					{
						list.Add(MainController.kfg.i18N_Controller.dhe(lc.mbl, null));
						break;
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060026E5 RID: 9957 RVA: 0x00133C08 File Offset: 0x00131E08
	public void eek()
	{
		this.img_item.sprite = Resources.Load<Sprite>(kt.gju(this.require_item_id).lzj);
		int num;
		if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(this.require_item_id))
		{
			num = MenuDataManager.kfu.inventoryDataDict[this.require_item_id];
		}
		else
		{
			num = 0;
		}
		List<string> list = this.eel(this.require_item_id);
		string text;
		if (list.Count == 0)
		{
			if (this.require_item_id == a.tlp())
			{
				text = MainController.kfg.i18N_Controller.dhi(a.tlq(), null);
			}
			else
			{
				text = MainController.kfg.i18N_Controller.dhe(kt.gju(this.require_item_id).lzi, null);
			}
		}
		else if (list.Count > 1)
		{
			text = list[0] + a.tlr();
		}
		else
		{
			text = list[0];
		}
		this.t_item_current.text = num.ToString();
		if (num >= int.Parse(this.require_item_count))
		{
			this.t_item_current.color = gm.kud;
		}
		else
		{
			this.t_item_current.color = gm.kuc;
		}
		this.t_item_require.text = this.require_item_count;
		this.t_monster_name.text = text;
	}

	// Token: 0x060026E6 RID: 9958 RVA: 0x00133D4C File Offset: 0x00131F4C
	public void nff()
	{
		this.img_item.sprite = Resources.Load<Sprite>(kt.gju(this.require_item_id).lzj);
		int num;
		if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(this.require_item_id))
		{
			num = MenuDataManager.kfu.inventoryDataDict[this.require_item_id];
		}
		else
		{
			num = 0;
		}
		List<string> list = this.eel(this.require_item_id);
		string text;
		if (list.Count == 0)
		{
			if (this.require_item_id == a.tls())
			{
				text = MainController.kfg.i18N_Controller.dhi(a.tlt(), null);
			}
			else
			{
				text = MainController.kfg.i18N_Controller.dhe(kt.gju(this.require_item_id).lzi, null);
			}
		}
		else if (list.Count > 1)
		{
			text = list[0] + a.tlu();
		}
		else
		{
			text = list[0];
		}
		this.t_item_current.text = num.ToString();
		if (num >= int.Parse(this.require_item_count))
		{
			this.t_item_current.color = gm.kud;
		}
		else
		{
			this.t_item_current.color = gm.kuc;
		}
		this.t_item_require.text = this.require_item_count;
		this.t_monster_name.text = text;
	}

	// Token: 0x060026E7 RID: 9959 RVA: 0x00133B39 File Offset: 0x00131D39
	public void eej(string a, string b, string c)
	{
		this.require_item_id = a;
		this.require_item_count = b;
		this.decorate_id = c;
		this.eek();
	}

	// Token: 0x060026E8 RID: 9960 RVA: 0x00133E90 File Offset: 0x00132090
	public void dxq()
	{
		this.img_item.sprite = Resources.Load<Sprite>(kt.gju(this.require_item_id).lzj);
		int num;
		if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(this.require_item_id))
		{
			num = MenuDataManager.kfu.inventoryDataDict[this.require_item_id];
		}
		else
		{
			num = 0;
		}
		List<string> list = this.eel(this.require_item_id);
		string text;
		if (list.Count == 0)
		{
			if (this.require_item_id == a.tlv())
			{
				text = MainController.kfg.i18N_Controller.dhi(a.tlw(), null);
			}
			else
			{
				text = MainController.kfg.i18N_Controller.dhe(kt.gju(this.require_item_id).lzi, null);
			}
		}
		else if (list.Count > 1)
		{
			text = list[0] + a.tlx();
		}
		else
		{
			text = list[0];
		}
		this.t_item_current.text = num.ToString();
		if (num >= int.Parse(this.require_item_count))
		{
			this.t_item_current.color = gm.kud;
		}
		else
		{
			this.t_item_current.color = gm.kuc;
		}
		this.t_item_require.text = this.require_item_count;
		this.t_monster_name.text = text;
	}

	// Token: 0x060026EA RID: 9962 RVA: 0x00133FD4 File Offset: 0x001321D4
	public void nja()
	{
		this.img_item.sprite = Resources.Load<Sprite>(kt.gju(this.require_item_id).lzj);
		int num;
		if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(this.require_item_id))
		{
			num = MenuDataManager.kfu.inventoryDataDict[this.require_item_id];
		}
		else
		{
			num = 0;
		}
		List<string> list = this.eel(this.require_item_id);
		string text;
		if (list.Count == 0)
		{
			if (this.require_item_id == a.tly())
			{
				text = MainController.kfg.i18N_Controller.dhi(a.tlz(), null);
			}
			else
			{
				text = MainController.kfg.i18N_Controller.dhe(kt.gju(this.require_item_id).lzi, null);
			}
		}
		else if (list.Count > 1)
		{
			text = list[0] + a.tma();
		}
		else
		{
			text = list[0];
		}
		this.t_item_current.text = num.ToString();
		if (num >= int.Parse(this.require_item_count))
		{
			this.t_item_current.color = gm.kud;
		}
		else
		{
			this.t_item_current.color = gm.kuc;
		}
		this.t_item_require.text = this.require_item_count;
		this.t_monster_name.text = text;
	}

	// Token: 0x060026EB RID: 9963 RVA: 0x00134118 File Offset: 0x00132318
	private List<string> bqk(string a)
	{
		List<string> list = new List<string>();
		foreach (lc lc in ld.gpy())
		{
			if (!string.IsNullOrEmpty(lc.mci))
			{
				string[] array = lc.mci.Split('B', StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Trim() == a)
					{
						list.Add(MainController.kfg.i18N_Controller.dhe(lc.mbl, null));
						break;
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060026EC RID: 9964 RVA: 0x001341C8 File Offset: 0x001323C8
	private List<string> kfh(string a)
	{
		List<string> list = new List<string>();
		foreach (lc lc in ld.gpy())
		{
			if (!string.IsNullOrEmpty(lc.mci))
			{
				string[] array = lc.mci.Split((char)(-88), StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Trim() == a)
					{
						list.Add(MainController.kfg.i18N_Controller.dhe(lc.mbl, null));
						break;
					}
				}
			}
		}
		return list;
	}

	// Token: 0x04000AE7 RID: 2791
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string require_item_id;

	// Token: 0x04000AE8 RID: 2792
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string require_item_count;

	// Token: 0x04000AE9 RID: 2793
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string decorate_id;

	// Token: 0x04000AEA RID: 2794
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image img_item;

	// Token: 0x04000AEB RID: 2795
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_item_current;

	// Token: 0x04000AEC RID: 2796
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_item_require;

	// Token: 0x04000AED RID: 2797
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_monster_name;
}
