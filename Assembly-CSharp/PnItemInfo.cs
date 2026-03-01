using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200023D RID: 573
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnItemInfo : MonoBehaviour
{
	// Token: 0x06002FAA RID: 12202 RVA: 0x00177E67 File Offset: 0x00176067
	public static void exr()
	{
		PnItemInfo.ljh.Clear();
		PnItemInfo.lji = false;
	}

	// Token: 0x06002FAB RID: 12203 RVA: 0x00177E7C File Offset: 0x0017607C
	public List<string> ccp(string a)
	{
		PnItemInfo.exo();
		List<string> list;
		if (PnItemInfo.ljh.TryGetValue(a, out list))
		{
			return new List<string>(list);
		}
		return new List<string>();
	}

	// Token: 0x06002FAC RID: 12204 RVA: 0x00117E98 File Offset: 0x00116098
	public void hha()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002FAD RID: 12205 RVA: 0x00177E67 File Offset: 0x00176067
	public static void gfo()
	{
		PnItemInfo.ljh.Clear();
		PnItemInfo.lji = false;
	}

	// Token: 0x06002FAE RID: 12206 RVA: 0x00177EAC File Offset: 0x001760AC
	public List<string> kck(string a)
	{
		PnItemInfo.exo();
		List<string> list;
		if (PnItemInfo.ljh.TryGetValue(a, out list))
		{
			return new List<string>(list);
		}
		return new List<string>();
	}

	// Token: 0x06002FB0 RID: 12208 RVA: 0x00177EDC File Offset: 0x001760DC
	public List<string> exq(string a)
	{
		PnItemInfo.exo();
		List<string> list;
		if (PnItemInfo.ljh.TryGetValue(a, out list))
		{
			return new List<string>(list);
		}
		return new List<string>();
	}

	// Token: 0x06002FB1 RID: 12209 RVA: 0x00117E98 File Offset: 0x00116098
	public void nfy()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002FB2 RID: 12210 RVA: 0x00177F0C File Offset: 0x0017610C
	private static void exo()
	{
		if (PnItemInfo.lji)
		{
			return;
		}
		PnItemInfo.ljh.Clear();
		foreach (lc lc in ld.gpy())
		{
			if (!string.IsNullOrEmpty(lc.mci))
			{
				string[] array = lc.mci.Split('|', StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (!string.IsNullOrEmpty(text))
					{
						if (!PnItemInfo.ljh.ContainsKey(text))
						{
							PnItemInfo.ljh[text] = new List<string>();
						}
						if (!PnItemInfo.ljh[text].Contains(lc.mbk))
						{
							PnItemInfo.ljh[text].Add(lc.mbk);
						}
					}
				}
			}
		}
		PnItemInfo.lji = true;
	}

	// Token: 0x06002FB3 RID: 12211 RVA: 0x00178004 File Offset: 0x00176204
	public void exn(string a)
	{
		base.gameObject.SetActive(true);
		this.item_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(kt.gju(a).lzi, null);
		this.item_cost.GetComponent<TextMeshProUGUI>().text = kt.gju(a).lzl;
		Sprite sprite = null;
		List<string> list = this.exq(a);
		if (list != null && list.Count > 0)
		{
			lc lc = ld.gpw(list[0]);
			if (lc != null && !string.IsNullOrEmpty(lc.mcc))
			{
				sprite = Resources.Load<Sprite>(lc.mcc);
			}
		}
		else
		{
			if (a == a.tlp())
			{
				sprite = this.img_burnmonster;
			}
			if (a == a.gba())
			{
				sprite = this.img_field;
			}
			if (a == a.mqz() || a == a.mra() || a == a.mrb())
			{
				sprite = this.img_foxmerchant;
			}
		}
		Image component = this.img_monster.GetComponent<Image>();
		component.sprite = sprite;
		if (sprite != null)
		{
			component.gameObject.SetActive(true);
			component.SetNativeSize();
			float width = sprite.rect.width;
			float height = sprite.rect.height;
			Vector2 pivot = sprite.pivot;
			Vector2 vector = new Vector2(pivot.x / width, pivot.y / height);
			this.img_monster.GetComponent<RectTransform>().pivot = vector;
			this.img_monster.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
			return;
		}
		component.sprite = null;
		component.gameObject.SetActive(false);
		this.img_monster.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
	}

	// Token: 0x06002FB4 RID: 12212 RVA: 0x001781D7 File Offset: 0x001763D7
	// Note: this type is marked as 'beforefieldinit'.
	static PnItemInfo()
	{
		b.b();
		PnItemInfo.ljh = new Dictionary<string, List<string>>();
		PnItemInfo.lji = false;
	}

	// Token: 0x06002FB5 RID: 12213 RVA: 0x001781F0 File Offset: 0x001763F0
	public List<string> imy(string a)
	{
		PnItemInfo.exo();
		List<string> list;
		if (PnItemInfo.ljh.TryGetValue(a, out list))
		{
			return new List<string>(list);
		}
		return new List<string>();
	}

	// Token: 0x06002FB6 RID: 12214 RVA: 0x00178220 File Offset: 0x00176420
	private static void dqf()
	{
		if (PnItemInfo.lji)
		{
			return;
		}
		PnItemInfo.ljh.Clear();
		foreach (lc lc in ld.gpy())
		{
			if (!string.IsNullOrEmpty(lc.mci))
			{
				string[] array = lc.mci.Split((char)(-66), StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (!string.IsNullOrEmpty(text))
					{
						if (!PnItemInfo.ljh.ContainsKey(text))
						{
							PnItemInfo.ljh[text] = new List<string>();
						}
						if (!PnItemInfo.ljh[text].Contains(lc.mbk))
						{
							PnItemInfo.ljh[text].Add(lc.mbk);
						}
					}
				}
			}
		}
		PnItemInfo.lji = true;
	}

	// Token: 0x06002FB7 RID: 12215 RVA: 0x00177E67 File Offset: 0x00176067
	public static void ffg()
	{
		PnItemInfo.ljh.Clear();
		PnItemInfo.lji = false;
	}

	// Token: 0x06002FB8 RID: 12216 RVA: 0x00178318 File Offset: 0x00176518
	public List<string> ejb(string a)
	{
		PnItemInfo.exo();
		List<string> list;
		if (PnItemInfo.ljh.TryGetValue(a, out list))
		{
			return new List<string>(list);
		}
		return new List<string>();
	}

	// Token: 0x06002FB9 RID: 12217 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04000DA8 RID: 3496
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject item_name;

	// Token: 0x04000DA9 RID: 3497
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject item_cost;

	// Token: 0x04000DAA RID: 3498
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img_monster;

	// Token: 0x04000DAB RID: 3499
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_field;

	// Token: 0x04000DAC RID: 3500
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_burnmonster;

	// Token: 0x04000DAD RID: 3501
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_foxmerchant;

	// Token: 0x04000DAE RID: 3502
	private static Dictionary<string, List<string>> ljh;

	// Token: 0x04000DAF RID: 3503
	private static bool lji;
}
