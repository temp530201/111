using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000179 RID: 377
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class fm
{
	// Token: 0x06001E61 RID: 7777 RVA: 0x000F981C File Offset: 0x000F7A1C
	public static I18N_Image mxp(this Image a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nku());
			return null;
		}
		I18N_Image i18N_Image = a.gameObject.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.gameObject.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E62 RID: 7778 RVA: 0x000F9870 File Offset: 0x000F7A70
	public static I18N_Image dhs(this SpriteRenderer a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nkv());
			return null;
		}
		I18N_Image i18N_Image = a.gameObject.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.gameObject.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E63 RID: 7779 RVA: 0x000F98C4 File Offset: 0x000F7AC4
	public static I18N_Image dht(this RawImage a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nkw());
			return null;
		}
		I18N_Image i18N_Image = a.gameObject.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.gameObject.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E64 RID: 7780 RVA: 0x000F9918 File Offset: 0x000F7B18
	public static I18N_Image dhu(this GameObject a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nkx());
			return null;
		}
		global::UnityEngine.Object component = a.GetComponent<Image>();
		SpriteRenderer component2 = a.GetComponent<SpriteRenderer>();
		RawImage component3 = a.GetComponent<RawImage>();
		if (component == null && component2 == null && component3 == null)
		{
			Debug.LogWarning(a.nky() + a.name + a.nkz());
		}
		I18N_Image i18N_Image = a.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E65 RID: 7781 RVA: 0x000F99A8 File Offset: 0x000F7BA8
	public static I18N_Image lqu(this GameObject a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nla());
			return null;
		}
		global::UnityEngine.Object component = a.GetComponent<Image>();
		SpriteRenderer component2 = a.GetComponent<SpriteRenderer>();
		RawImage component3 = a.GetComponent<RawImage>();
		if (component == null && component2 == null && component3 == null)
		{
			Debug.LogWarning(a.nlb() + a.name + a.nlc());
		}
		I18N_Image i18N_Image = a.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E66 RID: 7782 RVA: 0x000F9A38 File Offset: 0x000F7C38
	public static I18N_Image kic(this GameObject a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nld());
			return null;
		}
		global::UnityEngine.Object component = a.GetComponent<Image>();
		SpriteRenderer component2 = a.GetComponent<SpriteRenderer>();
		RawImage component3 = a.GetComponent<RawImage>();
		if (component == null && component2 == null && component3 == null)
		{
			Debug.LogWarning(a.nle() + a.name + a.nlf());
		}
		I18N_Image i18N_Image = a.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E67 RID: 7783 RVA: 0x000F9AC8 File Offset: 0x000F7CC8
	public static I18N_Image drb(this GameObject a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nlg());
			return null;
		}
		global::UnityEngine.Object component = a.GetComponent<Image>();
		SpriteRenderer component2 = a.GetComponent<SpriteRenderer>();
		RawImage component3 = a.GetComponent<RawImage>();
		if (component == null && component2 == null && component3 == null)
		{
			Debug.LogWarning(a.nlh() + a.name + a.nli());
		}
		I18N_Image i18N_Image = a.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E68 RID: 7784 RVA: 0x000F9B58 File Offset: 0x000F7D58
	public static I18N_Image iuz(this Image a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nlj());
			return null;
		}
		I18N_Image i18N_Image = a.gameObject.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.gameObject.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E69 RID: 7785 RVA: 0x000F9BAC File Offset: 0x000F7DAC
	public static I18N_Image cte(this RawImage a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nlk());
			return null;
		}
		I18N_Image i18N_Image = a.gameObject.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.gameObject.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E6A RID: 7786 RVA: 0x000F9C00 File Offset: 0x000F7E00
	public static I18N_Image exm(this Image a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nll());
			return null;
		}
		I18N_Image i18N_Image = a.gameObject.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.gameObject.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}

	// Token: 0x06001E6B RID: 7787 RVA: 0x000F9C54 File Offset: 0x000F7E54
	public static I18N_Image dhr(this Image a, string b)
	{
		if (a == null)
		{
			Debug.LogError(a.nlm());
			return null;
		}
		I18N_Image i18N_Image = a.gameObject.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.gameObject.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		i18N_Image.dhq();
		return i18N_Image;
	}
}
