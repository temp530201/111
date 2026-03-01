using System;
using System.Collections;
using System.Linq;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200021D RID: 541
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnDecorateLvupInfo : MonoBehaviour
{
	// Token: 0x06002CE8 RID: 11496 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
	}

	// Token: 0x06002CE9 RID: 11497 RVA: 0x00162E8D File Offset: 0x0016108D
	private IEnumerator eqr()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		if (this.require_item_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
		}
		if (this.main_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.transform.GetComponent<RectTransform>());
		}
		yield break;
	}

	// Token: 0x06002CEB RID: 11499 RVA: 0x00162EB0 File Offset: 0x001610B0
	private void oli(DecorateData a)
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		DecorateData decorateData = MenuDataManager.kfu.ckg(a.id);
		if (decorateData.cls(a.id, a.lv).Count > 0)
		{
			string[] array = decorateData.cls(a.id, a.lv).Keys.ToArray<string>();
			string[] array2 = decorateData.cls(a.id, a.lv).Values.Select(new Func<int, string>(PnDecorateLvupInfo.<>c.<>9.eqb)).ToArray<string>();
			int num = Mathf.Min(array.Length, array2.Length);
			for (int i = 0; i < num; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					BarDecorateRequireItem component = global::UnityEngine.Object.Instantiate<GameObject>(this.require_item_prefab, this.require_item_content).GetComponent<BarDecorateRequireItem>();
					if (component != null)
					{
						component.eej(array[i], array2[i], a.id.ToString());
					}
				}
			}
		}
		this.lfi = true;
	}

	// Token: 0x06002CEC RID: 11500 RVA: 0x00163008 File Offset: 0x00161208
	public void mhq()
	{
		this.lfk = null;
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002CED RID: 11501 RVA: 0x00163080 File Offset: 0x00161280
	private IEnumerator eqs()
	{
		yield return null;
		yield return null;
		Canvas.ForceUpdateCanvases();
		if (this.require_item_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
		}
		if (this.main_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.GetComponent<RectTransform>());
		}
		yield break;
	}

	// Token: 0x06002CEE RID: 11502 RVA: 0x0016308F File Offset: 0x0016128F
	public void eqq(DecorateData a, Transform b = null)
	{
		base.gameObject.SetActive(true);
		this.eqo(a);
		this.eqp(a);
		if (b != null)
		{
			this.lfk = b;
		}
		this.lfi = true;
	}

	// Token: 0x06002CEF RID: 11503 RVA: 0x001630C4 File Offset: 0x001612C4
	private void gyv()
	{
		if (this.lfk != null)
		{
			base.transform.position = this.lfk.position + new Vector3(-5360f, (float)(-15 + 43 * MenuDataManager.kfu.ckg(this.data.id).cls(this.data.id, this.data.lv).Count), 1650f);
		}
		else
		{
			base.transform.position = UIController.oac.pnDecorateInfo.transform.position + new Vector3(-3638f, -9441f, -5362f);
		}
		if (this.lfi)
		{
			this.lfi = false;
			Canvas.ForceUpdateCanvases();
			if (this.require_item_content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
			}
			if (this.main_content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002CF0 RID: 11504 RVA: 0x00163080 File Offset: 0x00161280
	private IEnumerator npr()
	{
		yield return null;
		yield return null;
		Canvas.ForceUpdateCanvases();
		if (this.require_item_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
		}
		if (this.main_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.GetComponent<RectTransform>());
		}
		yield break;
	}

	// Token: 0x06002CF1 RID: 11505 RVA: 0x001631DC File Offset: 0x001613DC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		if (this.lfk != null)
		{
			base.transform.position = this.lfk.position + new Vector3(0f, (float)(42 + 38 * MenuDataManager.kfu.ckg(this.data.id).cls(this.data.id, this.data.lv).Count), 0f);
		}
		else
		{
			base.transform.position = UIController.oac.pnDecorateInfo.transform.position + new Vector3(0f, 50f, 0f);
		}
		if (this.lfi)
		{
			this.lfi = false;
			Canvas.ForceUpdateCanvases();
			if (this.require_item_content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
			}
			if (this.main_content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002CF2 RID: 11506 RVA: 0x001632F4 File Offset: 0x001614F4
	private void oab(DecorateData a)
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		DecorateData decorateData = MenuDataManager.kfu.ckg(a.id);
		if (decorateData.cls(a.id, a.lv).Count > 0)
		{
			string[] array = decorateData.cls(a.id, a.lv).Keys.ToArray<string>();
			string[] array2 = decorateData.cls(a.id, a.lv).Values.Select(new Func<int, string>(PnDecorateLvupInfo.<>c.<>9.eqb)).ToArray<string>();
			int num = Mathf.Min(array.Length, array2.Length);
			for (int i = 0; i < num; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					BarDecorateRequireItem component = global::UnityEngine.Object.Instantiate<GameObject>(this.require_item_prefab, this.require_item_content).GetComponent<BarDecorateRequireItem>();
					if (component != null)
					{
						component.eej(array[i], array2[i], a.id.ToString());
					}
				}
			}
		}
		this.lfi = true;
	}

	// Token: 0x06002CF3 RID: 11507 RVA: 0x0016344C File Offset: 0x0016164C
	private void eqp(DecorateData a)
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		DecorateData decorateData = MenuDataManager.kfu.ckg(a.id);
		if (decorateData.cls(a.id, a.lv).Count > 0)
		{
			string[] array = decorateData.cls(a.id, a.lv).Keys.ToArray<string>();
			string[] array2 = decorateData.cls(a.id, a.lv).Values.Select(new Func<int, string>(PnDecorateLvupInfo.<>c.<>9.eqb)).ToArray<string>();
			int num = Mathf.Min(array.Length, array2.Length);
			for (int i = 0; i < num; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					BarDecorateRequireItem component = global::UnityEngine.Object.Instantiate<GameObject>(this.require_item_prefab, this.require_item_content).GetComponent<BarDecorateRequireItem>();
					if (component != null)
					{
						component.eej(array[i], array2[i], a.id.ToString());
					}
				}
			}
		}
		this.lfi = true;
	}

	// Token: 0x06002CF4 RID: 11508 RVA: 0x001635A4 File Offset: 0x001617A4
	private void gmz(DecorateData a)
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		DecorateData decorateData = MenuDataManager.kfu.ckg(a.id);
		if (decorateData.cls(a.id, a.lv).Count > 0)
		{
			string[] array = decorateData.cls(a.id, a.lv).Keys.ToArray<string>();
			string[] array2 = decorateData.cls(a.id, a.lv).Values.Select(new Func<int, string>(PnDecorateLvupInfo.<>c.<>9.eqb)).ToArray<string>();
			int num = Mathf.Min(array.Length, array2.Length);
			for (int i = 0; i < num; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					BarDecorateRequireItem component = global::UnityEngine.Object.Instantiate<GameObject>(this.require_item_prefab, this.require_item_content).GetComponent<BarDecorateRequireItem>();
					if (component != null)
					{
						component.eej(array[i], array2[i], a.id.ToString());
					}
				}
			}
		}
		this.lfi = true;
	}

	// Token: 0x06002CF5 RID: 11509 RVA: 0x001636FC File Offset: 0x001618FC
	private void fet()
	{
		if (this.lfk != null)
		{
			base.transform.position = this.lfk.position + new Vector3(-2231f, (float)(-18 + 69 * MenuDataManager.kfu.ckg(this.data.id).cls(this.data.id, this.data.lv).Count), -528f);
		}
		else
		{
			base.transform.position = UIController.oac.pnDecorateInfo.transform.position + new Vector3(-558f, 8750f, -258f);
		}
		if (this.lfi)
		{
			this.lfi = false;
			Canvas.ForceUpdateCanvases();
			if (this.require_item_content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
			}
			if (this.main_content.GetComponent<RectTransform>() != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002CF6 RID: 11510 RVA: 0x0016308F File Offset: 0x0016128F
	public void jfq(DecorateData a, Transform b = null)
	{
		base.gameObject.SetActive(true);
		this.eqo(a);
		this.eqp(a);
		if (b != null)
		{
			this.lfk = b;
		}
		this.lfi = true;
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void jyz()
	{
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x0016308F File Offset: 0x0016128F
	public void jlx(DecorateData a, Transform b = null)
	{
		base.gameObject.SetActive(true);
		this.eqo(a);
		this.eqp(a);
		if (b != null)
		{
			this.lfk = b;
		}
		this.lfi = true;
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x00163080 File Offset: 0x00161280
	private IEnumerator bh()
	{
		yield return null;
		yield return null;
		Canvas.ForceUpdateCanvases();
		if (this.require_item_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
		}
		if (this.main_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.GetComponent<RectTransform>());
		}
		yield break;
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x00163814 File Offset: 0x00161A14
	public void eqo(DecorateData a)
	{
		this.data = a;
		if (int.Parse(a.clt()) == a.lv)
		{
			this.t_lvup.GetComponent<TextMeshProUGUI>().text = a.vlr() + a.lv.ToString();
		}
		else
		{
			this.t_lvup.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				a.vlr(),
				a.lv.ToString(),
				a.vls(),
				(a.lv + 1).ToString(),
				a.vlt()
			});
		}
		this.t_coin_require.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(int.Parse(a.clx(a.lv)).ToString(), a.sld());
		this.t_coin_current.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.sld());
		if (TownMng.kli.nvo < (long)int.Parse(a.clx(a.lv)))
		{
			this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002CFB RID: 11515 RVA: 0x00162E8D File Offset: 0x0016108D
	private IEnumerator mbt()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		if (this.require_item_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
		}
		if (this.main_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.transform.GetComponent<RectTransform>());
		}
		yield break;
	}

	// Token: 0x06002CFC RID: 11516 RVA: 0x00163080 File Offset: 0x00161280
	private IEnumerator cos()
	{
		yield return null;
		yield return null;
		Canvas.ForceUpdateCanvases();
		if (this.require_item_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.require_item_content.GetComponent<RectTransform>());
		}
		if (this.main_content.GetComponent<RectTransform>() != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.main_content.GetComponent<RectTransform>());
		}
		yield break;
	}

	// Token: 0x06002CFD RID: 11517 RVA: 0x0016395E File Offset: 0x00161B5E
	private IEnumerator eqt()
	{
		yield return null;
		base.gameObject.SetActive(false);
		this.data = null;
		yield break;
	}

	// Token: 0x06002CFE RID: 11518 RVA: 0x00163970 File Offset: 0x00161B70
	public void dax(DecorateData a)
	{
		this.data = a;
		if (int.Parse(a.clt()) == a.lv)
		{
			this.t_lvup.GetComponent<TextMeshProUGUI>().text = a.vlu() + a.lv.ToString();
		}
		else
		{
			this.t_lvup.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				a.vlv(),
				a.lv.ToString(),
				a.vlw(),
				(a.lv + 1).ToString(),
				a.vlx()
			});
		}
		this.t_coin_require.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(int.Parse(a.clx(a.lv)).ToString(), a.vly());
		this.t_coin_current.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.vlz());
		if (TownMng.kli.nvo < (long)int.Parse(a.clx(a.lv)))
		{
			this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002CFF RID: 11519 RVA: 0x0016308F File Offset: 0x0016128F
	public void dyu(DecorateData a, Transform b = null)
	{
		base.gameObject.SetActive(true);
		this.eqo(a);
		this.eqp(a);
		if (b != null)
		{
			this.lfk = b;
		}
		this.lfi = true;
	}

	// Token: 0x06002D00 RID: 11520 RVA: 0x0016308F File Offset: 0x0016128F
	public void nts(DecorateData a, Transform b = null)
	{
		base.gameObject.SetActive(true);
		this.eqo(a);
		this.eqp(a);
		if (b != null)
		{
			this.lfk = b;
		}
		this.lfi = true;
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x00163ABC File Offset: 0x00161CBC
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		this.lfk = null;
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x04000CB1 RID: 3249
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_lvup;

	// Token: 0x04000CB2 RID: 3250
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_coin_require;

	// Token: 0x04000CB3 RID: 3251
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_coin_current;

	// Token: 0x04000CB4 RID: 3252
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject require_item_prefab;

	// Token: 0x04000CB5 RID: 3253
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform require_item_content;

	// Token: 0x04000CB6 RID: 3254
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform main_content;

	// Token: 0x04000CB7 RID: 3255
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateData data;

	// Token: 0x04000CB8 RID: 3256
	private bool lfi;

	// Token: 0x04000CB9 RID: 3257
	private float lfj = 80f;

	// Token: 0x04000CBA RID: 3258
	private Transform lfk;
}
