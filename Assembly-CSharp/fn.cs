using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200017A RID: 378
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class fn
{
	// Token: 0x06001E6C RID: 7788 RVA: 0x000F9CA5 File Offset: 0x000F7EA5
	public static List<string> kij()
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nln());
			return new List<string>();
		}
		return new List<string>(kr.giz().Keys);
	}

	// Token: 0x06001E6D RID: 7789 RVA: 0x000F9CD0 File Offset: 0x000F7ED0
	public static I18N_Image dhv(GameObject a, string b)
	{
		I18N_Image i18N_Image = a.GetComponent<I18N_Image>();
		if (i18N_Image == null)
		{
			i18N_Image = a.AddComponent<I18N_Image>();
		}
		i18N_Image.imageId = b;
		return i18N_Image;
	}

	// Token: 0x06001E6E RID: 7790 RVA: 0x000F9CFC File Offset: 0x000F7EFC
	public static List<string> dhz()
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nlo());
			return new List<string>();
		}
		return new List<string>(kr.giz().Keys);
	}

	// Token: 0x06001E6F RID: 7791 RVA: 0x000F9D24 File Offset: 0x000F7F24
	public static bool dhy(string a)
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nlo());
			return false;
		}
		return kr.gja(a);
	}

	// Token: 0x06001E70 RID: 7792 RVA: 0x000F9D40 File Offset: 0x000F7F40
	public static GameObject dhw(Transform a, string b, Vector4 c)
	{
		GameObject gameObject = new GameObject(a.nlp() + b);
		gameObject.transform.SetParent(a, false);
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.anchoredPosition = new Vector2(c.x, c.y);
		rectTransform.sizeDelta = new Vector2(c.z, c.w);
		gameObject.AddComponent<CanvasRenderer>();
		gameObject.AddComponent<Image>();
		fn.dhv(gameObject, b);
		return gameObject;
	}

	// Token: 0x06001E71 RID: 7793 RVA: 0x000F9DB4 File Offset: 0x000F7FB4
	public static void cxk()
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogWarning(a.nlq());
			return;
		}
		foreach (I18N_Image i18N_Image in MainController.kfg.i18N_Controller.i18n_images)
		{
			if (i18N_Image != null)
			{
				i18N_Image.dhq();
			}
		}
	}

	// Token: 0x06001E72 RID: 7794 RVA: 0x000F9E44 File Offset: 0x000F8044
	public static List<string> hf()
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nlr());
			return new List<string>();
		}
		return new List<string>(kr.giz().Keys);
	}

	// Token: 0x06001E73 RID: 7795 RVA: 0x000F9E6C File Offset: 0x000F806C
	public static void dhx()
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogWarning(a.nls());
			return;
		}
		foreach (I18N_Image i18N_Image in MainController.kfg.i18N_Controller.i18n_images)
		{
			if (i18N_Image != null)
			{
				i18N_Image.dhq();
			}
		}
	}

	// Token: 0x06001E74 RID: 7796 RVA: 0x000F9EFC File Offset: 0x000F80FC
	public static GameObject kja(Transform a, string b, Vector4 c)
	{
		GameObject gameObject = new GameObject(a.nlt() + b);
		gameObject.transform.SetParent(a, false);
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.anchoredPosition = new Vector2(c.x, c.y);
		rectTransform.sizeDelta = new Vector2(c.z, c.w);
		gameObject.AddComponent<CanvasRenderer>();
		gameObject.AddComponent<Image>();
		fn.dhv(gameObject, b);
		return gameObject;
	}

	// Token: 0x06001E75 RID: 7797 RVA: 0x000F9F6F File Offset: 0x000F816F
	public static bool mve(string a)
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nlu());
			return false;
		}
		return kr.gja(a);
	}

	// Token: 0x06001E76 RID: 7798 RVA: 0x000F9F8C File Offset: 0x000F818C
	public static GameObject elm(Transform a, string b, Vector4 c)
	{
		GameObject gameObject = new GameObject(a.nlv() + b);
		gameObject.transform.SetParent(a, false);
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.anchoredPosition = new Vector2(c.x, c.y);
		rectTransform.sizeDelta = new Vector2(c.z, c.w);
		gameObject.AddComponent<CanvasRenderer>();
		gameObject.AddComponent<Image>();
		fn.dhv(gameObject, b);
		return gameObject;
	}

	// Token: 0x06001E77 RID: 7799 RVA: 0x000FA000 File Offset: 0x000F8200
	public static Sprite llb(string a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogWarning(a.nlw());
			return null;
		}
		string text = MainController.kfg.i18N_Controller.dhf(a);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.nlx() + a + a.nly());
			return null;
		}
		return Resources.Load<Sprite>(text);
	}

	// Token: 0x06001E78 RID: 7800 RVA: 0x000FA06E File Offset: 0x000F826E
	public static List<string> nde()
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nlz());
			return new List<string>();
		}
		return new List<string>(kr.giz().Keys);
	}

	// Token: 0x06001E79 RID: 7801 RVA: 0x000FA098 File Offset: 0x000F8298
	public static GameObject otu(Transform a, string b, Vector4 c)
	{
		GameObject gameObject = new GameObject(a.nma() + b);
		gameObject.transform.SetParent(a, false);
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.anchoredPosition = new Vector2(c.x, c.y);
		rectTransform.sizeDelta = new Vector2(c.z, c.w);
		gameObject.AddComponent<CanvasRenderer>();
		gameObject.AddComponent<Image>();
		fn.dhv(gameObject, b);
		return gameObject;
	}

	// Token: 0x06001E7A RID: 7802 RVA: 0x000FA10C File Offset: 0x000F830C
	public static Sprite ipn(string a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogWarning(a.nmb());
			return null;
		}
		string text = MainController.kfg.i18N_Controller.dhf(a);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.nmc() + a + a.nmd());
			return null;
		}
		return Resources.Load<Sprite>(text);
	}

	// Token: 0x06001E7B RID: 7803 RVA: 0x000FA17C File Offset: 0x000F837C
	public static Sprite dia(string a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogWarning(a.nls());
			return null;
		}
		string text = MainController.kfg.i18N_Controller.dhf(a);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.dmh() + a + a.nko());
			return null;
		}
		return Resources.Load<Sprite>(text);
	}

	// Token: 0x06001E7C RID: 7804 RVA: 0x000FA1EC File Offset: 0x000F83EC
	public static GameObject bfr(Transform a, string b, Vector4 c)
	{
		GameObject gameObject = new GameObject(a.nme() + b);
		gameObject.transform.SetParent(a, false);
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.anchoredPosition = new Vector2(c.x, c.y);
		rectTransform.sizeDelta = new Vector2(c.z, c.w);
		gameObject.AddComponent<CanvasRenderer>();
		gameObject.AddComponent<Image>();
		fn.dhv(gameObject, b);
		return gameObject;
	}

	// Token: 0x06001E7D RID: 7805 RVA: 0x000FA260 File Offset: 0x000F8460
	public static Texture2D dib(string a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogWarning(a.nls());
			return null;
		}
		string text = MainController.kfg.i18N_Controller.dhf(a);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.dmh() + a + a.nko());
			return null;
		}
		return Resources.Load<Texture2D>(text);
	}

	// Token: 0x06001E7E RID: 7806 RVA: 0x000FA2CE File Offset: 0x000F84CE
	public static bool ntz(string a)
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nmf());
			return false;
		}
		return kr.gja(a);
	}

	// Token: 0x06001E7F RID: 7807 RVA: 0x000FA2E9 File Offset: 0x000F84E9
	public static bool lyk(string a)
	{
		if (kr.obg == 0)
		{
			Debug.LogWarning(a.nmg());
			return false;
		}
		return kr.gja(a);
	}

	// Token: 0x06001E80 RID: 7808 RVA: 0x000FA304 File Offset: 0x000F8504
	public static Sprite grv(string a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogWarning(a.nmh());
			return null;
		}
		string text = MainController.kfg.i18N_Controller.dhf(a);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.nmi() + a + a.nmj());
			return null;
		}
		return Resources.Load<Sprite>(text);
	}
}
