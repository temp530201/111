using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000219 RID: 537
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnDecorateInfo : MonoBehaviour
{
	// Token: 0x06002C9F RID: 11423 RVA: 0x00161834 File Offset: 0x0015FA34
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.ley = base.transform.localPosition;
	}

	// Token: 0x06002CA0 RID: 11424 RVA: 0x00161848 File Offset: 0x0015FA48
	public void oeo()
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002CA2 RID: 11426 RVA: 0x001618B8 File Offset: 0x0015FAB8
	public void epv(DecorateData a)
	{
		this.data = a;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		this.t_titlename.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		string[] array = a.clw();
		List<object> list = new List<object>();
		if (!string.IsNullOrEmpty(array[0]))
		{
			list.Add(array[0]);
		}
		if (!string.IsNullOrEmpty(array[1]))
		{
			list.Add(ZZTool.dxs(array[1], a.sld()));
		}
		if (!string.IsNullOrEmpty(array[2]))
		{
			list.Add(ZZTool.dxs(array[2], a.sld()));
		}
		if (!string.IsNullOrEmpty(array[3]))
		{
			list.Add(ZZTool.dxs(array[3], a.sld()));
		}
		if (!string.IsNullOrEmpty(array[4]))
		{
			list.Add(ZZTool.dxs(array[4], a.sld()));
		}
		for (int i = 0; i < list.Count; i++)
		{
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhg(a.clp(a.lv), list.ToArray());
		if (a.id == 20039)
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vkn(), null);
		}
		else
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vko(), null);
		}
		this.t_lv.GetComponent<TextMeshProUGUI>().text = a.vkp() + a.lv.ToString();
		this.t_coin_require.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(int.Parse(jl.ftf(a.id.ToString()).lrr).ToString(), a.sld());
		this.t_coin_current.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.sld());
		if (TownMng.kli.nvo < (long)int.Parse(jl.ftf(a.id.ToString()).lrr))
		{
			this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002CA3 RID: 11427 RVA: 0x00161B28 File Offset: 0x0015FD28
	private void epw(DecorateData a)
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		jk jk = jl.ftf(a.id.ToString());
		if (!string.IsNullOrEmpty(jk.lrs) && !string.IsNullOrEmpty(jk.lrt))
		{
			string[] array = jk.lrs.Split('|', StringSplitOptions.None);
			string[] array2 = jk.lrt.Split('|', StringSplitOptions.None);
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
		this.lex = true;
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x00161C44 File Offset: 0x0015FE44
	public void nph(DecorateData a)
	{
		this.data = a;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		this.t_titlename.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		string[] array = a.clw();
		List<object> list = new List<object>();
		if (!string.IsNullOrEmpty(array[0]))
		{
			list.Add(array[0]);
		}
		if (!string.IsNullOrEmpty(array[1]))
		{
			list.Add(ZZTool.dxs(array[1], a.vkq()));
		}
		if (!string.IsNullOrEmpty(array[2]))
		{
			list.Add(ZZTool.dxs(array[2], a.vkr()));
		}
		if (!string.IsNullOrEmpty(array[3]))
		{
			list.Add(ZZTool.dxs(array[3], a.vks()));
		}
		if (!string.IsNullOrEmpty(array[4]))
		{
			list.Add(ZZTool.dxs(array[4], a.vkt()));
		}
		for (int i = 0; i < list.Count; i++)
		{
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhg(a.clp(a.lv), list.ToArray());
		if (a.id == -47)
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vku(), null);
		}
		else
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vkv(), null);
		}
		this.t_lv.GetComponent<TextMeshProUGUI>().text = a.vkw() + a.lv.ToString();
		this.t_coin_require.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(int.Parse(jl.ftf(a.id.ToString()).lrr).ToString(), a.vkx());
		this.t_coin_current.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.vky());
		if (TownMng.kli.nvo < (long)int.Parse(jl.ftf(a.id.ToString()).lrr))
		{
			this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002CA5 RID: 11429 RVA: 0x00161EB0 File Offset: 0x001600B0
	private IEnumerator dyw()
	{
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

	// Token: 0x06002CA6 RID: 11430 RVA: 0x00161EB0 File Offset: 0x001600B0
	private IEnumerator ljr()
	{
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

	// Token: 0x06002CA7 RID: 11431 RVA: 0x00161EBF File Offset: 0x001600BF
	private IEnumerator epy()
	{
		yield return null;
		base.gameObject.SetActive(false);
		this.data = null;
		yield break;
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x00161EBF File Offset: 0x001600BF
	private IEnumerator hxc()
	{
		yield return null;
		base.gameObject.SetActive(false);
		this.data = null;
		yield break;
	}

	// Token: 0x06002CA9 RID: 11433 RVA: 0x00161834 File Offset: 0x0015FA34
	private void dfp()
	{
		this.ley = base.transform.localPosition;
	}

	// Token: 0x06002CAA RID: 11434 RVA: 0x00161ED0 File Offset: 0x001600D0
	public void epx(DecorateData a, Transform b = null)
	{
		if (this.lew != null)
		{
			base.StopCoroutine(this.lew);
			this.lew = null;
		}
		base.gameObject.SetActive(true);
		if (a.is_unlock && !a.is_created)
		{
			this.bg_intro.SetActive(false);
			this.bg_blueprint.SetActive(true);
			this.bg_lock.SetActive(false);
			this.epw(a);
			this.epv(a);
		}
		else if (a.is_unlock && a.is_created)
		{
			this.epv(a);
			this.bg_intro.SetActive(true);
			this.bg_lock.SetActive(false);
			this.bg_blueprint.SetActive(false);
		}
		else
		{
			this.epv(a);
			this.bg_intro.SetActive(false);
			this.bg_lock.SetActive(true);
			if (a.id == 20039)
			{
				this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vkn(), null);
			}
			else
			{
				this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vko(), null);
			}
			this.bg_blueprint.SetActive(false);
		}
		if (b != null)
		{
			base.transform.position = b.position + new Vector3(0f, 110f, 0f);
		}
		else
		{
			base.transform.localPosition = this.ley;
		}
		this.lex = true;
	}

	// Token: 0x06002CAB RID: 11435 RVA: 0x0016205C File Offset: 0x0016025C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		if (this.lex)
		{
			this.lex = false;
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

	// Token: 0x06002CAC RID: 11436 RVA: 0x001620C4 File Offset: 0x001602C4
	public void lbj(DecorateData a)
	{
		this.data = a;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		this.t_titlename.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		string[] array = a.clw();
		List<object> list = new List<object>();
		if (!string.IsNullOrEmpty(array[0]))
		{
			list.Add(array[0]);
		}
		if (!string.IsNullOrEmpty(array[1]))
		{
			list.Add(ZZTool.dxs(array[1], a.vkz()));
		}
		if (!string.IsNullOrEmpty(array[2]))
		{
			list.Add(ZZTool.dxs(array[2], a.vla()));
		}
		if (!string.IsNullOrEmpty(array[3]))
		{
			list.Add(ZZTool.dxs(array[3], a.vlb()));
		}
		if (!string.IsNullOrEmpty(array[4]))
		{
			list.Add(ZZTool.dxs(array[4], a.vlc()));
		}
		for (int i = 0; i < list.Count; i++)
		{
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhg(a.clp(a.lv), list.ToArray());
		if (a.id == 49)
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vld(), null);
		}
		else
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vle(), null);
		}
		this.t_lv.GetComponent<TextMeshProUGUI>().text = a.vlf() + a.lv.ToString();
		this.t_coin_require.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(int.Parse(jl.ftf(a.id.ToString()).lrr).ToString(), a.vlg());
		this.t_coin_current.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.vlh());
		if (TownMng.kli.nvo < (long)int.Parse(jl.ftf(a.id.ToString()).lrr))
		{
			this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002CAD RID: 11437 RVA: 0x00161EB0 File Offset: 0x001600B0
	private IEnumerator jxw()
	{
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

	// Token: 0x06002CAE RID: 11438 RVA: 0x00162330 File Offset: 0x00160530
	public void emp()
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002CAF RID: 11439 RVA: 0x001623A0 File Offset: 0x001605A0
	public void dna()
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x00162410 File Offset: 0x00160610
	public void lzv()
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x00162480 File Offset: 0x00160680
	private void nmx(DecorateData a)
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		jk jk = jl.ftf(a.id.ToString());
		if (!string.IsNullOrEmpty(jk.lrs) && !string.IsNullOrEmpty(jk.lrt))
		{
			string[] array = jk.lrs.Split('\u0013', StringSplitOptions.None);
			string[] array2 = jk.lrt.Split((char)(-78), StringSplitOptions.None);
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
		this.lex = true;
	}

	// Token: 0x06002CB3 RID: 11443 RVA: 0x00161EBF File Offset: 0x001600BF
	private IEnumerator iso()
	{
		yield return null;
		base.gameObject.SetActive(false);
		this.data = null;
		yield break;
	}

	// Token: 0x06002CB4 RID: 11444 RVA: 0x0016259C File Offset: 0x0016079C
	private void loy()
	{
		if (this.lex)
		{
			this.lex = false;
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

	// Token: 0x06002CB5 RID: 11445 RVA: 0x00162603 File Offset: 0x00160803
	private IEnumerator iow()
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

	// Token: 0x06002CB6 RID: 11446 RVA: 0x00161EB0 File Offset: 0x001600B0
	private IEnumerator eqa()
	{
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

	// Token: 0x06002CB7 RID: 11447 RVA: 0x00162614 File Offset: 0x00160814
	public void dwq(DecorateData a)
	{
		this.data = a;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		this.t_titlename.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		string[] array = a.clw();
		List<object> list = new List<object>();
		if (!string.IsNullOrEmpty(array[0]))
		{
			list.Add(array[0]);
		}
		if (!string.IsNullOrEmpty(array[1]))
		{
			list.Add(ZZTool.dxs(array[1], a.vli()));
		}
		if (!string.IsNullOrEmpty(array[2]))
		{
			list.Add(ZZTool.dxs(array[2], a.vlj()));
		}
		if (!string.IsNullOrEmpty(array[3]))
		{
			list.Add(ZZTool.dxs(array[3], a.vlk()));
		}
		if (!string.IsNullOrEmpty(array[4]))
		{
			list.Add(ZZTool.dxs(array[4], a.vll()));
		}
		for (int i = 0; i < list.Count; i++)
		{
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhg(a.clp(a.lv), list.ToArray());
		if (a.id == -79)
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vlm(), null);
		}
		else
		{
			this.t_lock_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(a.vln(), null);
		}
		this.t_lv.GetComponent<TextMeshProUGUI>().text = a.vlo() + a.lv.ToString();
		this.t_coin_require.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(int.Parse(jl.ftf(a.id.ToString()).lrr).ToString(), a.vlp());
		this.t_coin_current.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.vlq());
		if (TownMng.kli.nvo < (long)int.Parse(jl.ftf(a.id.ToString()).lrr))
		{
			this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_coin_current.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002CB8 RID: 11448 RVA: 0x00162880 File Offset: 0x00160A80
	private void mup()
	{
		if (this.lex)
		{
			this.lex = false;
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

	// Token: 0x06002CB9 RID: 11449 RVA: 0x00162603 File Offset: 0x00160803
	private IEnumerator epz()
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

	// Token: 0x06002CBA RID: 11450 RVA: 0x001628E8 File Offset: 0x00160AE8
	private void lh()
	{
		if (this.lex)
		{
			this.lex = false;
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

	// Token: 0x06002CBB RID: 11451 RVA: 0x00162950 File Offset: 0x00160B50
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		foreach (object obj in this.require_item_content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x04000C97 RID: 3223
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc;

	// Token: 0x04000C98 RID: 3224
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_lock_desc;

	// Token: 0x04000C99 RID: 3225
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_name;

	// Token: 0x04000C9A RID: 3226
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_titlename;

	// Token: 0x04000C9B RID: 3227
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_lv;

	// Token: 0x04000C9C RID: 3228
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_coin_require;

	// Token: 0x04000C9D RID: 3229
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_coin_current;

	// Token: 0x04000C9E RID: 3230
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg_blueprint;

	// Token: 0x04000C9F RID: 3231
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg_intro;

	// Token: 0x04000CA0 RID: 3232
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg_lock;

	// Token: 0x04000CA1 RID: 3233
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject require_item_prefab;

	// Token: 0x04000CA2 RID: 3234
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform require_item_content;

	// Token: 0x04000CA3 RID: 3235
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform main_content;

	// Token: 0x04000CA4 RID: 3236
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateData data;

	// Token: 0x04000CA5 RID: 3237
	private Coroutine lew;

	// Token: 0x04000CA6 RID: 3238
	private bool lex;

	// Token: 0x04000CA7 RID: 3239
	private Vector3 ley;
}
