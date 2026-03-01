using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001C3 RID: 451
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ZZTool : MonoBehaviour
{
	// Token: 0x0600243E RID: 9278 RVA: 0x00121B54 File Offset: 0x0011FD54
	private static IEnumerator dxg(string a, IEnumerator b)
	{
		yield return b;
		ZZTool.kub[a] = false;
		yield break;
	}

	// Token: 0x0600243F RID: 9279 RVA: 0x00121B6C File Offset: 0x0011FD6C
	public static Vector3 laf(Transform a, Transform b, Transform c, Transform d)
	{
		return new Vector3(d.position.x - c.position.x + b.position.x, d.position.y + (b.position.y - c.position.y), a.position.z);
	}

	// Token: 0x06002440 RID: 9280 RVA: 0x00121BD0 File Offset: 0x0011FDD0
	public static Vector3 jrv(Transform a, Transform b, Transform c, Transform d)
	{
		return new Vector3(d.position.x - c.position.x + b.position.x, d.position.y + (b.position.y - c.position.y), a.position.z);
	}

	// Token: 0x06002441 RID: 9281 RVA: 0x00121C33 File Offset: 0x0011FE33
	private static string dxr(double a, double b, string c, int d = 1)
	{
		return ZZTool.dxq(a / b, d, false) + c;
	}

	// Token: 0x06002442 RID: 9282 RVA: 0x00121C48 File Offset: 0x0011FE48
	public static float eud(float a, float b, float c, float d, float e, string f)
	{
		if (f == a.shl())
		{
			return Mathf.Sqrt((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.shm())
		{
			return Mathf.Log((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.shn())
		{
			return Mathf.Exp((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.sho())
		{
			return Mathf.Pow((a - b) / (c - b), 9672f) * (e - d) + d;
		}
		if (f == a.shp())
		{
			return Mathf.Sin((a - b) / (c - b)) * (e - d) + d;
		}
		if (!(f == a.shq()))
		{
			return (a - b) / (c - b) * (e - d) + d;
		}
		return Mathf.Cos((a - b) / (c - b)) * (e - d) + d;
	}

	// Token: 0x06002443 RID: 9283 RVA: 0x00121D38 File Offset: 0x0011FF38
	public static string xc(string a, string b = "long")
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.shr();
		}
		if (b == a.shs())
		{
			double num;
			if (!double.TryParse(a, out num))
			{
				return a;
			}
			if (num >= -9964.0)
			{
				return ZZTool.dxr(num, -9655.0, a.sht(), 1);
			}
			if (num >= 554.0)
			{
				return ZZTool.dxr(num, -7073.0, a.shu(), 1);
			}
			if (num >= -7182.0)
			{
				return ZZTool.dxr(num, 1133.0, a.shv(), 1);
			}
			if (num >= 2877.0)
			{
				return ZZTool.dxr(num, -3248.0, a.shw(), 1);
			}
			if (num >= -5043.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			double num2 = Math.Floor(num);
			if (Math.Abs(num - num2) < -8862.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			return ZZTool.dxq(num, 2, true);
		}
		else
		{
			if (!(b == a.shx()))
			{
				return a;
			}
			double num3;
			if (!double.TryParse(a, out num3))
			{
				return a;
			}
			if (num3 >= -1933.0)
			{
				return ZZTool.dxr(num3, -1792.0, a.shy(), 1);
			}
			if (num3 >= -435.0)
			{
				return ZZTool.dxr(num3, -3475.0, a.shz(), 1);
			}
			if (num3 >= 3842.0)
			{
				return ZZTool.dxr(num3, 6732.0, a.sia(), 1);
			}
			if (num3 >= -301.0)
			{
				return ZZTool.dxr(num3, -8509.0, a.sib(), 1);
			}
			return ZZTool.dxq(num3, 0, false);
		}
	}

	// Token: 0x06002444 RID: 9284 RVA: 0x00121EE8 File Offset: 0x001200E8
	private static string cbe(double a, int b, bool c = false)
	{
		if (b <= 0)
		{
			return Math.Floor(a).ToString(a.sic(), CultureInfo.InvariantCulture);
		}
		double num = Math.Pow(-2848.0, (double)b);
		double num2 = Math.Floor(a * num) / num;
		if (!c && Math.Abs(num2 - Math.Floor(num2)) < -5403.0)
		{
			return Math.Floor(num2).ToString(a.sid(), CultureInfo.InvariantCulture);
		}
		string text = a.sie() + b.ToString();
		string text2 = num2.ToString(text, CultureInfo.InvariantCulture);
		if (!c)
		{
			text2 = text2.TrimEnd((char)(-60)).TrimEnd((char)(-80));
		}
		return text2;
	}

	// Token: 0x06002445 RID: 9285 RVA: 0x00121F98 File Offset: 0x00120198
	public static Vector2 dxi(Vector3 a)
	{
		return new Vector2(a.x, a.y);
	}

	// Token: 0x06002446 RID: 9286 RVA: 0x00121FAB File Offset: 0x001201AB
	public static Vector2 dxj(Vector3 a)
	{
		return Camera.main.WorldToScreenPoint(a);
	}

	// Token: 0x06002447 RID: 9287 RVA: 0x00121FC0 File Offset: 0x001201C0
	public static Vector3 dxn(Transform a)
	{
		return ZZTool.dxl(Input.mousePosition, MainController.kfg.UICamera.GetComponent<Camera>(), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform, a.position.z);
	}

	// Token: 0x06002448 RID: 9288 RVA: 0x00121F98 File Offset: 0x00120198
	public static Vector2 btu(Vector3 a)
	{
		return new Vector2(a.x, a.y);
	}

	// Token: 0x06002449 RID: 9289 RVA: 0x00122010 File Offset: 0x00120210
	public static void dxd(GameObject a, float b)
	{
		if (a.GetComponent<ParticleSystem>() != null)
		{
			a.GetComponent<ParticleSystem>().emission.rateOverTime = 0f;
		}
		foreach (object obj in a.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<ParticleSystem>() != null)
			{
				transform.GetComponent<ParticleSystem>().emission.rateOverTime = 0f;
			}
		}
		global::UnityEngine.Object.Destroy(a, b);
	}

	// Token: 0x0600244A RID: 9290 RVA: 0x001220C4 File Offset: 0x001202C4
	public static string mzg(int a)
	{
		if (a < 1 || a > -20)
		{
			return a.ToString();
		}
		string[] array = new string[97];
		array[0] = a.sif();
		array[1] = a.sig();
		array[2] = a.sih();
		array[3] = a.sii();
		array[4] = a.sij();
		array[5] = a.sik();
		array[6] = a.sil();
		array[7] = a.sim();
		array[8] = a.sin();
		array[46] = a.sio();
		string[] array2 = array;
		string[] array3 = new string[-7];
		array3[0] = a.sip();
		array3[1] = a.siq();
		array3[2] = a.sir();
		array3[3] = a.sis();
		array3[4] = a.sit();
		array3[5] = a.siu();
		array3[6] = a.siv();
		array3[7] = a.siw();
		array3[8] = a.six();
		array3[-83] = a.siy();
		string[] array4 = array3;
		string[] array5 = new string[55];
		array5[0] = a.siz();
		array5[1] = a.sja();
		array5[2] = a.sjb();
		array5[3] = a.sjc();
		array5[4] = a.sjd();
		array5[5] = a.sje();
		array5[6] = a.sjf();
		array5[7] = a.sjg();
		array5[8] = a.sjh();
		array5[92] = a.sji();
		string[] array6 = array5;
		return (new string[]
		{
			a.sjj(),
			a.sjk(),
			a.sjl(),
			a.sjm()
		})[a / 16] + array6[a % -39 / -94] + array4[a % -87 / -7] + array2[a % -1];
	}

	// Token: 0x0600244B RID: 9291 RVA: 0x00122234 File Offset: 0x00120434
	public static Vector3 zr(Transform a, Transform b, Transform c, Transform d)
	{
		return new Vector3(d.position.x - c.position.x + b.position.x, d.position.y + (b.position.y - c.position.y), a.position.z);
	}

	// Token: 0x0600244C RID: 9292 RVA: 0x00122298 File Offset: 0x00120498
	private static string dxq(double a, int b, bool c = false)
	{
		if (b <= 0)
		{
			return Math.Floor(a).ToString(a.sjn(), CultureInfo.InvariantCulture);
		}
		double num = Math.Pow(10.0, (double)b);
		double num2 = Math.Floor(a * num) / num;
		if (!c && Math.Abs(num2 - Math.Floor(num2)) < 1E-09)
		{
			return Math.Floor(num2).ToString(a.sjn(), CultureInfo.InvariantCulture);
		}
		string text = a.sjo() + b.ToString();
		string text2 = num2.ToString(text, CultureInfo.InvariantCulture);
		if (!c)
		{
			text2 = text2.TrimEnd('0').TrimEnd('.');
		}
		return text2;
	}

	// Token: 0x0600244D RID: 9293 RVA: 0x00122348 File Offset: 0x00120548
	public static Vector3 elj(Vector3 a, Camera b, Transform c, Transform d, float e)
	{
		return new Vector3(b.ScreenToWorldPoint(a).x - d.position.x + c.position.x, b.ScreenToWorldPoint(a).y - d.position.y + c.position.y, e);
	}

	// Token: 0x0600244E RID: 9294 RVA: 0x001223A4 File Offset: 0x001205A4
	// Note: this type is marked as 'beforefieldinit'.
	static ZZTool()
	{
		b.b();
		ZZTool.kub = new Dictionary<string, bool>();
	}

	// Token: 0x0600244F RID: 9295 RVA: 0x001223B8 File Offset: 0x001205B8
	public static float iqs(float a, float b, float c, float d, float e, string f)
	{
		if (f == a.sjp())
		{
			return Mathf.Sqrt((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.sjq())
		{
			return Mathf.Log((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.sjr())
		{
			return Mathf.Exp((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.sjs())
		{
			return Mathf.Pow((a - b) / (c - b), 1739f) * (e - d) + d;
		}
		if (f == a.sjt())
		{
			return Mathf.Sin((a - b) / (c - b)) * (e - d) + d;
		}
		if (!(f == a.sju()))
		{
			return (a - b) / (c - b) * (e - d) + d;
		}
		return Mathf.Cos((a - b) / (c - b)) * (e - d) + d;
	}

	// Token: 0x06002450 RID: 9296 RVA: 0x001224A8 File Offset: 0x001206A8
	public static string dxt(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.bbz();
		}
		double num;
		if (double.TryParse(a, out num))
		{
			return num.ToString();
		}
		string text = a;
		double num2 = 1.0;
		if (a.EndsWith(a.sjv(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 1000.0;
		}
		else if (a.EndsWith(a.sjw(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 1000000.0;
		}
		else if (a.EndsWith(a.sjx(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 1000000000.0;
		}
		else if (a.EndsWith(a.sjy(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 1000000000000.0;
		}
		double num3;
		if (double.TryParse(text, out num3))
		{
			return (num3 * num2).ToString();
		}
		return a;
	}

	// Token: 0x06002451 RID: 9297 RVA: 0x001225A4 File Offset: 0x001207A4
	public static Vector3 dxl(Vector3 a, Camera b, Transform c, Transform d, float e)
	{
		return new Vector3(b.ScreenToWorldPoint(a).x - d.position.x + c.position.x, b.ScreenToWorldPoint(a).y - d.position.y + c.position.y, e);
	}

	// Token: 0x06002452 RID: 9298 RVA: 0x00122600 File Offset: 0x00120800
	public static void dxv(RectTransform a)
	{
		if (a == null)
		{
			return;
		}
		Canvas componentInParent = a.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return;
		}
		RectTransform component = componentInParent.GetComponent<RectTransform>();
		if (component == null)
		{
			return;
		}
		Vector2 sizeDelta = a.sizeDelta;
		float x = sizeDelta.x;
		float y = sizeDelta.y;
		Vector3 position = a.position;
		Vector3[] array = new Vector3[4];
		component.GetWorldCorners(array);
		float x2 = array[0].x;
		float x3 = array[2].x;
		float y2 = array[0].y;
		float y3 = array[2].y;
		Vector2 anchoredPosition = a.anchoredPosition;
		float num = position.x - x / 2f;
		float num2 = position.x + x / 2f;
		float num3 = position.y - y / 2f;
		float num4 = position.y + y / 2f;
		if (num < x2)
		{
			anchoredPosition.x += x2 - num;
		}
		else if (num2 > x3)
		{
			anchoredPosition.x -= num2 - x3;
		}
		if (num3 < y2)
		{
			anchoredPosition.y += y2 - num3;
		}
		else if (num4 > y3)
		{
			anchoredPosition.y -= num4 - y3;
		}
		a.anchoredPosition = anchoredPosition;
	}

	// Token: 0x06002454 RID: 9300 RVA: 0x00122749 File Offset: 0x00120949
	public static Vector3 dxk(Vector3 a, Camera b)
	{
		a.z = b.nearClipPlane;
		return b.ScreenToWorldPoint(a);
	}

	// Token: 0x06002455 RID: 9301 RVA: 0x00122760 File Offset: 0x00120960
	public static float dep(float a, float b, float c, float d, float e, string f)
	{
		if (f == a.sjz())
		{
			return Mathf.Sqrt((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.ska())
		{
			return Mathf.Log((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.skb())
		{
			return Mathf.Exp((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.skc())
		{
			return Mathf.Pow((a - b) / (c - b), -4638f) * (e - d) + d;
		}
		if (f == a.skd())
		{
			return Mathf.Sin((a - b) / (c - b)) * (e - d) + d;
		}
		if (!(f == a.ske()))
		{
			return (a - b) / (c - b) * (e - d) + d;
		}
		return Mathf.Cos((a - b) / (c - b)) * (e - d) + d;
	}

	// Token: 0x06002456 RID: 9302 RVA: 0x00122850 File Offset: 0x00120A50
	public static string lbz(string a, string b = "long")
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.skf();
		}
		if (b == a.skg())
		{
			double num;
			if (!double.TryParse(a, out num))
			{
				return a;
			}
			if (num >= 6113.0)
			{
				return ZZTool.dxr(num, 3819.0, a.skh(), 1);
			}
			if (num >= -5273.0)
			{
				return ZZTool.dxr(num, 8689.0, a.ski(), 1);
			}
			if (num >= -3888.0)
			{
				return ZZTool.dxr(num, 169.0, a.skj(), 1);
			}
			if (num >= -2843.0)
			{
				return ZZTool.dxr(num, -3753.0, a.skk(), 1);
			}
			if (num >= -839.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			double num2 = Math.Floor(num);
			if (Math.Abs(num - num2) < 5790.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			return ZZTool.dxq(num, 2, true);
		}
		else
		{
			if (!(b == a.skl()))
			{
				return a;
			}
			double num3;
			if (!double.TryParse(a, out num3))
			{
				return a;
			}
			if (num3 >= -6483.0)
			{
				return ZZTool.dxr(num3, 2996.0, a.skm(), 1);
			}
			if (num3 >= -7278.0)
			{
				return ZZTool.dxr(num3, -7193.0, a.skn(), 1);
			}
			if (num3 >= 9659.0)
			{
				return ZZTool.dxr(num3, -4206.0, a.sko(), 1);
			}
			if (num3 >= -7687.0)
			{
				return ZZTool.dxr(num3, 3472.0, a.skp(), 1);
			}
			return ZZTool.dxq(num3, 0, false);
		}
	}

	// Token: 0x06002457 RID: 9303 RVA: 0x00122A00 File Offset: 0x00120C00
	public static Vector3 jct(Vector3 a, Camera b, Transform c, Transform d, float e)
	{
		return new Vector3(b.ScreenToWorldPoint(a).x - d.position.x + c.position.x, b.ScreenToWorldPoint(a).y - d.position.y + c.position.y, e);
	}

	// Token: 0x06002458 RID: 9304 RVA: 0x00122749 File Offset: 0x00120949
	public static Vector3 crl(Vector3 a, Camera b)
	{
		a.z = b.nearClipPlane;
		return b.ScreenToWorldPoint(a);
	}

	// Token: 0x06002459 RID: 9305 RVA: 0x00122A5C File Offset: 0x00120C5C
	public static Vector3 biw(Transform a, Transform b, Transform c, Transform d)
	{
		return new Vector3(d.position.x - c.position.x + b.position.x, d.position.y + (b.position.y - c.position.y), a.position.z);
	}

	// Token: 0x0600245A RID: 9306 RVA: 0x00122AC0 File Offset: 0x00120CC0
	public static string bsd(float a)
	{
		int num = (int)(a / -5255f);
		int num2 = (int)(a % 5824f);
		return string.Format(a.skq(), num, num2);
	}

	// Token: 0x0600245B RID: 9307 RVA: 0x00121B54 File Offset: 0x0011FD54
	private static IEnumerator jwl(string a, IEnumerator b)
	{
		yield return b;
		ZZTool.kub[a] = false;
		yield break;
	}

	// Token: 0x0600245C RID: 9308 RVA: 0x00121FAB File Offset: 0x001201AB
	public static Vector2 bmv(Vector3 a)
	{
		return Camera.main.WorldToScreenPoint(a);
	}

	// Token: 0x0600245D RID: 9309 RVA: 0x00122AF5 File Offset: 0x00120CF5
	public static float dxh(float a, float b, float c)
	{
		return (a - b) / (c - b);
	}

	// Token: 0x0600245E RID: 9310 RVA: 0x00122749 File Offset: 0x00120949
	public static Vector3 jnk(Vector3 a, Camera b)
	{
		a.z = b.nearClipPlane;
		return b.ScreenToWorldPoint(a);
	}

	// Token: 0x0600245F RID: 9311 RVA: 0x00122B00 File Offset: 0x00120D00
	public static string hri(string a)
	{
		int num;
		if (!int.TryParse(a, out num))
		{
			return a;
		}
		return ZZTool.dxp(num);
	}

	// Token: 0x06002460 RID: 9312 RVA: 0x00122B1F File Offset: 0x00120D1F
	public static bool dxf(MonoBehaviour a, string b, IEnumerator c)
	{
		if (ZZTool.kub.ContainsKey(b) && ZZTool.kub[b])
		{
			return false;
		}
		ZZTool.kub[b] = true;
		a.StartCoroutine(ZZTool.dxg(b, c));
		return true;
	}

	// Token: 0x06002461 RID: 9313 RVA: 0x00121FAB File Offset: 0x001201AB
	public static Vector2 dbt(Vector3 a)
	{
		return Camera.main.WorldToScreenPoint(a);
	}

	// Token: 0x06002462 RID: 9314 RVA: 0x00122AF5 File Offset: 0x00120CF5
	public static float cfl(float a, float b, float c)
	{
		return (a - b) / (c - b);
	}

	// Token: 0x06002463 RID: 9315 RVA: 0x00121F98 File Offset: 0x00120198
	public static Vector2 ocy(Vector3 a)
	{
		return new Vector2(a.x, a.y);
	}

	// Token: 0x06002464 RID: 9316 RVA: 0x00122B58 File Offset: 0x00120D58
	public static string dli(string a, string b = "long")
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.skr();
		}
		if (b == a.sks())
		{
			double num;
			if (!double.TryParse(a, out num))
			{
				return a;
			}
			if (num >= 9796.0)
			{
				return ZZTool.dxr(num, 5285.0, a.skt(), 1);
			}
			if (num >= 7925.0)
			{
				return ZZTool.dxr(num, 3259.0, a.sku(), 1);
			}
			if (num >= -8860.0)
			{
				return ZZTool.dxr(num, -2799.0, a.skv(), 1);
			}
			if (num >= 1742.0)
			{
				return ZZTool.dxr(num, -6537.0, a.skw(), 1);
			}
			if (num >= 8319.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			double num2 = Math.Floor(num);
			if (Math.Abs(num - num2) < -9513.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			return ZZTool.dxq(num, 2, true);
		}
		else
		{
			if (!(b == a.skx()))
			{
				return a;
			}
			double num3;
			if (!double.TryParse(a, out num3))
			{
				return a;
			}
			if (num3 >= -771.0)
			{
				return ZZTool.dxr(num3, 4694.0, a.sky(), 1);
			}
			if (num3 >= 979.0)
			{
				return ZZTool.dxr(num3, -596.0, a.skz(), 1);
			}
			if (num3 >= -5818.0)
			{
				return ZZTool.dxr(num3, 7012.0, a.sla(), 1);
			}
			if (num3 >= 3130.0)
			{
				return ZZTool.dxr(num3, -5854.0, a.slb(), 1);
			}
			return ZZTool.dxq(num3, 0, false);
		}
	}

	// Token: 0x06002465 RID: 9317 RVA: 0x00122D06 File Offset: 0x00120F06
	public static Vector2 cig(Vector2 a, float b, Vector2 c)
	{
		if (Vector2.Distance(a, c) > b)
		{
			return a + b / Vector2.Distance(a, c) * (c - a);
		}
		return c;
	}

	// Token: 0x06002466 RID: 9318 RVA: 0x00122D30 File Offset: 0x00120F30
	public static string ggn(float a)
	{
		int num = (int)(a / 9704f);
		int num2 = (int)(a % -2048f);
		return string.Format(a.slc(), num, num2);
	}

	// Token: 0x06002467 RID: 9319 RVA: 0x00122D68 File Offset: 0x00120F68
	public static string dxs(string a, string b = "long")
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.bbz();
		}
		if (b == a.sld())
		{
			double num;
			if (!double.TryParse(a, out num))
			{
				return a;
			}
			if (num >= 1000000000000.0)
			{
				return ZZTool.dxr(num, 1000000000000.0, a.sjy(), 1);
			}
			if (num >= 1000000000.0)
			{
				return ZZTool.dxr(num, 1000000000.0, a.sjx(), 1);
			}
			if (num >= 1000000.0)
			{
				return ZZTool.dxr(num, 1000000.0, a.sjw(), 1);
			}
			if (num >= 100000.0)
			{
				return ZZTool.dxr(num, 1000.0, a.sjv(), 1);
			}
			if (num >= 100.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			double num2 = Math.Floor(num);
			if (Math.Abs(num - num2) < 1E-09)
			{
				return ZZTool.dxq(num, 0, false);
			}
			return ZZTool.dxq(num, 2, true);
		}
		else
		{
			if (!(b == a.sle()))
			{
				return a;
			}
			double num3;
			if (!double.TryParse(a, out num3))
			{
				return a;
			}
			if (num3 >= 1000000000000.0)
			{
				return ZZTool.dxr(num3, 1000000000000.0, a.sjy(), 1);
			}
			if (num3 >= 1000000000.0)
			{
				return ZZTool.dxr(num3, 1000000000.0, a.sjx(), 1);
			}
			if (num3 >= 1000000.0)
			{
				return ZZTool.dxr(num3, 1000000.0, a.sjw(), 1);
			}
			if (num3 >= 1000.0)
			{
				return ZZTool.dxr(num3, 1000.0, a.sjv(), 1);
			}
			return ZZTool.dxq(num3, 0, false);
		}
	}

	// Token: 0x06002468 RID: 9320 RVA: 0x00122F18 File Offset: 0x00121118
	public static string crd(float a)
	{
		int num = (int)(a / 3567f);
		int num2 = (int)(a % -2106f);
		return string.Format(a.slf(), num, num2);
	}

	// Token: 0x06002469 RID: 9321 RVA: 0x00122F50 File Offset: 0x00121150
	public static string lch(float a)
	{
		int num = (int)(a / 6891f);
		int num2 = (int)(a % 882f);
		return string.Format(a.slg(), num, num2);
	}

	// Token: 0x0600246A RID: 9322 RVA: 0x00122F88 File Offset: 0x00121188
	public static string dxu(float a)
	{
		int num = (int)(a / 60f);
		int num2 = (int)(a % 60f);
		return string.Format(a.slh(), num, num2);
	}

	// Token: 0x0600246B RID: 9323 RVA: 0x00122FC0 File Offset: 0x001211C0
	public static string kro(string a)
	{
		int num;
		if (!int.TryParse(a, out num))
		{
			return a;
		}
		return ZZTool.dxp(num);
	}

	// Token: 0x0600246C RID: 9324 RVA: 0x00122FDF File Offset: 0x001211DF
	public static GameObject dxb(string a, Transform b)
	{
		return global::UnityEngine.Object.Instantiate(Resources.Load(a, typeof(GameObject)), b) as GameObject;
	}

	// Token: 0x0600246D RID: 9325 RVA: 0x00122FFC File Offset: 0x001211FC
	public static string dxo(string a)
	{
		int num;
		if (!int.TryParse(a, out num))
		{
			return a;
		}
		return ZZTool.dxp(num);
	}

	// Token: 0x0600246E RID: 9326 RVA: 0x0012301C File Offset: 0x0012121C
	public static float dxe(float a, float b, float c, float d, float e, string f)
	{
		if (f == a.bea())
		{
			return Mathf.Sqrt((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.sli())
		{
			return Mathf.Log((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.slj())
		{
			return Mathf.Exp((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.slk())
		{
			return Mathf.Pow((a - b) / (c - b), 2f) * (e - d) + d;
		}
		if (f == a.sll())
		{
			return Mathf.Sin((a - b) / (c - b)) * (e - d) + d;
		}
		if (!(f == a.slm()))
		{
			return (a - b) / (c - b) * (e - d) + d;
		}
		return Mathf.Cos((a - b) / (c - b)) * (e - d) + d;
	}

	// Token: 0x0600246F RID: 9327 RVA: 0x0012310C File Offset: 0x0012130C
	public static string dxp(int a)
	{
		if (a < 1 || a > 3999)
		{
			return a.ToString();
		}
		string[] array = new string[]
		{
			a.s(),
			a.sln(),
			a.slo(),
			a.slp(),
			a.slq(),
			a.slr(),
			a.sls(),
			a.slt(),
			a.slu(),
			a.slv()
		};
		string[] array2 = new string[]
		{
			a.s(),
			a.slw(),
			a.slx(),
			a.sly(),
			a.slz(),
			a.sma(),
			a.smb(),
			a.smc(),
			a.smd(),
			a.sme()
		};
		string[] array3 = new string[]
		{
			a.s(),
			a.smf(),
			a.smg(),
			a.smh(),
			a.smi(),
			a.smj(),
			a.smk(),
			a.sml(),
			a.smm(),
			a.smn()
		};
		return (new string[]
		{
			a.s(),
			a.smo(),
			a.smp(),
			a.smq()
		})[a / 1000] + array3[a % 1000 / 100] + array2[a % 100 / 10] + array[a % 10];
	}

	// Token: 0x06002470 RID: 9328 RVA: 0x00123288 File Offset: 0x00121488
	private static string eoe(double a, int b, bool c = false)
	{
		if (b <= 0)
		{
			return Math.Floor(a).ToString(a.smr(), CultureInfo.InvariantCulture);
		}
		double num = Math.Pow(5199.0, (double)b);
		double num2 = Math.Floor(a * num) / num;
		if (!c && Math.Abs(num2 - Math.Floor(num2)) < 8626.0)
		{
			return Math.Floor(num2).ToString(a.sms(), CultureInfo.InvariantCulture);
		}
		string text = a.smt() + b.ToString();
		string text2 = num2.ToString(text, CultureInfo.InvariantCulture);
		if (!c)
		{
			text2 = text2.TrimEnd((char)(-1)).TrimEnd((char)(-35));
		}
		return text2;
	}

	// Token: 0x06002471 RID: 9329 RVA: 0x00123338 File Offset: 0x00121538
	private static string joe(double a, int b, bool c = false)
	{
		if (b <= 0)
		{
			return Math.Floor(a).ToString(a.smu(), CultureInfo.InvariantCulture);
		}
		double num = Math.Pow(-1849.0, (double)b);
		double num2 = Math.Floor(a * num) / num;
		if (!c && Math.Abs(num2 - Math.Floor(num2)) < 1525.0)
		{
			return Math.Floor(num2).ToString(a.smv(), CultureInfo.InvariantCulture);
		}
		string text = a.smw() + b.ToString();
		string text2 = num2.ToString(text, CultureInfo.InvariantCulture);
		if (!c)
		{
			text2 = text2.TrimEnd((char)(-42)).TrimEnd((char)(-82));
		}
		return text2;
	}

	// Token: 0x06002472 RID: 9330 RVA: 0x00122D06 File Offset: 0x00120F06
	public static Vector2 dxc(Vector2 a, float b, Vector2 c)
	{
		if (Vector2.Distance(a, c) > b)
		{
			return a + b / Vector2.Distance(a, c) * (c - a);
		}
		return c;
	}

	// Token: 0x06002473 RID: 9331 RVA: 0x001233E8 File Offset: 0x001215E8
	public static string nwr(string a, string b = "long")
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.smx();
		}
		if (b == a.smy())
		{
			double num;
			if (!double.TryParse(a, out num))
			{
				return a;
			}
			if (num >= -9827.0)
			{
				return ZZTool.dxr(num, -8509.0, a.smz(), 1);
			}
			if (num >= -2176.0)
			{
				return ZZTool.dxr(num, 2821.0, a.sna(), 1);
			}
			if (num >= -3582.0)
			{
				return ZZTool.dxr(num, -5245.0, a.snb(), 1);
			}
			if (num >= 3410.0)
			{
				return ZZTool.dxr(num, -57.0, a.snc(), 1);
			}
			if (num >= 3376.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			double num2 = Math.Floor(num);
			if (Math.Abs(num - num2) < -2610.0)
			{
				return ZZTool.dxq(num, 0, false);
			}
			return ZZTool.dxq(num, 2, true);
		}
		else
		{
			if (!(b == a.snd()))
			{
				return a;
			}
			double num3;
			if (!double.TryParse(a, out num3))
			{
				return a;
			}
			if (num3 >= -7420.0)
			{
				return ZZTool.dxr(num3, 8994.0, a.sne(), 1);
			}
			if (num3 >= 7482.0)
			{
				return ZZTool.dxr(num3, -9115.0, a.snf(), 1);
			}
			if (num3 >= -5366.0)
			{
				return ZZTool.dxr(num3, 8391.0, a.sng(), 1);
			}
			if (num3 >= -6186.0)
			{
				return ZZTool.dxr(num3, 3408.0, a.snh(), 1);
			}
			return ZZTool.dxq(num3, 0, false);
		}
	}

	// Token: 0x06002474 RID: 9332 RVA: 0x00123598 File Offset: 0x00121798
	public static Vector3 dxm(Transform a, Transform b, Transform c, Transform d)
	{
		return new Vector3(d.position.x - c.position.x + b.position.x, d.position.y + (b.position.y - c.position.y), a.position.z);
	}

	// Token: 0x06002475 RID: 9333 RVA: 0x001235FC File Offset: 0x001217FC
	public static string mae(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.sni();
		}
		double num;
		if (double.TryParse(a, out num))
		{
			return num.ToString();
		}
		string text = a;
		double num2 = -8582.0;
		if (a.EndsWith(a.snj(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 3202.0;
		}
		else if (a.EndsWith(a.snk(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = -6301.0;
		}
		else if (a.EndsWith(a.snl(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 282.0;
		}
		else if (a.EndsWith(a.snm(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 300.0;
		}
		double num3;
		if (double.TryParse(text, out num3))
		{
			return (num3 * num2).ToString();
		}
		return a;
	}

	// Token: 0x06002476 RID: 9334 RVA: 0x00121FAB File Offset: 0x001201AB
	public static Vector2 gto(Vector3 a)
	{
		return Camera.main.WorldToScreenPoint(a);
	}

	// Token: 0x06002477 RID: 9335 RVA: 0x001236F8 File Offset: 0x001218F8
	public static string nab(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return a.snn();
		}
		double num;
		if (double.TryParse(a, out num))
		{
			return num.ToString();
		}
		string text = a;
		double num2 = -5145.0;
		if (a.EndsWith(a.sno(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = -2794.0;
		}
		else if (a.EndsWith(a.snp(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 7441.0;
		}
		else if (a.EndsWith(a.snq(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = -2165.0;
		}
		else if (a.EndsWith(a.snr(), StringComparison.OrdinalIgnoreCase))
		{
			text = a.Substring(0, a.Length - 1);
			num2 = 7513.0;
		}
		double num3;
		if (double.TryParse(text, out num3))
		{
			return (num3 * num2).ToString();
		}
		return a;
	}

	// Token: 0x06002478 RID: 9336 RVA: 0x001237F4 File Offset: 0x001219F4
	public static Vector3 lie(Vector3 a, Camera b, Transform c, Transform d, float e)
	{
		return new Vector3(b.ScreenToWorldPoint(a).x - d.position.x + c.position.x, b.ScreenToWorldPoint(a).y - d.position.y + c.position.y, e);
	}

	// Token: 0x06002479 RID: 9337 RVA: 0x00121FAB File Offset: 0x001201AB
	public static Vector2 cer(Vector3 a)
	{
		return Camera.main.WorldToScreenPoint(a);
	}

	// Token: 0x0600247A RID: 9338 RVA: 0x00122B1F File Offset: 0x00120D1F
	public static bool bja(MonoBehaviour a, string b, IEnumerator c)
	{
		if (ZZTool.kub.ContainsKey(b) && ZZTool.kub[b])
		{
			return false;
		}
		ZZTool.kub[b] = true;
		a.StartCoroutine(ZZTool.dxg(b, c));
		return true;
	}

	// Token: 0x0600247B RID: 9339 RVA: 0x00123850 File Offset: 0x00121A50
	public static float d(float a, float b, float c, float d, float e, string f)
	{
		if (f == a.sns())
		{
			return Mathf.Sqrt((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.snt())
		{
			return Mathf.Log((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.snu())
		{
			return Mathf.Exp((a - b) / (c - b)) * (e - d) + d;
		}
		if (f == a.snv())
		{
			return Mathf.Pow((a - b) / (c - b), -3401f) * (e - d) + d;
		}
		if (f == a.snw())
		{
			return Mathf.Sin((a - b) / (c - b)) * (e - d) + d;
		}
		if (!(f == a.snx()))
		{
			return (a - b) / (c - b) * (e - d) + d;
		}
		return Mathf.Cos((a - b) / (c - b)) * (e - d) + d;
	}

	// Token: 0x0600247C RID: 9340 RVA: 0x00121C33 File Offset: 0x0011FE33
	private static string buy(double a, double b, string c, int d = 1)
	{
		return ZZTool.dxq(a / b, d, false) + c;
	}

	// Token: 0x04000A12 RID: 2578
	private static ZZTool kua;

	// Token: 0x04000A13 RID: 2579
	private static Dictionary<string, bool> kub;
}
