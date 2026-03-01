using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000176 RID: 374
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class I18N_Controller : MonoBehaviour
{
	// Token: 0x06001E24 RID: 7716 RVA: 0x000F78D8 File Offset: 0x000F5AD8
	public string dhe(string a, GameObject b = null)
	{
		if (a == a.s())
		{
			return a.s();
		}
		this.dgy();
		kn kn;
		if (!this.koi.TryGetValue(a, out kn))
		{
			Debug.LogWarning(a.nhd() + a + a.nhe());
			return a;
		}
		if (b != null)
		{
			this.dhb(b);
		}
		string text = a.s();
		switch (this.language)
		{
		case fk.English:
			text = kn.lyj;
			break;
		case fk.Chinese_simplified:
			text = kn.lyh;
			break;
		case fk.Chinese_traditional:
			text = kn.lyi;
			break;
		case fk.Japanese:
			text = kn.lyk;
			break;
		case fk.Russian:
			text = kn.lyl;
			break;
		case fk.Spanish:
			text = kn.lym;
			break;
		case fk.Portuguese:
			text = kn.lyn;
			break;
		case fk.German:
			text = kn.lyo;
			break;
		case fk.French:
			text = kn.lyp;
			break;
		case fk.Polish:
			text = kn.lyq;
			break;
		case fk.Korean:
			text = kn.lyr;
			break;
		case fk.Italian:
			text = kn.lys;
			break;
		default:
			text = a.gfe();
			break;
		}
		return text.Replace(a.kwm(), a.hvq());
	}

	// Token: 0x06001E25 RID: 7717 RVA: 0x000F7A04 File Offset: 0x000F5C04
	public string bdu(string a, params object[] parameters)
	{
		string text = this.dhe(a, null);
		if (parameters != null && parameters.Length != 0)
		{
			text = string.Format(text, parameters);
		}
		return text;
	}

	// Token: 0x06001E26 RID: 7718 RVA: 0x000F7A2C File Offset: 0x000F5C2C
	public string dhh(string a)
	{
		this.dgy();
		foreach (KeyValuePair<string, kn> keyValuePair in this.koi)
		{
			kn value = keyValuePair.Value;
			bool flag = false;
			switch (this.language)
			{
			case fk.English:
				flag = value.lyj == a;
				break;
			case fk.Chinese_simplified:
				flag = value.lyh == a;
				break;
			case fk.Chinese_traditional:
				flag = value.lyi == a;
				break;
			case fk.Japanese:
				flag = value.lyk == a;
				break;
			case fk.Russian:
				flag = value.lyl == a;
				break;
			case fk.Spanish:
				flag = value.lym == a;
				break;
			case fk.Portuguese:
				flag = value.lyn == a;
				break;
			case fk.German:
				flag = value.lyo == a;
				break;
			case fk.French:
				flag = value.lyp == a;
				break;
			case fk.Polish:
				flag = value.lyq == a;
				break;
			case fk.Korean:
				flag = value.lyr == a;
				break;
			case fk.Italian:
				flag = value.lys == a;
				break;
			}
			if (flag)
			{
				return value.lyg;
			}
		}
		return a.s();
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x000F7BB4 File Offset: 0x000F5DB4
	public string osl(string a, params object[] parameters)
	{
		string text = this.dhe(a, null);
		if (parameters != null && parameters.Length != 0)
		{
			text = string.Format(text, parameters);
		}
		return text;
	}

	// Token: 0x06001E28 RID: 7720 RVA: 0x000F7BDC File Offset: 0x000F5DDC
	public void fef(GameObject a)
	{
		if (this.language == (fk)(-60))
		{
			if (a.GetComponent<TextMeshProUGUI>().font != this.koreanFont)
			{
				a.GetComponent<TextMeshProUGUI>().font = this.koreanFont;
				return;
			}
		}
		else if (a.GetComponent<TextMeshProUGUI>().font != this.normalFont)
		{
			a.GetComponent<TextMeshProUGUI>().font = this.normalFont;
		}
	}

	// Token: 0x06001E29 RID: 7721 RVA: 0x000F7C48 File Offset: 0x000F5E48
	public string krh(string a, GameObject b = null)
	{
		if (a == a.nhf())
		{
			return a.nhg();
		}
		this.dgy();
		if (b != null)
		{
			this.dhb(b);
		}
		kn kn = null;
		if (!this.kok.TryGetValue(a, out kn))
		{
			return a;
		}
		string text = a.nhh();
		try
		{
			switch (this.language)
			{
			case fk.English:
				text = kn.lyj;
				break;
			case fk.Chinese_simplified:
				text = kn.lyh;
				break;
			case fk.Chinese_traditional:
				text = kn.lyi;
				break;
			case fk.Japanese:
				text = kn.lyk;
				break;
			case fk.Russian:
				text = kn.lyl;
				break;
			case fk.Spanish:
				text = kn.lym;
				break;
			case fk.Portuguese:
				text = kn.lyn;
				break;
			case fk.German:
				text = kn.lyo;
				break;
			case fk.French:
				text = kn.lyp;
				break;
			case fk.Polish:
				text = kn.lyq;
				break;
			case fk.Korean:
				text = kn.lyr;
				break;
			case fk.Italian:
				text = kn.lys;
				break;
			default:
				text = a;
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = a;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nhi() + ex.Message);
			text = a;
		}
		text = text.Replace(a.nhj(), a.nhk());
		return text;
	}

	// Token: 0x06001E2A RID: 7722 RVA: 0x000F7D94 File Offset: 0x000F5F94
	private void dgy()
	{
		if (!this.kol)
		{
			List<kn> list = kp.gie();
			if (list != null && list.Count > 0)
			{
				this.koi.Clear();
				this.kok.Clear();
				foreach (kn kn in list)
				{
					if (!string.IsNullOrEmpty(kn.lyg) && !this.koi.ContainsKey(kn.lyg))
					{
						this.koi[kn.lyg] = kn;
						if (!string.IsNullOrEmpty(kn.lyh) && !this.kok.ContainsKey(kn.lyh))
						{
							this.kok[kn.lyh] = kn;
						}
					}
				}
				this.kol = true;
				Debug.Log(string.Format(a.nhl(), this.koi.Count, this.kok.Count));
			}
		}
	}

	// Token: 0x06001E2B RID: 7723 RVA: 0x000F7EB0 File Offset: 0x000F60B0
	public void jdg()
	{
		SystemLanguage systemLanguage = Application.systemLanguage;
		int num = 0;
		if (systemLanguage <= (SystemLanguage)97)
		{
			if (systemLanguage != SystemLanguage.Chinese)
			{
				if (systemLanguage != (SystemLanguage)(-64))
				{
					goto IL_002E;
				}
				num = 3;
				goto IL_002E;
			}
		}
		else if (systemLanguage != SystemLanguage.Greek)
		{
			if (systemLanguage != (SystemLanguage)(-31))
			{
				goto IL_002E;
			}
			num = 2;
			goto IL_002E;
		}
		num = 1;
		IL_002E:
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = num;
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().uu(num);
	}

	// Token: 0x06001E2C RID: 7724 RVA: 0x000F7F30 File Offset: 0x000F6130
	private void onl()
	{
		if (!this.kom)
		{
			List<kq> list = kr.giy();
			if (list != null && list.Count > 0)
			{
				this.koj.Clear();
				foreach (kq kq in list)
				{
					if (!string.IsNullOrEmpty(kq.lyx) && !this.koj.ContainsKey(kq.lyx))
					{
						this.koj[kq.lyx] = kq;
					}
				}
				this.kom = true;
				Debug.Log(string.Format(a.nhm(), this.koj.Count));
			}
		}
	}

	// Token: 0x06001E2D RID: 7725 RVA: 0x000F8000 File Offset: 0x000F6200
	public void bmq()
	{
		SystemLanguage systemLanguage = Application.systemLanguage;
		int num = 0;
		if (systemLanguage <= (SystemLanguage)(-54))
		{
			if (systemLanguage != SystemLanguage.Chinese)
			{
				if (systemLanguage != (SystemLanguage)(-29))
				{
					goto IL_002E;
				}
				num = 3;
				goto IL_002E;
			}
		}
		else if (systemLanguage != SystemLanguage.German)
		{
			if (systemLanguage != SystemLanguage.French)
			{
				goto IL_002E;
			}
			num = 2;
			goto IL_002E;
		}
		num = 1;
		IL_002E:
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = num;
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().uu(num);
	}

	// Token: 0x06001E2E RID: 7726 RVA: 0x000F8080 File Offset: 0x000F6280
	public void mjy()
	{
		SystemLanguage systemLanguage = Application.systemLanguage;
		int num = 0;
		if (systemLanguage <= (SystemLanguage)(-75))
		{
			if (systemLanguage != SystemLanguage.Chinese)
			{
				if (systemLanguage != (SystemLanguage)(-65))
				{
					goto IL_002D;
				}
				num = 3;
				goto IL_002D;
			}
		}
		else if (systemLanguage != (SystemLanguage)(-1))
		{
			if (systemLanguage != (SystemLanguage)(-40))
			{
				goto IL_002D;
			}
			num = 2;
			goto IL_002D;
		}
		num = 1;
		IL_002D:
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = num;
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().uu(num);
	}

	// Token: 0x06001E2F RID: 7727 RVA: 0x000F8100 File Offset: 0x000F6300
	public void nvz()
	{
		if (this.koreanFont == null || this.normalFont == null)
		{
			Debug.LogError(a.nhn());
			return;
		}
		this.dgy();
		this.language = fk.English;
		foreach (I18N_Text i18N_Text in this.i18n_texts)
		{
			i18N_Text.dih();
		}
		foreach (I18N_Image i18N_Image in this.i18n_images)
		{
			if (i18N_Image != null)
			{
				i18N_Image.dhp();
			}
		}
		this.dhc();
	}

	// Token: 0x06001E30 RID: 7728 RVA: 0x000F81D4 File Offset: 0x000F63D4
	public void mmj()
	{
		SystemLanguage systemLanguage = Application.systemLanguage;
		int num = 0;
		if (systemLanguage <= (SystemLanguage)68)
		{
			if (systemLanguage != SystemLanguage.Chinese)
			{
				if (systemLanguage != (SystemLanguage)69)
				{
					goto IL_002E;
				}
				num = 3;
				goto IL_002E;
			}
		}
		else if (systemLanguage != (SystemLanguage)(-89))
		{
			if (systemLanguage != (SystemLanguage)(-9))
			{
				goto IL_002E;
			}
			num = 2;
			goto IL_002E;
		}
		num = 1;
		IL_002E:
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = num;
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().uu(num);
	}

	// Token: 0x06001E32 RID: 7730 RVA: 0x000F8294 File Offset: 0x000F6494
	public void dha()
	{
		if (this.koreanFont == null || this.normalFont == null)
		{
			Debug.LogError(a.nho());
			return;
		}
		this.dgy();
		this.language = fk.English;
		foreach (I18N_Text i18N_Text in this.i18n_texts)
		{
			i18N_Text.dih();
		}
		foreach (I18N_Image i18N_Image in this.i18n_images)
		{
			if (i18N_Image != null)
			{
				i18N_Image.dhp();
			}
		}
		this.dhc();
	}

	// Token: 0x06001E33 RID: 7731 RVA: 0x000F8368 File Offset: 0x000F6568
	public string dhg(string a, params object[] parameters)
	{
		string text = this.dhe(a, null);
		if (parameters != null && parameters.Length != 0)
		{
			text = string.Format(text, parameters);
		}
		return text;
	}

	// Token: 0x06001E34 RID: 7732 RVA: 0x000F8390 File Offset: 0x000F6590
	private void dgz()
	{
		if (!this.kom)
		{
			List<kq> list = kr.giy();
			if (list != null && list.Count > 0)
			{
				this.koj.Clear();
				foreach (kq kq in list)
				{
					if (!string.IsNullOrEmpty(kq.lyx) && !this.koj.ContainsKey(kq.lyx))
					{
						this.koj[kq.lyx] = kq;
					}
				}
				this.kom = true;
				Debug.Log(string.Format(a.nhp(), this.koj.Count));
			}
		}
	}

	// Token: 0x06001E35 RID: 7733 RVA: 0x000F8460 File Offset: 0x000F6660
	public void dhc()
	{
		SystemLanguage systemLanguage = Application.systemLanguage;
		int num = 0;
		if (systemLanguage <= SystemLanguage.Japanese)
		{
			if (systemLanguage != SystemLanguage.Chinese)
			{
				if (systemLanguage != SystemLanguage.Japanese)
				{
					goto IL_002E;
				}
				num = 3;
				goto IL_002E;
			}
		}
		else if (systemLanguage != SystemLanguage.ChineseSimplified)
		{
			if (systemLanguage != SystemLanguage.ChineseTraditional)
			{
				goto IL_002E;
			}
			num = 2;
			goto IL_002E;
		}
		num = 1;
		IL_002E:
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = num;
		UIController.oac.pnSetting.GetComponent<PnSetting>().languageDropdown.GetComponent<DropDown_I18N>().uu(num);
	}

	// Token: 0x06001E36 RID: 7734 RVA: 0x000F84E0 File Offset: 0x000F66E0
	public string fmy(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.nhq();
		}
		this.dgz();
		kq kq;
		if (!this.koj.TryGetValue(a, out kq))
		{
			Debug.LogWarning(a.nhr() + a + a.nhs());
			return a.nht();
		}
		string text = a.nhu();
		switch (this.language)
		{
		case fk.English:
			text = kq.lza;
			break;
		case fk.Chinese_simplified:
			text = kq.lyy;
			break;
		case fk.Chinese_traditional:
			text = kq.lyz;
			break;
		case fk.Japanese:
			text = kq.lzb;
			break;
		default:
			text = kq.lza;
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = kq.lza;
			if (string.IsNullOrEmpty(text))
			{
				text = kq.lyy;
			}
		}
		return text;
	}

	// Token: 0x06001E37 RID: 7735 RVA: 0x000F859C File Offset: 0x000F679C
	public string gjh(string a, GameObject b = null)
	{
		if (a == a.nhv())
		{
			return a.nhw();
		}
		this.dgy();
		kn kn;
		if (!this.koi.TryGetValue(a, out kn))
		{
			Debug.LogWarning(a.nhx() + a + a.nhy());
			return a;
		}
		if (b != null)
		{
			this.dhb(b);
		}
		string text = a.nhz();
		switch (this.language)
		{
		case fk.English:
			text = kn.lyj;
			break;
		case fk.Chinese_simplified:
			text = kn.lyh;
			break;
		case fk.Chinese_traditional:
			text = kn.lyi;
			break;
		case fk.Japanese:
			text = kn.lyk;
			break;
		case fk.Russian:
			text = kn.lyl;
			break;
		case fk.Spanish:
			text = kn.lym;
			break;
		case fk.Portuguese:
			text = kn.lyn;
			break;
		case fk.German:
			text = kn.lyo;
			break;
		case fk.French:
			text = kn.lyp;
			break;
		case fk.Polish:
			text = kn.lyq;
			break;
		case fk.Korean:
			text = kn.lyr;
			break;
		case fk.Italian:
			text = kn.lys;
			break;
		default:
			text = a.nia();
			break;
		}
		return text.Replace(a.nib(), a.nic());
	}

	// Token: 0x06001E38 RID: 7736 RVA: 0x000F86C8 File Offset: 0x000F68C8
	public void cqq()
	{
		if (this.koreanFont == null || this.normalFont == null)
		{
			Debug.LogError(a.nid());
			return;
		}
		this.dgy();
		this.language = fk.English;
		foreach (I18N_Text i18N_Text in this.i18n_texts)
		{
			i18N_Text.dih();
		}
		foreach (I18N_Image i18N_Image in this.i18n_images)
		{
			if (i18N_Image != null)
			{
				i18N_Image.dhp();
			}
		}
		this.dhc();
	}

	// Token: 0x06001E39 RID: 7737 RVA: 0x000F879C File Offset: 0x000F699C
	public void ndb()
	{
		if (this.koreanFont == null || this.normalFont == null)
		{
			Debug.LogError(a.nie());
			return;
		}
		this.dgy();
		this.language = fk.English;
		foreach (I18N_Text i18N_Text in this.i18n_texts)
		{
			i18N_Text.dih();
		}
		foreach (I18N_Image i18N_Image in this.i18n_images)
		{
			if (i18N_Image != null)
			{
				i18N_Image.dhp();
			}
		}
		this.dhc();
	}

	// Token: 0x06001E3A RID: 7738 RVA: 0x000F8870 File Offset: 0x000F6A70
	public string dhi(string a, GameObject b = null)
	{
		if (a == a.s())
		{
			return a.s();
		}
		this.dgy();
		if (b != null)
		{
			this.dhb(b);
		}
		kn kn = null;
		if (!this.kok.TryGetValue(a, out kn))
		{
			return a;
		}
		string text = a.s();
		try
		{
			switch (this.language)
			{
			case fk.English:
				text = kn.lyj;
				break;
			case fk.Chinese_simplified:
				text = kn.lyh;
				break;
			case fk.Chinese_traditional:
				text = kn.lyi;
				break;
			case fk.Japanese:
				text = kn.lyk;
				break;
			case fk.Russian:
				text = kn.lyl;
				break;
			case fk.Spanish:
				text = kn.lym;
				break;
			case fk.Portuguese:
				text = kn.lyn;
				break;
			case fk.German:
				text = kn.lyo;
				break;
			case fk.French:
				text = kn.lyp;
				break;
			case fk.Polish:
				text = kn.lyq;
				break;
			case fk.Korean:
				text = kn.lyr;
				break;
			case fk.Italian:
				text = kn.lys;
				break;
			default:
				text = a;
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = a;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nif() + ex.Message);
			text = a;
		}
		text = text.Replace(a.kwm(), a.hvq());
		return text;
	}

	// Token: 0x06001E3B RID: 7739 RVA: 0x000F89BC File Offset: 0x000F6BBC
	public void dhd(fk a)
	{
		this.language = a;
		UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.language = (int)a;
		if (this.koreanFont == null || this.normalFont == null)
		{
			Debug.LogError(a.nig());
			return;
		}
		foreach (I18N_Text i18N_Text in this.i18n_texts)
		{
			if (i18N_Text == null)
			{
				Debug.LogWarning(a.nih());
			}
			else
			{
				TextMeshProUGUI component = i18N_Text.GetComponent<TextMeshProUGUI>();
				if (component == null)
				{
					Debug.LogWarning(a.nii() + i18N_Text.name + a.nij());
				}
				else
				{
					if (a == fk.Korean)
					{
						if (component.font != this.koreanFont)
						{
							component.font = this.koreanFont;
						}
					}
					else if (component.font != this.normalFont)
					{
						component.font = this.normalFont;
					}
					i18N_Text.UpdateText();
				}
			}
		}
		foreach (I18N_Image i18N_Image in this.i18n_images)
		{
			if (i18N_Image != null)
			{
				i18N_Image.dhq();
			}
		}
		if (UIController.oac != null && UIController.oac.pnDropInfo != null)
		{
			PnDropInfo component2 = UIController.oac.pnDropInfo.GetComponent<PnDropInfo>();
			if (component2 != null)
			{
				component2.ern();
			}
		}
		if (UIController.oac != null && UIController.oac.pnCodex != null)
		{
			PnCodex component3 = UIController.oac.pnCodex.GetComponent<PnCodex>();
			if (component3 != null)
			{
				component3.enc();
			}
		}
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().feh();
	}

	// Token: 0x06001E3C RID: 7740 RVA: 0x000F8BC8 File Offset: 0x000F6DC8
	public void itp(GameObject a)
	{
		if (this.language == (fk)(-22))
		{
			if (a.GetComponent<TextMeshProUGUI>().font != this.koreanFont)
			{
				a.GetComponent<TextMeshProUGUI>().font = this.koreanFont;
				return;
			}
		}
		else if (a.GetComponent<TextMeshProUGUI>().font != this.normalFont)
		{
			a.GetComponent<TextMeshProUGUI>().font = this.normalFont;
		}
	}

	// Token: 0x06001E3D RID: 7741 RVA: 0x000F8C34 File Offset: 0x000F6E34
	public string gsi(string a, params object[] parameters)
	{
		string text = this.dhe(a, null);
		if (parameters != null && parameters.Length != 0)
		{
			text = string.Format(text, parameters);
		}
		return text;
	}

	// Token: 0x06001E3E RID: 7742 RVA: 0x000F8C5C File Offset: 0x000F6E5C
	public void dhb(GameObject a)
	{
		if (this.language == fk.Korean)
		{
			if (a.GetComponent<TextMeshProUGUI>().font != this.koreanFont)
			{
				a.GetComponent<TextMeshProUGUI>().font = this.koreanFont;
				return;
			}
		}
		else if (a.GetComponent<TextMeshProUGUI>().font != this.normalFont)
		{
			a.GetComponent<TextMeshProUGUI>().font = this.normalFont;
		}
	}

	// Token: 0x06001E3F RID: 7743 RVA: 0x000F8CC8 File Offset: 0x000F6EC8
	public string igg(string a, GameObject b = null)
	{
		if (a == a.nik())
		{
			return a.nil();
		}
		this.dgy();
		if (b != null)
		{
			this.dhb(b);
		}
		kn kn = null;
		if (!this.kok.TryGetValue(a, out kn))
		{
			return a;
		}
		string text = a.nim();
		try
		{
			switch (this.language)
			{
			case fk.English:
				text = kn.lyj;
				break;
			case fk.Chinese_simplified:
				text = kn.lyh;
				break;
			case fk.Chinese_traditional:
				text = kn.lyi;
				break;
			case fk.Japanese:
				text = kn.lyk;
				break;
			case fk.Russian:
				text = kn.lyl;
				break;
			case fk.Spanish:
				text = kn.lym;
				break;
			case fk.Portuguese:
				text = kn.lyn;
				break;
			case fk.German:
				text = kn.lyo;
				break;
			case fk.French:
				text = kn.lyp;
				break;
			case fk.Polish:
				text = kn.lyq;
				break;
			case fk.Korean:
				text = kn.lyr;
				break;
			case fk.Italian:
				text = kn.lys;
				break;
			default:
				text = a;
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = a;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nin() + ex.Message);
			text = a;
		}
		text = text.Replace(a.nio(), a.nip());
		return text;
	}

	// Token: 0x06001E40 RID: 7744 RVA: 0x000F8E14 File Offset: 0x000F7014
	public string dhf(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.s();
		}
		this.dgz();
		kq kq;
		if (!this.koj.TryGetValue(a, out kq))
		{
			Debug.LogWarning(a.niq() + a + a.nir());
			return a.s();
		}
		string text = a.s();
		switch (this.language)
		{
		case fk.English:
			text = kq.lza;
			break;
		case fk.Chinese_simplified:
			text = kq.lyy;
			break;
		case fk.Chinese_traditional:
			text = kq.lyz;
			break;
		case fk.Japanese:
			text = kq.lzb;
			break;
		default:
			text = kq.lza;
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = kq.lza;
			if (string.IsNullOrEmpty(text))
			{
				text = kq.lyy;
			}
		}
		return text;
	}

	// Token: 0x040008E3 RID: 2275
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public fk language;

	// Token: 0x040008E4 RID: 2276
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<I18N_Text> i18n_texts = new List<I18N_Text>();

	// Token: 0x040008E5 RID: 2277
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<I18N_Image> i18n_images = new List<I18N_Image>();

	// Token: 0x040008E6 RID: 2278
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TMP_FontAsset koreanFont;

	// Token: 0x040008E7 RID: 2279
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TMP_FontAsset normalFont;

	// Token: 0x040008E8 RID: 2280
	private Dictionary<string, kn> koi = new Dictionary<string, kn>();

	// Token: 0x040008E9 RID: 2281
	private Dictionary<string, kq> koj = new Dictionary<string, kq>();

	// Token: 0x040008EA RID: 2282
	private Dictionary<string, kn> kok = new Dictionary<string, kn>();

	// Token: 0x040008EB RID: 2283
	private bool kol;

	// Token: 0x040008EC RID: 2284
	private bool kom;
}
