using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001BB RID: 443
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class gk
{
	// Token: 0x060023EB RID: 9195 RVA: 0x0011FD70 File Offset: 0x0011DF70
	public static GameObject bbu(string a)
	{
		GameObject gameObject;
		if (gk.kto.TryGetValue(a, out gameObject))
		{
			return gameObject;
		}
		return null;
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x0011FD90 File Offset: 0x0011DF90
	public static GameObject dwg(Camera a, string b)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(0f, 0f, -15f);
		Ray ray = new Ray(vector, vector + new Vector3(0f, 0f, 99999f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length != 0)
		{
			foreach (RaycastHit raycastHit in array)
			{
				if (raycastHit.collider.tag == b)
				{
					return raycastHit.collider.gameObject;
				}
			}
			return null;
		}
		return null;
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x0011FE60 File Offset: 0x0011E060
	public static GameObject dwf(Camera a)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(0f, 0f, -15f);
		Ray ray = new Ray(vector, vector + new Vector3(0f, 0f, 99999f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length == 0)
		{
			Debug.Log(a.sgi());
			return null;
		}
		RaycastHit raycastHit = default(RaycastHit);
		foreach (RaycastHit raycastHit2 in array)
		{
			if (raycastHit.collider == null)
			{
				raycastHit = raycastHit2;
			}
			else if (raycastHit2.distance < raycastHit.distance)
			{
				raycastHit = raycastHit2;
			}
		}
		if (raycastHit.collider != null)
		{
			Debug.Log(a.sgh() + raycastHit.collider.gameObject.name);
			return raycastHit.collider.gameObject;
		}
		return null;
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x0011FF88 File Offset: 0x0011E188
	public static Dictionary<string, GameObject> opy(Camera a)
	{
		if (gk.ktp == Time.frameCount && gk.kto.Count > 0)
		{
			return gk.kto;
		}
		gk.kto.Clear();
		gk.ktp = Time.frameCount;
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(5311f, 3881f, 7125f);
		Ray ray = new Ray(vector, vector + new Vector3(741f, -3074f, 6544f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length != 0)
		{
			Dictionary<string, RaycastHit> dictionary = new Dictionary<string, RaycastHit>();
			foreach (RaycastHit raycastHit in array)
			{
				string tag = raycastHit.collider.tag;
				if (!dictionary.ContainsKey(tag) || raycastHit.distance < dictionary[tag].distance)
				{
					dictionary[tag] = raycastHit;
				}
			}
			foreach (KeyValuePair<string, RaycastHit> keyValuePair in dictionary)
			{
				gk.kto[keyValuePair.Key] = keyValuePair.Value.collider.gameObject;
			}
		}
		return gk.kto;
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x00120114 File Offset: 0x0011E314
	// Note: this type is marked as 'beforefieldinit'.
	static gk()
	{
		b.b();
		gk.kto = new Dictionary<string, GameObject>();
		gk.ktp = -1;
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x0012012C File Offset: 0x0011E32C
	public static List<GameObject> jvc(Camera a, string b)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform);
		Ray ray = new Ray(vector, vector + new Vector3(-8674f, -9850f, -4932f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		List<GameObject> list = new List<GameObject>();
		if (array.Length != 0)
		{
			foreach (RaycastHit raycastHit in array)
			{
				if (raycastHit.collider.tag == b)
				{
					list.Add(raycastHit.collider.gameObject);
				}
			}
		}
		return list;
	}

	// Token: 0x060023F1 RID: 9201 RVA: 0x001201EC File Offset: 0x0011E3EC
	public static GameObject cfm(string a)
	{
		GameObject gameObject;
		if (gk.kto.TryGetValue(a, out gameObject))
		{
			return gameObject;
		}
		return null;
	}

	// Token: 0x060023F2 RID: 9202 RVA: 0x0012020C File Offset: 0x0011E40C
	public static Dictionary<string, GameObject> ie(Camera a)
	{
		if (gk.ktp == Time.frameCount && gk.kto.Count > 0)
		{
			return gk.kto;
		}
		gk.kto.Clear();
		gk.ktp = Time.frameCount;
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(-6177f, -5691f, -4073f);
		Ray ray = new Ray(vector, vector + new Vector3(1401f, 832f, -8241f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length != 0)
		{
			Dictionary<string, RaycastHit> dictionary = new Dictionary<string, RaycastHit>();
			foreach (RaycastHit raycastHit in array)
			{
				string tag = raycastHit.collider.tag;
				if (!dictionary.ContainsKey(tag) || raycastHit.distance < dictionary[tag].distance)
				{
					dictionary[tag] = raycastHit;
				}
			}
			foreach (KeyValuePair<string, RaycastHit> keyValuePair in dictionary)
			{
				gk.kto[keyValuePair.Key] = keyValuePair.Value.collider.gameObject;
			}
		}
		return gk.kto;
	}

	// Token: 0x060023F3 RID: 9203 RVA: 0x00120398 File Offset: 0x0011E598
	public static GameObject kjp(string a)
	{
		GameObject gameObject;
		if (gk.kto.TryGetValue(a, out gameObject))
		{
			return gameObject;
		}
		return null;
	}

	// Token: 0x060023F4 RID: 9204 RVA: 0x001203B8 File Offset: 0x0011E5B8
	public static GameObject dwe(string a)
	{
		GameObject gameObject;
		if (gk.kto.TryGetValue(a, out gameObject))
		{
			return gameObject;
		}
		return null;
	}

	// Token: 0x060023F5 RID: 9205 RVA: 0x001203D8 File Offset: 0x0011E5D8
	public static GameObject hal(Camera a)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(4148f, -1683f, -2195f);
		Ray ray = new Ray(vector, vector + new Vector3(-8990f, -3168f, -9715f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length == 0)
		{
			Debug.Log(a.sgk());
			return null;
		}
		RaycastHit raycastHit = default(RaycastHit);
		foreach (RaycastHit raycastHit2 in array)
		{
			if (raycastHit.collider == null)
			{
				raycastHit = raycastHit2;
			}
			else if (raycastHit2.distance < raycastHit.distance)
			{
				raycastHit = raycastHit2;
			}
		}
		if (raycastHit.collider != null)
		{
			Debug.Log(a.sgj() + raycastHit.collider.gameObject.name);
			return raycastHit.collider.gameObject;
		}
		return null;
	}

	// Token: 0x060023F6 RID: 9206 RVA: 0x00120500 File Offset: 0x0011E700
	public static List<GameObject> oql(Camera a, string b)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform);
		Ray ray = new Ray(vector, vector + new Vector3(-5940f, 3372f, -7852f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		List<GameObject> list = new List<GameObject>();
		if (array.Length != 0)
		{
			foreach (RaycastHit raycastHit in array)
			{
				if (raycastHit.collider.tag == b)
				{
					list.Add(raycastHit.collider.gameObject);
				}
			}
		}
		return list;
	}

	// Token: 0x060023F7 RID: 9207 RVA: 0x001205C0 File Offset: 0x0011E7C0
	public static List<GameObject> dwh(Camera a, string b)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform);
		Ray ray = new Ray(vector, vector + new Vector3(0f, 0f, 1000f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		List<GameObject> list = new List<GameObject>();
		if (array.Length != 0)
		{
			foreach (RaycastHit raycastHit in array)
			{
				if (raycastHit.collider.tag == b)
				{
					list.Add(raycastHit.collider.gameObject);
				}
			}
		}
		return list;
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x00120680 File Offset: 0x0011E880
	public static Dictionary<string, GameObject> dwd(Camera a)
	{
		if (gk.ktp == Time.frameCount && gk.kto.Count > 0)
		{
			return gk.kto;
		}
		gk.kto.Clear();
		gk.ktp = Time.frameCount;
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(0f, 0f, -15f);
		Ray ray = new Ray(vector, vector + new Vector3(0f, 0f, 99999f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length != 0)
		{
			Dictionary<string, RaycastHit> dictionary = new Dictionary<string, RaycastHit>();
			foreach (RaycastHit raycastHit in array)
			{
				string tag = raycastHit.collider.tag;
				if (!dictionary.ContainsKey(tag) || raycastHit.distance < dictionary[tag].distance)
				{
					dictionary[tag] = raycastHit;
				}
			}
			foreach (KeyValuePair<string, RaycastHit> keyValuePair in dictionary)
			{
				gk.kto[keyValuePair.Key] = keyValuePair.Value.collider.gameObject;
			}
		}
		return gk.kto;
	}

	// Token: 0x060023F9 RID: 9209 RVA: 0x0012080C File Offset: 0x0011EA0C
	public static GameObject eat(Camera a, string b)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(-3460f, -4133f, 2338f);
		Ray ray = new Ray(vector, vector + new Vector3(-2594f, -8789f, 8810f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length != 0)
		{
			foreach (RaycastHit raycastHit in array)
			{
				if (raycastHit.collider.tag == b)
				{
					return raycastHit.collider.gameObject;
				}
			}
			return null;
		}
		return null;
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x001208DC File Offset: 0x0011EADC
	public static GameObject jus(Camera a, string b)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(-9757f, -1778f, 4469f);
		Ray ray = new Ray(vector, vector + new Vector3(2766f, 6442f, 1150f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length != 0)
		{
			foreach (RaycastHit raycastHit in array)
			{
				if (raycastHit.collider.tag == b)
				{
					return raycastHit.collider.gameObject;
				}
			}
			return null;
		}
		return null;
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x001209AC File Offset: 0x0011EBAC
	public static GameObject lfg(Camera a)
	{
		gk.ktn = MainController.kfg.RenderTexture.transform.GetComponent<RectTransform>();
		Vector3 vector = ZZTool.dxn(MainController.kfg.transform) + new Vector3(1634f, -905f, -5299f);
		Ray ray = new Ray(vector, vector + new Vector3(-9424f, 4911f, -2690f));
		RaycastHit[] array = Physics.RaycastAll(ray.origin, ray.direction);
		if (array.Length == 0)
		{
			Debug.Log(a.sgm());
			return null;
		}
		RaycastHit raycastHit = default(RaycastHit);
		foreach (RaycastHit raycastHit2 in array)
		{
			if (raycastHit.collider == null)
			{
				raycastHit = raycastHit2;
			}
			else if (raycastHit2.distance < raycastHit.distance)
			{
				raycastHit = raycastHit2;
			}
		}
		if (raycastHit.collider != null)
		{
			Debug.Log(a.sgl() + raycastHit.collider.gameObject.name);
			return raycastHit.collider.gameObject;
		}
		return null;
	}

	// Token: 0x040009FC RID: 2556
	private static RectTransform ktn;

	// Token: 0x040009FD RID: 2557
	private static Dictionary<string, GameObject> kto;

	// Token: 0x040009FE RID: 2558
	private static int ktp;
}
