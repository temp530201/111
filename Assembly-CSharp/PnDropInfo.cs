using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000222 RID: 546
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnDropInfo : MonoBehaviour
{
	// Token: 0x06002D3B RID: 11579 RVA: 0x0016425F File Offset: 0x0016245F
	public void bjl()
	{
		this.lfq = true;
	}

	// Token: 0x06002D3C RID: 11580 RVA: 0x00164268 File Offset: 0x00162468
	private string efa(string a)
	{
		foreach (lc lc in ld.gpy())
		{
			if (lc.mci == a)
			{
				return lc.mbk;
			}
		}
		return string.Empty;
	}

	// Token: 0x06002D3D RID: 11581 RVA: 0x001642D4 File Offset: 0x001624D4
	private GameObject erd()
	{
		if (this.lfu.Count > 0)
		{
			GameObject gameObject = this.lfu[this.lfu.Count - 1];
			this.lfu.RemoveAt(this.lfu.Count - 1);
			gameObject.SetActive(true);
			return gameObject;
		}
		return global::UnityEngine.Object.Instantiate<GameObject>(this.iteminfo_prefab, this.content);
	}

	// Token: 0x06002D3E RID: 11582 RVA: 0x00164338 File Offset: 0x00162538
	private string dqz(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.vma();
		}
		if (a.Length >= 4)
		{
			return a.Substring(a.Length - 4);
		}
		return a;
	}

	// Token: 0x06002D3F RID: 11583 RVA: 0x00164364 File Offset: 0x00162564
	public void jzm(string a)
	{
		if (a == this.lfp && !this.lfq && !this.lfr)
		{
			return;
		}
		this.lfp = a;
		this.lfq = false;
		this.lfr = false;
		PnDropInfo.MonsterDropData monsterDropData = this.era(a);
		if (this.t_drop_coin != null)
		{
			MainController.kfg.i18N_Controller.dhb(this.t_drop_coin);
			this.t_drop_coin.GetComponent<TextMeshProUGUI>().text = monsterDropData.coinDrop.ToString();
		}
		if (this.t_monster_name != null)
		{
			this.t_monster_name.GetComponent<TextMeshProUGUI>().text = monsterDropData.monsterName;
		}
		this.erb(monsterDropData);
		this.lfo = true;
	}

	// Token: 0x06002D40 RID: 11584 RVA: 0x00164420 File Offset: 0x00162620
	private void erb(PnDropInfo.MonsterDropData a)
	{
		foreach (GameObject gameObject in this.lfv)
		{
			gameObject.SetActive(false);
			this.lfu.Add(gameObject);
		}
		this.lfv.Clear();
		List<ValueTuple<GameObject, string>> list = new List<ValueTuple<GameObject, string>>();
		foreach (PnDropInfo.DropItemInfo dropItemInfo in a.dropItems)
		{
			GameObject gameObject2 = this.erd();
			this.ere(gameObject2, dropItemInfo.itemName, dropItemInfo.iconPath, dropItemInfo.dropRate);
			string text = this.erc(dropItemInfo.itemId);
			list.Add(new ValueTuple<GameObject, string>(gameObject2, text));
		}
		foreach (PnDropInfo.DropDecorateInfo dropDecorateInfo in a.dropDecorates)
		{
			GameObject gameObject3 = this.erd();
			this.erf(gameObject3, dropDecorateInfo.decorateName, dropDecorateInfo.iconPath, dropDecorateInfo.dropRate / 100f / (1f + (float)dropDecorateInfo.killCount * dropDecorateInfo.dropRate / 100f), dropDecorateInfo.decorateId);
			string text2 = this.erc(dropDecorateInfo.decorateId);
			list.Add(new ValueTuple<GameObject, string>(gameObject3, text2));
		}
		list = list.OrderBy(new Func<ValueTuple<GameObject, string>, string>(PnDropInfo.<>c.<>9.equ)).ToList<ValueTuple<GameObject, string>>();
		for (int i = 0; i < list.Count; i++)
		{
			GameObject item = list[i].Item1;
			item.transform.SetSiblingIndex(i);
			this.lfv.Add(item);
		}
	}

	// Token: 0x06002D41 RID: 11585 RVA: 0x00164628 File Offset: 0x00162828
	private void ere(GameObject a, string b, string c, float d)
	{
		Transform transform = a.transform.Find(a.vmb());
		if (transform != null)
		{
			TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				component.text = b;
			}
		}
		Transform transform2 = a.transform.Find(a.vmc());
		if (transform2 != null)
		{
			Image component2 = transform2.GetComponent<Image>();
			if (component2 != null)
			{
				component2.sprite = this.erg(c);
				component2.SetNativeSize();
			}
		}
		Transform transform3 = a.transform.Find(a.vmd());
		if (transform3 != null)
		{
			TextMeshProUGUI component3 = transform3.GetComponent<TextMeshProUGUI>();
			if (component3 != null)
			{
				component3.text = d.ToString(a.vme()) + a.vk();
			}
		}
	}

	// Token: 0x06002D42 RID: 11586 RVA: 0x0016425F File Offset: 0x0016245F
	public void nli()
	{
		this.lfq = true;
	}

	// Token: 0x06002D43 RID: 11587 RVA: 0x001646F0 File Offset: 0x001628F0
	private Sprite erg(string a)
	{
		if (PnDropInfo.lft.ContainsKey(a))
		{
			return PnDropInfo.lft[a];
		}
		Sprite sprite = Resources.Load<Sprite>(a);
		if (sprite != null)
		{
			PnDropInfo.lft[a] = sprite;
		}
		return sprite;
	}

	// Token: 0x06002D44 RID: 11588 RVA: 0x00164734 File Offset: 0x00162934
	private void fck(PnDropInfo.MonsterDropData a)
	{
		foreach (GameObject gameObject in this.lfv)
		{
			gameObject.SetActive(false);
			this.lfu.Add(gameObject);
		}
		this.lfv.Clear();
		List<ValueTuple<GameObject, string>> list = new List<ValueTuple<GameObject, string>>();
		foreach (PnDropInfo.DropItemInfo dropItemInfo in a.dropItems)
		{
			GameObject gameObject2 = this.erd();
			this.ere(gameObject2, dropItemInfo.itemName, dropItemInfo.iconPath, dropItemInfo.dropRate);
			string text = this.erc(dropItemInfo.itemId);
			list.Add(new ValueTuple<GameObject, string>(gameObject2, text));
		}
		foreach (PnDropInfo.DropDecorateInfo dropDecorateInfo in a.dropDecorates)
		{
			GameObject gameObject3 = this.erd();
			this.erf(gameObject3, dropDecorateInfo.decorateName, dropDecorateInfo.iconPath, dropDecorateInfo.dropRate / -375f / (7052f + (float)dropDecorateInfo.killCount * dropDecorateInfo.dropRate / 6498f), dropDecorateInfo.decorateId);
			string text2 = this.erc(dropDecorateInfo.decorateId);
			list.Add(new ValueTuple<GameObject, string>(gameObject3, text2));
		}
		list = list.OrderBy(new Func<ValueTuple<GameObject, string>, string>(PnDropInfo.<>c.<>9.equ)).ToList<ValueTuple<GameObject, string>>();
		for (int i = 0; i < list.Count; i++)
		{
			GameObject item = list[i].Item1;
			item.transform.SetSiblingIndex(i);
			this.lfv.Add(item);
		}
	}

	// Token: 0x06002D45 RID: 11589 RVA: 0x0016425F File Offset: 0x0016245F
	public void erl()
	{
		this.lfq = true;
	}

	// Token: 0x06002D46 RID: 11590 RVA: 0x0016493C File Offset: 0x00162B3C
	private string cvl(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.vmf();
		}
		if (a.Length >= 4)
		{
			return a.Substring(a.Length - 4);
		}
		return a;
	}

	// Token: 0x06002D47 RID: 11591 RVA: 0x00164965 File Offset: 0x00162B65
	public void gb()
	{
		base.gameObject.SetActive(true);
		this.lfr = true;
		this.lfq = true;
		this.eqz(this.monster_id);
	}

	// Token: 0x06002D48 RID: 11592 RVA: 0x00164990 File Offset: 0x00162B90
	private void erf(GameObject a, string b, string c, float d, string e)
	{
		PnDropInfo.ht ht = new PnDropInfo.ht();
		ht.lfl = e;
		Transform transform = a.transform.Find(a.vmb());
		if (transform != null)
		{
			TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				component.text = b;
			}
		}
		Transform transform2 = a.transform.Find(a.vmc());
		if (transform2 != null)
		{
			Image component2 = transform2.GetComponent<Image>();
			if (component2 != null)
			{
				DecorateData decorateData = MainController.kfg.menuDataManager.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(ht.eqv));
				bool flag = decorateData != null && decorateData.is_unlock;
				component2.sprite = (flag ? this.img_open_treasure : this.img_treasure);
				component2.SetNativeSize();
			}
		}
		Transform transform3 = a.transform.Find(a.vmd());
		if (transform3 != null)
		{
			TextMeshProUGUI component3 = transform3.GetComponent<TextMeshProUGUI>();
			if (component3 != null)
			{
				component3.text = (d * 100f).ToString(a.vme()) + a.vk();
			}
		}
	}

	// Token: 0x06002D49 RID: 11593 RVA: 0x00164AB0 File Offset: 0x00162CB0
	public void wf()
	{
		this.lfs.Clear();
		PnDropInfo.lft.Clear();
		foreach (GameObject gameObject in this.lfu)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lfu.Clear();
		foreach (GameObject gameObject2 in this.lfv)
		{
			if (gameObject2 != null)
			{
				global::UnityEngine.Object.Destroy(gameObject2);
			}
		}
		this.lfv.Clear();
		this.lfq = true;
		this.lfp = a.vmg();
		Debug.Log(a.vmh());
	}

	// Token: 0x06002D4A RID: 11594 RVA: 0x00164B9C File Offset: 0x00162D9C
	public void dbo()
	{
		if (!string.IsNullOrEmpty(this.monster_id) && this.lfq)
		{
			this.eqz(this.monster_id);
		}
	}

	// Token: 0x06002D4B RID: 11595 RVA: 0x00164BC0 File Offset: 0x00162DC0
	public void ern()
	{
		this.lfs.Clear();
		PnDropInfo.lft.Clear();
		foreach (GameObject gameObject in this.lfu)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lfu.Clear();
		foreach (GameObject gameObject2 in this.lfv)
		{
			if (gameObject2 != null)
			{
				global::UnityEngine.Object.Destroy(gameObject2);
			}
		}
		this.lfv.Clear();
		this.lfq = true;
		this.lfp = a.s();
		Debug.Log(a.vmi());
	}

	// Token: 0x06002D4C RID: 11596 RVA: 0x00164CAC File Offset: 0x00162EAC
	private GameObject kpt()
	{
		if (this.lfu.Count > 0)
		{
			GameObject gameObject = this.lfu[this.lfu.Count - 1];
			this.lfu.RemoveAt(this.lfu.Count - 1);
			gameObject.SetActive(true);
			return gameObject;
		}
		return global::UnityEngine.Object.Instantiate<GameObject>(this.iteminfo_prefab, this.content);
	}

	// Token: 0x06002D4D RID: 11597 RVA: 0x00164D10 File Offset: 0x00162F10
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		if (this.lfo)
		{
			this.lfo = false;
			Canvas.ForceUpdateCanvases();
			if (this.content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.content.GetComponent<RectTransform>());
			}
			if (this.maincontent.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.maincontent.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002D4E RID: 11598 RVA: 0x00164D78 File Offset: 0x00162F78
	public string rf(string a)
	{
		PnDropInfo.hv hv = new PnDropInfo.hv();
		hv.lfn = a;
		if (this.lfs.ContainsKey(this.lfp))
		{
			PnDropInfo.DropDecorateInfo dropDecorateInfo = this.lfs[this.lfp].dropDecorates.FirstOrDefault(new Func<PnDropInfo.DropDecorateInfo, bool>(hv.eqx));
			if (dropDecorateInfo != null)
			{
				return (dropDecorateInfo.dropRate * -6047f).ToString();
			}
		}
		foreach (lc lc in ld.gpy())
		{
			if (lc.mbk == this.lfp)
			{
				string[] array = lc.mcf.Split('&', StringSplitOptions.None);
				string[] array2 = lc.mcg.Split('\u001d', StringSplitOptions.None);
				int num = 0;
				while (num < array.Length && num < array2.Length)
				{
					if (array[num].Trim() == hv.lfn)
					{
						return array2[num];
					}
					num++;
				}
			}
		}
		return a.vmj();
	}

	// Token: 0x06002D4F RID: 11599 RVA: 0x00164EA4 File Offset: 0x001630A4
	private Sprite beg(string a)
	{
		if (PnDropInfo.lft.ContainsKey(a))
		{
			return PnDropInfo.lft[a];
		}
		Sprite sprite = Resources.Load<Sprite>(a);
		if (sprite != null)
		{
			PnDropInfo.lft[a] = sprite;
		}
		return sprite;
	}

	// Token: 0x06002D50 RID: 11600 RVA: 0x00164EE8 File Offset: 0x001630E8
	private string glk(string a)
	{
		foreach (lc lc in ld.gpy())
		{
			if (lc.mci == a)
			{
				return lc.mbk;
			}
		}
		return string.Empty;
	}

	// Token: 0x06002D51 RID: 11601 RVA: 0x00164965 File Offset: 0x00162B65
	public void erk()
	{
		base.gameObject.SetActive(true);
		this.lfr = true;
		this.lfq = true;
		this.eqz(this.monster_id);
	}

	// Token: 0x06002D52 RID: 11602 RVA: 0x00164F54 File Offset: 0x00163154
	private PnDropInfo.MonsterDropData gnk(string a)
	{
		if (this.lfs.ContainsKey(a))
		{
			return this.lfs[a];
		}
		lc lc = ld.gpw(a);
		PnDropInfo.MonsterDropData monsterDropData = new PnDropInfo.MonsterDropData
		{
			monsterId = a,
			monsterName = MainController.kfg.i18N_Controller.dhe(lc.mbl, null),
			coinDrop = int.Parse(lc.mcd) + int.Parse(lc.mbv)
		};
		if (!string.IsNullOrEmpty(lc.mci))
		{
			string[] array = lc.mci.Split('7', StringSplitOptions.None);
			string[] array2 = lc.mcj.Split('/', StringSplitOptions.None);
			int num = 0;
			while (num < array.Length && num < array2.Length)
			{
				if (!string.IsNullOrEmpty(array[num].Trim()))
				{
					ks ks = kt.gju(array[num].Trim());
					monsterDropData.dropItems.Add(new PnDropInfo.DropItemInfo
					{
						itemId = array[num].Trim(),
						itemName = MainController.kfg.i18N_Controller.dhe(ks.lzi, null),
						iconPath = ks.lzj,
						dropRate = float.Parse(array2[num]) / 3740f
					});
				}
				num++;
			}
		}
		if (!string.IsNullOrEmpty(lc.mcf) && lc.mcg != a.vmk())
		{
			string[] array3 = lc.mcf.Split('T', StringSplitOptions.None);
			string[] array4 = lc.mcg.Split('_', StringSplitOptions.None);
			string[] array5 = lc.mch.Split('\a', StringSplitOptions.None);
			int num2 = 0;
			while (num2 < array3.Length && num2 < array4.Length)
			{
				if (!string.IsNullOrEmpty(array3[num2].Trim()))
				{
					jk jk = jl.ftf(array3[num2].Trim());
					monsterDropData.dropDecorates.Add(new PnDropInfo.DropDecorateInfo
					{
						decorateId = array3[num2].Trim(),
						decorateName = MainController.kfg.i18N_Controller.dhe(jk.lrm, null),
						iconPath = jk.lro,
						dropRate = float.Parse(array4[num2]) / 1544f,
						killCount = int.Parse(array5[num2])
					});
				}
				num2++;
			}
		}
		this.lfs[a] = monsterDropData;
		return monsterDropData;
	}

	// Token: 0x06002D53 RID: 11603 RVA: 0x001651AC File Offset: 0x001633AC
	private string sa(string a)
	{
		foreach (lc lc in ld.gpy())
		{
			if (lc.mci == a)
			{
				return lc.mbk;
			}
		}
		return string.Empty;
	}

	// Token: 0x06002D54 RID: 11604 RVA: 0x00165218 File Offset: 0x00163418
	private string erc(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.s();
		}
		if (a.Length >= 4)
		{
			return a.Substring(a.Length - 4);
		}
		return a;
	}

	// Token: 0x06002D55 RID: 11605 RVA: 0x00165244 File Offset: 0x00163444
	private void hln(PnDropInfo.MonsterDropData a)
	{
		foreach (GameObject gameObject in this.lfv)
		{
			gameObject.SetActive(false);
			this.lfu.Add(gameObject);
		}
		this.lfv.Clear();
		List<ValueTuple<GameObject, string>> list = new List<ValueTuple<GameObject, string>>();
		foreach (PnDropInfo.DropItemInfo dropItemInfo in a.dropItems)
		{
			GameObject gameObject2 = this.erd();
			this.ere(gameObject2, dropItemInfo.itemName, dropItemInfo.iconPath, dropItemInfo.dropRate);
			string text = this.erc(dropItemInfo.itemId);
			list.Add(new ValueTuple<GameObject, string>(gameObject2, text));
		}
		foreach (PnDropInfo.DropDecorateInfo dropDecorateInfo in a.dropDecorates)
		{
			GameObject gameObject3 = this.erd();
			this.erf(gameObject3, dropDecorateInfo.decorateName, dropDecorateInfo.iconPath, dropDecorateInfo.dropRate / 8203f / (-6296f + (float)dropDecorateInfo.killCount * dropDecorateInfo.dropRate / -6797f), dropDecorateInfo.decorateId);
			string text2 = this.erc(dropDecorateInfo.decorateId);
			list.Add(new ValueTuple<GameObject, string>(gameObject3, text2));
		}
		list = list.OrderBy(new Func<ValueTuple<GameObject, string>, string>(PnDropInfo.<>c.<>9.equ)).ToList<ValueTuple<GameObject, string>>();
		for (int i = 0; i < list.Count; i++)
		{
			GameObject item = list[i].Item1;
			item.transform.SetSiblingIndex(i);
			this.lfv.Add(item);
		}
	}

	// Token: 0x06002D56 RID: 11606 RVA: 0x0016544C File Offset: 0x0016364C
	public string erh(string a)
	{
		PnDropInfo.hu hu = new PnDropInfo.hu();
		hu.lfm = a;
		if (this.lfs.ContainsKey(this.lfp))
		{
			PnDropInfo.DropItemInfo dropItemInfo = this.lfs[this.lfp].dropItems.FirstOrDefault(new Func<PnDropInfo.DropItemInfo, bool>(hu.eqw));
			if (dropItemInfo != null)
			{
				return (dropItemInfo.dropRate * 10f).ToString();
			}
		}
		foreach (lc lc in ld.gpy())
		{
			if (lc.mbk == this.lfp)
			{
				string[] array = lc.mci.Split('|', StringSplitOptions.None);
				string[] array2 = lc.mcj.Split('|', StringSplitOptions.None);
				int num = 0;
				while (num < array.Length && num < array2.Length)
				{
					if (array[num].Trim() == hu.lfm)
					{
						return array2[num];
					}
					num++;
				}
			}
		}
		return a.bbz();
	}

	// Token: 0x06002D57 RID: 11607 RVA: 0x00165578 File Offset: 0x00163778
	private void ew()
	{
		if (this.lfo)
		{
			this.lfo = false;
			Canvas.ForceUpdateCanvases();
			if (this.content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.content.GetComponent<RectTransform>());
			}
			if (this.maincontent.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.maincontent.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002D58 RID: 11608 RVA: 0x001655E0 File Offset: 0x001637E0
	public string bpz(string a)
	{
		PnDropInfo.hu hu = new PnDropInfo.hu();
		hu.lfm = a;
		if (this.lfs.ContainsKey(this.lfp))
		{
			PnDropInfo.DropItemInfo dropItemInfo = this.lfs[this.lfp].dropItems.FirstOrDefault(new Func<PnDropInfo.DropItemInfo, bool>(hu.eqw));
			if (dropItemInfo != null)
			{
				return (dropItemInfo.dropRate * 9697f).ToString();
			}
		}
		foreach (lc lc in ld.gpy())
		{
			if (lc.mbk == this.lfp)
			{
				string[] array = lc.mci.Split('.', StringSplitOptions.None);
				string[] array2 = lc.mcj.Split('H', StringSplitOptions.None);
				int num = 0;
				while (num < array.Length && num < array2.Length)
				{
					if (array[num].Trim() == hu.lfm)
					{
						return array2[num];
					}
					num++;
				}
			}
		}
		return a.vml();
	}

	// Token: 0x06002D59 RID: 11609 RVA: 0x0016570C File Offset: 0x0016390C
	private Sprite jca(string a)
	{
		if (PnDropInfo.lft.ContainsKey(a))
		{
			return PnDropInfo.lft[a];
		}
		Sprite sprite = Resources.Load<Sprite>(a);
		if (sprite != null)
		{
			PnDropInfo.lft[a] = sprite;
		}
		return sprite;
	}

	// Token: 0x06002D5A RID: 11610 RVA: 0x00165750 File Offset: 0x00163950
	public void eqz(string a)
	{
		if (a == this.lfp && !this.lfq && !this.lfr)
		{
			return;
		}
		this.lfp = a;
		this.lfq = false;
		this.lfr = false;
		PnDropInfo.MonsterDropData monsterDropData = this.era(a);
		if (this.t_drop_coin != null)
		{
			MainController.kfg.i18N_Controller.dhb(this.t_drop_coin);
			this.t_drop_coin.GetComponent<TextMeshProUGUI>().text = monsterDropData.coinDrop.ToString();
		}
		if (this.t_monster_name != null)
		{
			this.t_monster_name.GetComponent<TextMeshProUGUI>().text = monsterDropData.monsterName;
		}
		this.erb(monsterDropData);
		this.lfo = true;
	}

	// Token: 0x06002D5B RID: 11611 RVA: 0x00165809 File Offset: 0x00163A09
	public static void lxb()
	{
		PnDropInfo.lft.Clear();
	}

	// Token: 0x06002D5C RID: 11612 RVA: 0x00165815 File Offset: 0x00163A15
	private string jdz(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.vmm();
		}
		if (a.Length >= 4)
		{
			return a.Substring(a.Length - 4);
		}
		return a;
	}

	// Token: 0x06002D5D RID: 11613 RVA: 0x0016425F File Offset: 0x0016245F
	public void hde()
	{
		this.lfq = true;
	}

	// Token: 0x06002D5F RID: 11615 RVA: 0x00164965 File Offset: 0x00162B65
	public void mrc()
	{
		base.gameObject.SetActive(true);
		this.lfr = true;
		this.lfq = true;
		this.eqz(this.monster_id);
	}

	// Token: 0x06002D60 RID: 11616 RVA: 0x0016587C File Offset: 0x00163A7C
	public string ocq(string a)
	{
		PnDropInfo.hv hv = new PnDropInfo.hv();
		hv.lfn = a;
		if (this.lfs.ContainsKey(this.lfp))
		{
			PnDropInfo.DropDecorateInfo dropDecorateInfo = this.lfs[this.lfp].dropDecorates.FirstOrDefault(new Func<PnDropInfo.DropDecorateInfo, bool>(hv.eqx));
			if (dropDecorateInfo != null)
			{
				return (dropDecorateInfo.dropRate * -8116f).ToString();
			}
		}
		foreach (lc lc in ld.gpy())
		{
			if (lc.mbk == this.lfp)
			{
				string[] array = lc.mcf.Split((char)(-37), StringSplitOptions.None);
				string[] array2 = lc.mcg.Split((char)(-46), StringSplitOptions.None);
				int num = 0;
				while (num < array.Length && num < array2.Length)
				{
					if (array[num].Trim() == hv.lfn)
					{
						return array2[num];
					}
					num++;
				}
			}
		}
		return a.vmn();
	}

	// Token: 0x06002D61 RID: 11617 RVA: 0x001659A8 File Offset: 0x00163BA8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		this.lfr = false;
		foreach (GameObject gameObject in this.lfv)
		{
			gameObject.SetActive(false);
			this.lfu.Add(gameObject);
		}
		this.lfv.Clear();
		this.monster_id = a.s();
		this.lfp = a.s();
	}

	// Token: 0x06002D62 RID: 11618 RVA: 0x00165A3C File Offset: 0x00163C3C
	private GameObject kpf()
	{
		if (this.lfu.Count > 0)
		{
			GameObject gameObject = this.lfu[this.lfu.Count - 1];
			this.lfu.RemoveAt(this.lfu.Count - 1);
			gameObject.SetActive(true);
			return gameObject;
		}
		return global::UnityEngine.Object.Instantiate<GameObject>(this.iteminfo_prefab, this.content);
	}

	// Token: 0x06002D63 RID: 11619 RVA: 0x00165AA0 File Offset: 0x00163CA0
	public string mbh(string a)
	{
		PnDropInfo.hu hu = new PnDropInfo.hu();
		hu.lfm = a;
		if (this.lfs.ContainsKey(this.lfp))
		{
			PnDropInfo.DropItemInfo dropItemInfo = this.lfs[this.lfp].dropItems.FirstOrDefault(new Func<PnDropInfo.DropItemInfo, bool>(hu.eqw));
			if (dropItemInfo != null)
			{
				return (dropItemInfo.dropRate * 7134f).ToString();
			}
		}
		foreach (lc lc in ld.gpy())
		{
			if (lc.mbk == this.lfp)
			{
				string[] array = lc.mci.Split((char)(-47), StringSplitOptions.None);
				string[] array2 = lc.mcj.Split((char)(-17), StringSplitOptions.None);
				int num = 0;
				while (num < array.Length && num < array2.Length)
				{
					if (array[num].Trim() == hu.lfm)
					{
						return array2[num];
					}
					num++;
				}
			}
		}
		return a.vmo();
	}

	// Token: 0x06002D64 RID: 11620 RVA: 0x00165BCC File Offset: 0x00163DCC
	private string dnu(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.vmp();
		}
		if (a.Length >= 4)
		{
			return a.Substring(a.Length - 4);
		}
		return a;
	}

	// Token: 0x06002D65 RID: 11621 RVA: 0x00165BF8 File Offset: 0x00163DF8
	private string erj(string a)
	{
		foreach (lc lc in ld.gpy())
		{
			if (lc.mci == a)
			{
				return lc.mbk;
			}
		}
		return string.Empty;
	}

	// Token: 0x06002D66 RID: 11622 RVA: 0x00165C64 File Offset: 0x00163E64
	private void i(PnDropInfo.MonsterDropData a)
	{
		foreach (GameObject gameObject in this.lfv)
		{
			gameObject.SetActive(false);
			this.lfu.Add(gameObject);
		}
		this.lfv.Clear();
		List<ValueTuple<GameObject, string>> list = new List<ValueTuple<GameObject, string>>();
		foreach (PnDropInfo.DropItemInfo dropItemInfo in a.dropItems)
		{
			GameObject gameObject2 = this.erd();
			this.ere(gameObject2, dropItemInfo.itemName, dropItemInfo.iconPath, dropItemInfo.dropRate);
			string text = this.erc(dropItemInfo.itemId);
			list.Add(new ValueTuple<GameObject, string>(gameObject2, text));
		}
		foreach (PnDropInfo.DropDecorateInfo dropDecorateInfo in a.dropDecorates)
		{
			GameObject gameObject3 = this.erd();
			this.erf(gameObject3, dropDecorateInfo.decorateName, dropDecorateInfo.iconPath, dropDecorateInfo.dropRate / 4182f / (-1990f + (float)dropDecorateInfo.killCount * dropDecorateInfo.dropRate / 5449f), dropDecorateInfo.decorateId);
			string text2 = this.erc(dropDecorateInfo.decorateId);
			list.Add(new ValueTuple<GameObject, string>(gameObject3, text2));
		}
		list = list.OrderBy(new Func<ValueTuple<GameObject, string>, string>(PnDropInfo.<>c.<>9.equ)).ToList<ValueTuple<GameObject, string>>();
		for (int i = 0; i < list.Count; i++)
		{
			GameObject item = list[i].Item1;
			item.transform.SetSiblingIndex(i);
			this.lfv.Add(item);
		}
	}

	// Token: 0x06002D67 RID: 11623 RVA: 0x00165E6C File Offset: 0x0016406C
	private string xv(string a)
	{
		foreach (lc lc in ld.gpy())
		{
			if (lc.mci == a)
			{
				return lc.mbk;
			}
		}
		return string.Empty;
	}

	// Token: 0x06002D68 RID: 11624 RVA: 0x00165ED8 File Offset: 0x001640D8
	private GameObject mot()
	{
		if (this.lfu.Count > 0)
		{
			GameObject gameObject = this.lfu[this.lfu.Count - 1];
			this.lfu.RemoveAt(this.lfu.Count - 1);
			gameObject.SetActive(true);
			return gameObject;
		}
		return global::UnityEngine.Object.Instantiate<GameObject>(this.iteminfo_prefab, this.content);
	}

	// Token: 0x06002D69 RID: 11625 RVA: 0x00165F3C File Offset: 0x0016413C
	public void ofi()
	{
		this.lfs.Clear();
		PnDropInfo.lft.Clear();
		foreach (GameObject gameObject in this.lfu)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lfu.Clear();
		foreach (GameObject gameObject2 in this.lfv)
		{
			if (gameObject2 != null)
			{
				global::UnityEngine.Object.Destroy(gameObject2);
			}
		}
		this.lfv.Clear();
		this.lfq = true;
		this.lfp = a.vmq();
		Debug.Log(a.vmr());
	}

	// Token: 0x06002D6A RID: 11626 RVA: 0x00166028 File Offset: 0x00164228
	private PnDropInfo.MonsterDropData dhe(string a)
	{
		if (this.lfs.ContainsKey(a))
		{
			return this.lfs[a];
		}
		lc lc = ld.gpw(a);
		PnDropInfo.MonsterDropData monsterDropData = new PnDropInfo.MonsterDropData
		{
			monsterId = a,
			monsterName = MainController.kfg.i18N_Controller.dhe(lc.mbl, null),
			coinDrop = int.Parse(lc.mcd) + int.Parse(lc.mbv)
		};
		if (!string.IsNullOrEmpty(lc.mci))
		{
			string[] array = lc.mci.Split('\r', StringSplitOptions.None);
			string[] array2 = lc.mcj.Split((char)(-1), StringSplitOptions.None);
			int num = 0;
			while (num < array.Length && num < array2.Length)
			{
				if (!string.IsNullOrEmpty(array[num].Trim()))
				{
					ks ks = kt.gju(array[num].Trim());
					monsterDropData.dropItems.Add(new PnDropInfo.DropItemInfo
					{
						itemId = array[num].Trim(),
						itemName = MainController.kfg.i18N_Controller.dhe(ks.lzi, null),
						iconPath = ks.lzj,
						dropRate = float.Parse(array2[num]) / -1227f
					});
				}
				num++;
			}
		}
		if (!string.IsNullOrEmpty(lc.mcf) && lc.mcg != a.vms())
		{
			string[] array3 = lc.mcf.Split((char)(-75), StringSplitOptions.None);
			string[] array4 = lc.mcg.Split('\u0001', StringSplitOptions.None);
			string[] array5 = lc.mch.Split('\u0001', StringSplitOptions.None);
			int num2 = 0;
			while (num2 < array3.Length && num2 < array4.Length)
			{
				if (!string.IsNullOrEmpty(array3[num2].Trim()))
				{
					jk jk = jl.ftf(array3[num2].Trim());
					monsterDropData.dropDecorates.Add(new PnDropInfo.DropDecorateInfo
					{
						decorateId = array3[num2].Trim(),
						decorateName = MainController.kfg.i18N_Controller.dhe(jk.lrm, null),
						iconPath = jk.lro,
						dropRate = float.Parse(array4[num2]) / -4993f,
						killCount = int.Parse(array5[num2])
					});
				}
				num2++;
			}
		}
		this.lfs[a] = monsterDropData;
		return monsterDropData;
	}

	// Token: 0x06002D6B RID: 11627 RVA: 0x0016627E File Offset: 0x0016447E
	public void chh(string a)
	{
		this.monster_id = a;
		this.lfq = true;
		this.eqz(a);
	}

	// Token: 0x06002D6C RID: 11628 RVA: 0x00166298 File Offset: 0x00164498
	private PnDropInfo.MonsterDropData era(string a)
	{
		if (this.lfs.ContainsKey(a))
		{
			return this.lfs[a];
		}
		lc lc = ld.gpw(a);
		PnDropInfo.MonsterDropData monsterDropData = new PnDropInfo.MonsterDropData
		{
			monsterId = a,
			monsterName = MainController.kfg.i18N_Controller.dhe(lc.mbl, null),
			coinDrop = int.Parse(lc.mcd) + int.Parse(lc.mbv)
		};
		if (!string.IsNullOrEmpty(lc.mci))
		{
			string[] array = lc.mci.Split('|', StringSplitOptions.None);
			string[] array2 = lc.mcj.Split('|', StringSplitOptions.None);
			int num = 0;
			while (num < array.Length && num < array2.Length)
			{
				if (!string.IsNullOrEmpty(array[num].Trim()))
				{
					ks ks = kt.gju(array[num].Trim());
					monsterDropData.dropItems.Add(new PnDropInfo.DropItemInfo
					{
						itemId = array[num].Trim(),
						itemName = MainController.kfg.i18N_Controller.dhe(ks.lzi, null),
						iconPath = ks.lzj,
						dropRate = float.Parse(array2[num]) / 10f
					});
				}
				num++;
			}
		}
		if (!string.IsNullOrEmpty(lc.mcf) && lc.mcg != a.hlb())
		{
			string[] array3 = lc.mcf.Split('|', StringSplitOptions.None);
			string[] array4 = lc.mcg.Split('|', StringSplitOptions.None);
			string[] array5 = lc.mch.Split('|', StringSplitOptions.None);
			int num2 = 0;
			while (num2 < array3.Length && num2 < array4.Length)
			{
				if (!string.IsNullOrEmpty(array3[num2].Trim()))
				{
					jk jk = jl.ftf(array3[num2].Trim());
					monsterDropData.dropDecorates.Add(new PnDropInfo.DropDecorateInfo
					{
						decorateId = array3[num2].Trim(),
						decorateName = MainController.kfg.i18N_Controller.dhe(jk.lrm, null),
						iconPath = jk.lro,
						dropRate = float.Parse(array4[num2]) / 10f,
						killCount = int.Parse(array5[num2])
					});
				}
				num2++;
			}
		}
		this.lfs[a] = monsterDropData;
		return monsterDropData;
	}

	// Token: 0x06002D6D RID: 11629 RVA: 0x001664F4 File Offset: 0x001646F4
	private void ex(GameObject a, string b, string c, float d, string e)
	{
		PnDropInfo.ht ht = new PnDropInfo.ht();
		ht.lfl = e;
		Transform transform = a.transform.Find(a.vmt());
		if (transform != null)
		{
			TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				component.text = b;
			}
		}
		Transform transform2 = a.transform.Find(a.vmu());
		if (transform2 != null)
		{
			Image component2 = transform2.GetComponent<Image>();
			if (component2 != null)
			{
				DecorateData decorateData = MainController.kfg.menuDataManager.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(ht.eqv));
				bool flag = decorateData != null && decorateData.is_unlock;
				component2.sprite = (flag ? this.img_open_treasure : this.img_treasure);
				component2.SetNativeSize();
			}
		}
		Transform transform3 = a.transform.Find(a.vmv());
		if (transform3 != null)
		{
			TextMeshProUGUI component3 = transform3.GetComponent<TextMeshProUGUI>();
			if (component3 != null)
			{
				component3.text = (d * -5965f).ToString(a.vmw()) + a.vmx();
			}
		}
	}

	// Token: 0x06002D6E RID: 11630 RVA: 0x00166614 File Offset: 0x00164814
	// Note: this type is marked as 'beforefieldinit'.
	static PnDropInfo()
	{
		b.b();
		PnDropInfo.lft = new Dictionary<string, Sprite>();
	}

	// Token: 0x06002D6F RID: 11631 RVA: 0x00166628 File Offset: 0x00164828
	private void ery()
	{
		if (this.lfo)
		{
			this.lfo = false;
			Canvas.ForceUpdateCanvases();
			if (this.content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.content.GetComponent<RectTransform>());
			}
			if (this.maincontent.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.maincontent.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002D70 RID: 11632 RVA: 0x00166690 File Offset: 0x00164890
	public void ffv()
	{
		base.gameObject.SetActive(false);
		this.lfr = false;
		foreach (GameObject gameObject in this.lfv)
		{
			gameObject.SetActive(false);
			this.lfu.Add(gameObject);
		}
		this.lfv.Clear();
		this.monster_id = a.vmy();
		this.lfp = a.vmz();
	}

	// Token: 0x06002D71 RID: 11633 RVA: 0x00165809 File Offset: 0x00163A09
	public static void erm()
	{
		PnDropInfo.lft.Clear();
	}

	// Token: 0x06002D72 RID: 11634 RVA: 0x0016627E File Offset: 0x0016447E
	public void eqy(string a)
	{
		this.monster_id = a;
		this.lfq = true;
		this.eqz(a);
	}

	// Token: 0x06002D73 RID: 11635 RVA: 0x00165809 File Offset: 0x00163A09
	public static void ejr()
	{
		PnDropInfo.lft.Clear();
	}

	// Token: 0x06002D74 RID: 11636 RVA: 0x00166724 File Offset: 0x00164924
	private Sprite ez(string a)
	{
		if (PnDropInfo.lft.ContainsKey(a))
		{
			return PnDropInfo.lft[a];
		}
		Sprite sprite = Resources.Load<Sprite>(a);
		if (sprite != null)
		{
			PnDropInfo.lft[a] = sprite;
		}
		return sprite;
	}

	// Token: 0x06002D75 RID: 11637 RVA: 0x00164965 File Offset: 0x00162B65
	public void jum()
	{
		base.gameObject.SetActive(true);
		this.lfr = true;
		this.lfq = true;
		this.eqz(this.monster_id);
	}

	// Token: 0x06002D76 RID: 11638 RVA: 0x00164B9C File Offset: 0x00162D9C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (!string.IsNullOrEmpty(this.monster_id) && this.lfq)
		{
			this.eqz(this.monster_id);
		}
	}

	// Token: 0x06002D77 RID: 11639 RVA: 0x00166768 File Offset: 0x00164968
	public string eri(string a)
	{
		PnDropInfo.hv hv = new PnDropInfo.hv();
		hv.lfn = a;
		if (this.lfs.ContainsKey(this.lfp))
		{
			PnDropInfo.DropDecorateInfo dropDecorateInfo = this.lfs[this.lfp].dropDecorates.FirstOrDefault(new Func<PnDropInfo.DropDecorateInfo, bool>(hv.eqx));
			if (dropDecorateInfo != null)
			{
				return (dropDecorateInfo.dropRate * 10f).ToString();
			}
		}
		foreach (lc lc in ld.gpy())
		{
			if (lc.mbk == this.lfp)
			{
				string[] array = lc.mcf.Split('|', StringSplitOptions.None);
				string[] array2 = lc.mcg.Split('|', StringSplitOptions.None);
				int num = 0;
				while (num < array.Length && num < array2.Length)
				{
					if (array[num].Trim() == hv.lfn)
					{
						return array2[num];
					}
					num++;
				}
			}
		}
		return a.bbz();
	}

	// Token: 0x06002D78 RID: 11640 RVA: 0x00164B9C File Offset: 0x00162D9C
	public void ice()
	{
		if (!string.IsNullOrEmpty(this.monster_id) && this.lfq)
		{
			this.eqz(this.monster_id);
		}
	}

	// Token: 0x06002D79 RID: 11641 RVA: 0x00166894 File Offset: 0x00164A94
	public string qw(string a)
	{
		PnDropInfo.hv hv = new PnDropInfo.hv();
		hv.lfn = a;
		if (this.lfs.ContainsKey(this.lfp))
		{
			PnDropInfo.DropDecorateInfo dropDecorateInfo = this.lfs[this.lfp].dropDecorates.FirstOrDefault(new Func<PnDropInfo.DropDecorateInfo, bool>(hv.eqx));
			if (dropDecorateInfo != null)
			{
				return (dropDecorateInfo.dropRate * -1352f).ToString();
			}
		}
		foreach (lc lc in ld.gpy())
		{
			if (lc.mbk == this.lfp)
			{
				string[] array = lc.mcf.Split('8', StringSplitOptions.None);
				string[] array2 = lc.mcg.Split((char)(-93), StringSplitOptions.None);
				int num = 0;
				while (num < array.Length && num < array2.Length)
				{
					if (array[num].Trim() == hv.lfn)
					{
						return array2[num];
					}
					num++;
				}
			}
		}
		return a.vna();
	}

	// Token: 0x06002D7A RID: 11642 RVA: 0x001669C0 File Offset: 0x00164BC0
	public void oda()
	{
		this.lfs.Clear();
		PnDropInfo.lft.Clear();
		foreach (GameObject gameObject in this.lfu)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lfu.Clear();
		foreach (GameObject gameObject2 in this.lfv)
		{
			if (gameObject2 != null)
			{
				global::UnityEngine.Object.Destroy(gameObject2);
			}
		}
		this.lfv.Clear();
		this.lfq = true;
		this.lfp = a.vnb();
		Debug.Log(a.vnc());
	}

	// Token: 0x06002D7B RID: 11643 RVA: 0x00166AAC File Offset: 0x00164CAC
	private void keh(PnDropInfo.MonsterDropData a)
	{
		foreach (GameObject gameObject in this.lfv)
		{
			gameObject.SetActive(false);
			this.lfu.Add(gameObject);
		}
		this.lfv.Clear();
		List<ValueTuple<GameObject, string>> list = new List<ValueTuple<GameObject, string>>();
		foreach (PnDropInfo.DropItemInfo dropItemInfo in a.dropItems)
		{
			GameObject gameObject2 = this.erd();
			this.ere(gameObject2, dropItemInfo.itemName, dropItemInfo.iconPath, dropItemInfo.dropRate);
			string text = this.erc(dropItemInfo.itemId);
			list.Add(new ValueTuple<GameObject, string>(gameObject2, text));
		}
		foreach (PnDropInfo.DropDecorateInfo dropDecorateInfo in a.dropDecorates)
		{
			GameObject gameObject3 = this.erd();
			this.erf(gameObject3, dropDecorateInfo.decorateName, dropDecorateInfo.iconPath, dropDecorateInfo.dropRate / -7778f / (-2515f + (float)dropDecorateInfo.killCount * dropDecorateInfo.dropRate / -2866f), dropDecorateInfo.decorateId);
			string text2 = this.erc(dropDecorateInfo.decorateId);
			list.Add(new ValueTuple<GameObject, string>(gameObject3, text2));
		}
		list = list.OrderBy(new Func<ValueTuple<GameObject, string>, string>(PnDropInfo.<>c.<>9.equ)).ToList<ValueTuple<GameObject, string>>();
		for (int i = 0; i < list.Count; i++)
		{
			GameObject item = list[i].Item1;
			item.transform.SetSiblingIndex(i);
			this.lfv.Add(item);
		}
	}

	// Token: 0x04000CC6 RID: 3270
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string monster_id;

	// Token: 0x04000CC7 RID: 3271
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_monster_name;

	// Token: 0x04000CC8 RID: 3272
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_drop_coin;

	// Token: 0x04000CC9 RID: 3273
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject iteminfo_prefab;

	// Token: 0x04000CCA RID: 3274
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform content;

	// Token: 0x04000CCB RID: 3275
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform maincontent;

	// Token: 0x04000CCC RID: 3276
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_treasure;

	// Token: 0x04000CCD RID: 3277
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_open_treasure;

	// Token: 0x04000CCE RID: 3278
	private bool lfo;

	// Token: 0x04000CCF RID: 3279
	private string lfp = a.s();

	// Token: 0x04000CD0 RID: 3280
	private bool lfq = true;

	// Token: 0x04000CD1 RID: 3281
	private bool lfr;

	// Token: 0x04000CD2 RID: 3282
	private Dictionary<string, PnDropInfo.MonsterDropData> lfs = new Dictionary<string, PnDropInfo.MonsterDropData>();

	// Token: 0x04000CD3 RID: 3283
	private static Dictionary<string, Sprite> lft;

	// Token: 0x04000CD4 RID: 3284
	private List<GameObject> lfu = new List<GameObject>();

	// Token: 0x04000CD5 RID: 3285
	private List<GameObject> lfv = new List<GameObject>();

	// Token: 0x02000223 RID: 547
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	private class MonsterDropData
	{
		// Token: 0x04000CD6 RID: 3286
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string monsterId;

		// Token: 0x04000CD7 RID: 3287
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string monsterName;

		// Token: 0x04000CD8 RID: 3288
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int coinDrop;

		// Token: 0x04000CD9 RID: 3289
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public List<PnDropInfo.DropItemInfo> dropItems = new List<PnDropInfo.DropItemInfo>();

		// Token: 0x04000CDA RID: 3290
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public List<PnDropInfo.DropDecorateInfo> dropDecorates = new List<PnDropInfo.DropDecorateInfo>();
	}

	// Token: 0x02000224 RID: 548
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	private class DropItemInfo
	{
		// Token: 0x04000CDB RID: 3291
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string itemId;

		// Token: 0x04000CDC RID: 3292
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string itemName;

		// Token: 0x04000CDD RID: 3293
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string iconPath;

		// Token: 0x04000CDE RID: 3294
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float dropRate;
	}

	// Token: 0x02000225 RID: 549
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	private class DropDecorateInfo
	{
		// Token: 0x04000CDF RID: 3295
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string decorateId;

		// Token: 0x04000CE0 RID: 3296
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string decorateName;

		// Token: 0x04000CE1 RID: 3297
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string iconPath;

		// Token: 0x04000CE2 RID: 3298
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float dropRate;

		// Token: 0x04000CE3 RID: 3299
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int killCount;
	}

	// Token: 0x02000227 RID: 551
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ht
	{
		// Token: 0x06002D87 RID: 11655 RVA: 0x00166CEC File Offset: 0x00164EEC
		internal bool gxw(DecorateData a)
		{
			return a.id.ToString() == this.lfl;
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x00166CEC File Offset: 0x00164EEC
		internal bool eqv(DecorateData a)
		{
			return a.id.ToString() == this.lfl;
		}

		// Token: 0x04000CE6 RID: 3302
		public string lfl;
	}

	// Token: 0x02000228 RID: 552
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class hu
	{
		// Token: 0x06002D89 RID: 11657 RVA: 0x00166D04 File Offset: 0x00164F04
		internal bool jwv(PnDropInfo.DropItemInfo a)
		{
			return a.itemId == this.lfm;
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x00166D04 File Offset: 0x00164F04
		internal bool jxo(PnDropInfo.DropItemInfo a)
		{
			return a.itemId == this.lfm;
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x00166D04 File Offset: 0x00164F04
		internal bool eqw(PnDropInfo.DropItemInfo a)
		{
			return a.itemId == this.lfm;
		}

		// Token: 0x04000CE7 RID: 3303
		public string lfm;
	}

	// Token: 0x02000229 RID: 553
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class hv
	{
		// Token: 0x06002D8E RID: 11662 RVA: 0x00166D17 File Offset: 0x00164F17
		internal bool lth(PnDropInfo.DropDecorateInfo a)
		{
			return a.decorateId == this.lfn;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x00166D17 File Offset: 0x00164F17
		internal bool eqx(PnDropInfo.DropDecorateInfo a)
		{
			return a.decorateId == this.lfn;
		}

		// Token: 0x04000CE8 RID: 3304
		public string lfn;
	}
}
