using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200017B RID: 379
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class I18N_Text : MonoBehaviour
{
	// Token: 0x06001E81 RID: 7809 RVA: 0x000FA372 File Offset: 0x000F8572
	private void kfw()
	{
		base.StartCoroutine(this.dig());
	}

	// Token: 0x06001E82 RID: 7810 RVA: 0x000FA381 File Offset: 0x000F8581
	private IEnumerator dig()
	{
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kp.gie() == null || kp.gie().Count == 0)
		{
			Debug.Log(a.nml());
			yield return new WaitForSeconds(0.1f);
		}
		bool flag = false;
		using (List<I18N_Text>.Enumerator enumerator = MainController.kfg.i18N_Controller.i18n_texts.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == this)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			MainController.kfg.i18N_Controller.i18n_texts.Add(this);
		}
		this.UpdateText();
		yield break;
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x000FA390 File Offset: 0x000F8590
	public void kqc()
	{
		Debug.Log(MainController.kfg.i18N_Controller);
		this.UpdateText();
	}

	// Token: 0x06001E84 RID: 7812 RVA: 0x000FA3A8 File Offset: 0x000F85A8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (MainController.kfg != null && MainController.kfg.i18N_Controller != null && MainController.kfg.i18N_Controller.i18n_texts.Contains(this))
		{
			MainController.kfg.i18N_Controller.i18n_texts.Remove(this);
		}
	}

	// Token: 0x06001E85 RID: 7813 RVA: 0x000FA404 File Offset: 0x000F8604
	private void ekd()
	{
		if (MainController.kfg != null && MainController.kfg.i18N_Controller != null && MainController.kfg.i18N_Controller.i18n_texts.Contains(this))
		{
			MainController.kfg.i18N_Controller.i18n_texts.Remove(this);
		}
	}

	// Token: 0x06001E86 RID: 7814 RVA: 0x000FA460 File Offset: 0x000F8660
	private void dtv()
	{
		if (MainController.kfg != null && MainController.kfg.i18N_Controller != null && MainController.kfg.i18N_Controller.i18n_texts.Contains(this))
		{
			MainController.kfg.i18N_Controller.i18n_texts.Remove(this);
		}
	}

	// Token: 0x06001E87 RID: 7815 RVA: 0x000FA372 File Offset: 0x000F8572
	private void lyx()
	{
		base.StartCoroutine(this.dig());
	}

	// Token: 0x06001E88 RID: 7816 RVA: 0x000FA4BC File Offset: 0x000F86BC
	private void hmn()
	{
		if (MainController.kfg.i18N_Controller == null)
		{
			return;
		}
		TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
		if (component != null)
		{
			if (MainController.kfg.i18N_Controller.language == (fk)(-19))
			{
				if (component.font != MainController.kfg.i18N_Controller.koreanFont)
				{
					component.font = MainController.kfg.i18N_Controller.koreanFont;
				}
			}
			else if (component.font != MainController.kfg.i18N_Controller.normalFont)
			{
				component.font = MainController.kfg.i18N_Controller.normalFont;
			}
		}
		TextMeshPro component2 = base.GetComponent<TextMeshPro>();
		if (component2 != null)
		{
			if (MainController.kfg.i18N_Controller.language == (fk)(-35))
			{
				if (component2.font != MainController.kfg.i18N_Controller.koreanFont)
				{
					component2.font = MainController.kfg.i18N_Controller.koreanFont;
					return;
				}
			}
			else if (component2.font != MainController.kfg.i18N_Controller.normalFont)
			{
				component2.font = MainController.kfg.i18N_Controller.normalFont;
			}
		}
	}

	// Token: 0x06001E89 RID: 7817 RVA: 0x000FA381 File Offset: 0x000F8581
	private IEnumerator bqi()
	{
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kp.gie() == null || kp.gie().Count == 0)
		{
			Debug.Log(a.nml());
			yield return new WaitForSeconds(0.1f);
		}
		bool flag = false;
		using (List<I18N_Text>.Enumerator enumerator = MainController.kfg.i18N_Controller.i18n_texts.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == this)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			MainController.kfg.i18N_Controller.i18n_texts.Add(this);
		}
		this.UpdateText();
		yield break;
	}

	// Token: 0x06001E8B RID: 7819 RVA: 0x000FA390 File Offset: 0x000F8590
	public void oae()
	{
		Debug.Log(MainController.kfg.i18N_Controller);
		this.UpdateText();
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x000FA390 File Offset: 0x000F8590
	public void zg()
	{
		Debug.Log(MainController.kfg.i18N_Controller);
		this.UpdateText();
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x000FA381 File Offset: 0x000F8581
	private IEnumerator kin()
	{
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kp.gie() == null || kp.gie().Count == 0)
		{
			Debug.Log(a.nml());
			yield return new WaitForSeconds(0.1f);
		}
		bool flag = false;
		using (List<I18N_Text>.Enumerator enumerator = MainController.kfg.i18N_Controller.i18n_texts.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == this)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			MainController.kfg.i18N_Controller.i18n_texts.Add(this);
		}
		this.UpdateText();
		yield break;
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x000FA5EC File Offset: 0x000F87EC
	public void njp()
	{
		if (MainController.kfg == null)
		{
			Debug.LogError(a.nmm());
			return;
		}
		if (MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.nmn());
			return;
		}
		try
		{
			TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				if (this.id == a.nmo())
				{
					component.text = MainController.kfg.i18N_Controller.dhi(component.text, base.gameObject);
				}
				else
				{
					component.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
				}
			}
			else
			{
				TextMeshPro component2 = base.GetComponent<TextMeshPro>();
				if (component2 != null)
				{
					if (this.id == a.nmp())
					{
						component2.text = MainController.kfg.i18N_Controller.dhi(component2.text, base.gameObject);
					}
					else
					{
						component2.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
					}
				}
				else
				{
					Text component3 = base.GetComponent<Text>();
					if (component3 != null)
					{
						if (this.id == a.nmq())
						{
							component3.text = MainController.kfg.i18N_Controller.dhi(component3.text, base.gameObject);
						}
						else
						{
							component3.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.nmr(),
				base.gameObject.name,
				a.nms(),
				ex.Message,
				a.nmt(),
				ex.StackTrace
			}));
		}
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x000FA390 File Offset: 0x000F8590
	public void dih()
	{
		Debug.Log(MainController.kfg.i18N_Controller);
		this.UpdateText();
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x000FA7C8 File Offset: 0x000F89C8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void UpdateText()
	{
		if (MainController.kfg == null)
		{
			Debug.LogError(a.nmu());
			return;
		}
		if (MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.nmv());
			return;
		}
		try
		{
			TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				if (this.id == a.s())
				{
					component.text = MainController.kfg.i18N_Controller.dhi(component.text, base.gameObject);
				}
				else
				{
					component.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
				}
			}
			else
			{
				TextMeshPro component2 = base.GetComponent<TextMeshPro>();
				if (component2 != null)
				{
					if (this.id == a.s())
					{
						component2.text = MainController.kfg.i18N_Controller.dhi(component2.text, base.gameObject);
					}
					else
					{
						component2.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
					}
				}
				else
				{
					Text component3 = base.GetComponent<Text>();
					if (component3 != null)
					{
						if (this.id == a.s())
						{
							component3.text = MainController.kfg.i18N_Controller.dhi(component3.text, base.gameObject);
						}
						else
						{
							component3.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.nmw(),
				base.gameObject.name,
				a.kcz(),
				ex.Message,
				a.hvq(),
				ex.StackTrace
			}));
		}
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x000FA390 File Offset: 0x000F8590
	public void uy()
	{
		Debug.Log(MainController.kfg.i18N_Controller);
		this.UpdateText();
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x000FA372 File Offset: 0x000F8572
	private void omy()
	{
		base.StartCoroutine(this.dig());
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x000FA9A4 File Offset: 0x000F8BA4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		if (MainController.kfg.i18N_Controller == null)
		{
			return;
		}
		TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
		if (component != null)
		{
			if (MainController.kfg.i18N_Controller.language == fk.Korean)
			{
				if (component.font != MainController.kfg.i18N_Controller.koreanFont)
				{
					component.font = MainController.kfg.i18N_Controller.koreanFont;
				}
			}
			else if (component.font != MainController.kfg.i18N_Controller.normalFont)
			{
				component.font = MainController.kfg.i18N_Controller.normalFont;
			}
		}
		TextMeshPro component2 = base.GetComponent<TextMeshPro>();
		if (component2 != null)
		{
			if (MainController.kfg.i18N_Controller.language == fk.Korean)
			{
				if (component2.font != MainController.kfg.i18N_Controller.koreanFont)
				{
					component2.font = MainController.kfg.i18N_Controller.koreanFont;
					return;
				}
			}
			else if (component2.font != MainController.kfg.i18N_Controller.normalFont)
			{
				component2.font = MainController.kfg.i18N_Controller.normalFont;
			}
		}
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x000FA381 File Offset: 0x000F8581
	private IEnumerator ejr()
	{
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kp.gie() == null || kp.gie().Count == 0)
		{
			Debug.Log(a.nml());
			yield return new WaitForSeconds(0.1f);
		}
		bool flag = false;
		using (List<I18N_Text>.Enumerator enumerator = MainController.kfg.i18N_Controller.i18n_texts.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == this)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			MainController.kfg.i18N_Controller.i18n_texts.Add(this);
		}
		this.UpdateText();
		yield break;
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x000FAAD4 File Offset: 0x000F8CD4
	private void gel()
	{
		if (MainController.kfg != null && MainController.kfg.i18N_Controller != null && MainController.kfg.i18N_Controller.i18n_texts.Contains(this))
		{
			MainController.kfg.i18N_Controller.i18n_texts.Remove(this);
		}
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x000FA372 File Offset: 0x000F8572
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.StartCoroutine(this.dig());
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x000FAB30 File Offset: 0x000F8D30
	public void fvp()
	{
		if (MainController.kfg == null)
		{
			Debug.LogError(a.nmx());
			return;
		}
		if (MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.nmy());
			return;
		}
		try
		{
			TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				if (this.id == a.nmz())
				{
					component.text = MainController.kfg.i18N_Controller.dhi(component.text, base.gameObject);
				}
				else
				{
					component.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
				}
			}
			else
			{
				TextMeshPro component2 = base.GetComponent<TextMeshPro>();
				if (component2 != null)
				{
					if (this.id == a.nna())
					{
						component2.text = MainController.kfg.i18N_Controller.dhi(component2.text, base.gameObject);
					}
					else
					{
						component2.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
					}
				}
				else
				{
					Text component3 = base.GetComponent<Text>();
					if (component3 != null)
					{
						if (this.id == a.nnb())
						{
							component3.text = MainController.kfg.i18N_Controller.dhi(component3.text, base.gameObject);
						}
						else
						{
							component3.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.nnc(),
				base.gameObject.name,
				a.nnd(),
				ex.Message,
				a.nne(),
				ex.StackTrace
			}));
		}
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x000FAD0C File Offset: 0x000F8F0C
	public void hjl()
	{
		if (MainController.kfg == null)
		{
			Debug.LogError(a.nnf());
			return;
		}
		if (MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.nng());
			return;
		}
		try
		{
			TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				if (this.id == a.nnh())
				{
					component.text = MainController.kfg.i18N_Controller.dhi(component.text, base.gameObject);
				}
				else
				{
					component.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
				}
			}
			else
			{
				TextMeshPro component2 = base.GetComponent<TextMeshPro>();
				if (component2 != null)
				{
					if (this.id == a.nni())
					{
						component2.text = MainController.kfg.i18N_Controller.dhi(component2.text, base.gameObject);
					}
					else
					{
						component2.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
					}
				}
				else
				{
					Text component3 = base.GetComponent<Text>();
					if (component3 != null)
					{
						if (this.id == a.nnj())
						{
							component3.text = MainController.kfg.i18N_Controller.dhi(component3.text, base.gameObject);
						}
						else
						{
							component3.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.nnk(),
				base.gameObject.name,
				a.nnl(),
				ex.Message,
				a.nnm(),
				ex.StackTrace
			}));
		}
	}

	// Token: 0x06001E99 RID: 7833 RVA: 0x000FAEE8 File Offset: 0x000F90E8
	public void lvm()
	{
		if (MainController.kfg == null)
		{
			Debug.LogError(a.nnn());
			return;
		}
		if (MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.nno());
			return;
		}
		try
		{
			TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				if (this.id == a.nnp())
				{
					component.text = MainController.kfg.i18N_Controller.dhi(component.text, base.gameObject);
				}
				else
				{
					component.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
				}
			}
			else
			{
				TextMeshPro component2 = base.GetComponent<TextMeshPro>();
				if (component2 != null)
				{
					if (this.id == a.nnq())
					{
						component2.text = MainController.kfg.i18N_Controller.dhi(component2.text, base.gameObject);
					}
					else
					{
						component2.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
					}
				}
				else
				{
					Text component3 = base.GetComponent<Text>();
					if (component3 != null)
					{
						if (this.id == a.nnr())
						{
							component3.text = MainController.kfg.i18N_Controller.dhi(component3.text, base.gameObject);
						}
						else
						{
							component3.text = MainController.kfg.i18N_Controller.dhe(this.id, null);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.nns(),
				base.gameObject.name,
				a.nnt(),
				ex.Message,
				a.nnu(),
				ex.StackTrace
			}));
		}
	}

	// Token: 0x040008F4 RID: 2292
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string id;
}
