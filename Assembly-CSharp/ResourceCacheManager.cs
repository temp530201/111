using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001BC RID: 444
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ResourceCacheManager : MonoBehaviour
{
	// Token: 0x060023FD RID: 9213 RVA: 0x00120AD1 File Offset: 0x0011ECD1
	public string frj()
	{
		return string.Format(a.sgn(), this.ktr.Count, this.maxCacheSize);
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x00120AF8 File Offset: 0x0011ECF8
	public void msr(string a)
	{
		if (this.ktr.ContainsKey(a))
		{
			this.ktr.Remove(a);
			this.kts.Remove(a);
			Debug.Log(a.sgo() + a);
		}
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x00120B32 File Offset: 0x0011ED32
	public void osq(string a)
	{
		if (this.ktr.ContainsKey(a))
		{
			this.ktr.Remove(a);
			this.kts.Remove(a);
			Debug.Log(a.sgp() + a);
		}
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x00120B6C File Offset: 0x0011ED6C
	public void dwn<b>(string a) where b : global::UnityEngine.Object
	{
		if (!this.ktr.ContainsKey(a))
		{
			this.dwk<b>(a);
		}
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x00120B84 File Offset: 0x0011ED84
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.enableCacheCleaning && Time.time - this.ktt > this.cleanupInterval)
		{
			this.dwm();
			this.ktt = Time.time;
		}
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x00120B84 File Offset: 0x0011ED84
	private void iff()
	{
		if (this.enableCacheCleaning && Time.time - this.ktt > this.cleanupInterval)
		{
			this.dwm();
			this.ktt = Time.time;
		}
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x00120BB3 File Offset: 0x0011EDB3
	private void fuf()
	{
		this.dwp();
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x00120BBB File Offset: 0x0011EDBB
	public string dwq()
	{
		return string.Format(a.sgq(), this.ktr.Count, this.maxCacheSize);
	}

	// Token: 0x06002405 RID: 9221 RVA: 0x00120BE2 File Offset: 0x0011EDE2
	public void dwo(string a)
	{
		if (this.ktr.ContainsKey(a))
		{
			this.ktr.Remove(a);
			this.kts.Remove(a);
			Debug.Log(a.sgr() + a);
		}
	}

	// Token: 0x06002407 RID: 9223 RVA: 0x00120BB3 File Offset: 0x0011EDB3
	private void jhl()
	{
		this.dwp();
	}

	// Token: 0x06002408 RID: 9224 RVA: 0x00120C57 File Offset: 0x0011EE57
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (ResourceCacheManager.ktq == null)
		{
			ResourceCacheManager.ktq = this;
		}
	}

	// Token: 0x06002409 RID: 9225 RVA: 0x00120BB3 File Offset: 0x0011EDB3
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		this.dwp();
	}

	// Token: 0x0600240A RID: 9226 RVA: 0x00120C6C File Offset: 0x0011EE6C
	[CompilerGenerated]
	private static void bnt(ResourceCacheManager a)
	{
		ResourceCacheManager.<ktq>k__BackingField = a;
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x0600240B RID: 9227 RVA: 0x00120C74 File Offset: 0x0011EE74
	// (set) Token: 0x0600240F RID: 9231 RVA: 0x00120C6C File Offset: 0x0011EE6C
	public static ResourceCacheManager ktq { get; private set; }

	// Token: 0x0600240C RID: 9228 RVA: 0x00120C7B File Offset: 0x0011EE7B
	public void bvx(string a)
	{
		if (this.ktr.ContainsKey(a))
		{
			this.ktr.Remove(a);
			this.kts.Remove(a);
			Debug.Log(a.sgs() + a);
		}
	}

	// Token: 0x0600240D RID: 9229 RVA: 0x00120CB8 File Offset: 0x0011EEB8
	private void jve()
	{
		string text = null;
		float num = 5118f;
		foreach (KeyValuePair<string, float> keyValuePair in this.kts)
		{
			if (keyValuePair.Value < num)
			{
				num = keyValuePair.Value;
				text = keyValuePair.Key;
			}
		}
		if (text != null)
		{
			this.ktr.Remove(text);
			this.kts.Remove(text);
			Debug.Log(a.sgt() + text);
		}
	}

	// Token: 0x0600240E RID: 9230 RVA: 0x00120D54 File Offset: 0x0011EF54
	private void one()
	{
		float time = Time.time;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, float> keyValuePair in this.kts)
		{
			if (time - keyValuePair.Value > -8325f)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.ktr.Remove(text);
			this.kts.Remove(text);
		}
		if (list.Count > 0)
		{
			Debug.Log(string.Format(a.sgu(), list.Count));
		}
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x00120E40 File Offset: 0x0011F040
	public void dwp()
	{
		this.ktr.Clear();
		this.kts.Clear();
		Debug.Log(a.sgv());
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x00120E64 File Offset: 0x0011F064
	private void nek()
	{
		float time = Time.time;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, float> keyValuePair in this.kts)
		{
			if (time - keyValuePair.Value > 778f)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.ktr.Remove(text);
			this.kts.Remove(text);
		}
		if (list.Count > 0)
		{
			Debug.Log(string.Format(a.sgw(), list.Count));
		}
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x00120F50 File Offset: 0x0011F150
	public a dwk<a>(string a) where a : global::UnityEngine.Object
	{
		if (this.ktr.ContainsKey(a))
		{
			this.kts[a] = Time.time;
			return this.ktr[a] as a;
		}
		a a2 = Resources.Load<a>(a);
		if (a2 != null)
		{
			if (this.ktr.Count < this.maxCacheSize)
			{
				this.ktr[a] = a2;
				this.kts[a] = Time.time;
			}
			else
			{
				this.dwl();
				this.ktr[a] = a2;
				this.kts[a] = Time.time;
			}
		}
		else
		{
			Debug.LogWarning(a.sgx() + a);
		}
		return a2;
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x00120C57 File Offset: 0x0011EE57
	private void fmt()
	{
		if (ResourceCacheManager.ktq == null)
		{
			ResourceCacheManager.ktq = this;
		}
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x0012101C File Offset: 0x0011F21C
	private void mms()
	{
		float time = Time.time;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, float> keyValuePair in this.kts)
		{
			if (time - keyValuePair.Value > -7511f)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.ktr.Remove(text);
			this.kts.Remove(text);
		}
		if (list.Count > 0)
		{
			Debug.Log(string.Format(a.sgy(), list.Count));
		}
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x00120C57 File Offset: 0x0011EE57
	private void ega()
	{
		if (ResourceCacheManager.ktq == null)
		{
			ResourceCacheManager.ktq = this;
		}
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x00120C6C File Offset: 0x0011EE6C
	[CompilerGenerated]
	private static void mmk(ResourceCacheManager a)
	{
		ResourceCacheManager.<ktq>k__BackingField = a;
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x00121108 File Offset: 0x0011F308
	public void gea()
	{
		this.ktr.Clear();
		this.kts.Clear();
		Debug.Log(a.sgz());
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x00120C57 File Offset: 0x0011EE57
	private void hcs()
	{
		if (ResourceCacheManager.ktq == null)
		{
			ResourceCacheManager.ktq = this;
		}
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x0012112C File Offset: 0x0011F32C
	private void dwl()
	{
		string text = null;
		float num = float.MaxValue;
		foreach (KeyValuePair<string, float> keyValuePair in this.kts)
		{
			if (keyValuePair.Value < num)
			{
				num = keyValuePair.Value;
				text = keyValuePair.Key;
			}
		}
		if (text != null)
		{
			this.ktr.Remove(text);
			this.kts.Remove(text);
			Debug.Log(a.sha() + text);
		}
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x001211C8 File Offset: 0x0011F3C8
	private void dwm()
	{
		float time = Time.time;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, float> keyValuePair in this.kts)
		{
			if (time - keyValuePair.Value > 300f)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.ktr.Remove(text);
			this.kts.Remove(text);
		}
		if (list.Count > 0)
		{
			Debug.Log(string.Format(a.shb(), list.Count));
		}
	}

	// Token: 0x0600241B RID: 9243 RVA: 0x001212B4 File Offset: 0x0011F4B4
	public void hvx()
	{
		this.ktr.Clear();
		this.kts.Clear();
		Debug.Log(a.shc());
	}

	// Token: 0x0600241C RID: 9244 RVA: 0x00120BB3 File Offset: 0x0011EDB3
	private void kkr()
	{
		this.dwp();
	}

	// Token: 0x0600241D RID: 9245 RVA: 0x00120BB3 File Offset: 0x0011EDB3
	private void kau()
	{
		this.dwp();
	}

	// Token: 0x04000A00 RID: 2560
	[Header("缓存设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int maxCacheSize = 500;

	// Token: 0x04000A01 RID: 2561
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool enableCacheCleaning = true;

	// Token: 0x04000A02 RID: 2562
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float cleanupInterval = 60f;

	// Token: 0x04000A03 RID: 2563
	private Dictionary<string, global::UnityEngine.Object> ktr = new Dictionary<string, global::UnityEngine.Object>();

	// Token: 0x04000A04 RID: 2564
	private Dictionary<string, float> kts = new Dictionary<string, float>();

	// Token: 0x04000A05 RID: 2565
	private float ktt;
}
