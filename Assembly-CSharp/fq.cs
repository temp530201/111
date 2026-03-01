using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200017F RID: 383
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class fq<a> where a : MonoBehaviour
{
	// Token: 0x06001EC1 RID: 7873 RVA: 0x000FB7A8 File Offset: 0x000F99A8
	public fq(GameObject a, int b = 5, int c = 50, Transform d = null)
	{
		this.koz = a;
		this.kpb = c;
		this.kpa = d;
		for (int i = 0; i < b; i++)
		{
			a a2 = this.diq();
			if (a2 != null)
			{
				this.koy.Enqueue(a2);
			}
		}
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x000FB80C File Offset: 0x000F9A0C
	public void khx()
	{
		while (this.koy.Count > 0)
		{
			a a = this.koy.Dequeue();
			if (a != null && a.gameObject != null)
			{
				global::UnityEngine.Object.Destroy(a.gameObject);
			}
		}
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x000FB868 File Offset: 0x000F9A68
	public void dif()
	{
		while (this.koy.Count > 0)
		{
			a a = this.koy.Dequeue();
			if (a != null && a.gameObject != null)
			{
				global::UnityEngine.Object.Destroy(a.gameObject);
			}
		}
	}

	// Token: 0x06001EC4 RID: 7876 RVA: 0x000FB8C2 File Offset: 0x000F9AC2
	public int kfx()
	{
		return this.koy.Count;
	}

	// Token: 0x06001EC5 RID: 7877 RVA: 0x000FB8D0 File Offset: 0x000F9AD0
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void Clear()
	{
		while (this.koy.Count > 0)
		{
			a a = this.koy.Dequeue();
			if (a != null && a.gameObject != null)
			{
				global::UnityEngine.Object.Destroy(a.gameObject);
			}
		}
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x000FB8C2 File Offset: 0x000F9AC2
	public int bcg()
	{
		return this.koy.Count;
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x000FB8C2 File Offset: 0x000F9AC2
	public int ksx()
	{
		return this.koy.Count;
	}

	// Token: 0x06001EC8 RID: 7880 RVA: 0x000FB92C File Offset: 0x000F9B2C
	private a diq()
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.koz, this.kpa);
		gameObject.SetActive(false);
		a component = gameObject.GetComponent<a>();
		if (component == null)
		{
			Debug.LogError(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.nol() + this.koz.name + global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.nom() + typeof(a).Name);
			global::UnityEngine.Object.Destroy(gameObject);
			return default(a);
		}
		return component;
	}

	// Token: 0x06001EC9 RID: 7881 RVA: 0x000FB9A8 File Offset: 0x000F9BA8
	public a dio(Vector3 a = default(Vector3), Quaternion b = default(Quaternion))
	{
		a a2 = default(a);
		while (this.koy.Count > 0)
		{
			a2 = this.koy.Dequeue();
			if (a2 != null && a2.gameObject != null)
			{
				break;
			}
			a2 = default(a);
		}
		if (a2 == null)
		{
			a2 = this.diq();
		}
		if (a2 == null)
		{
			Debug.LogError(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.non());
			return default(a);
		}
		a2.transform.position = a;
		a2.transform.rotation = ((b == default(Quaternion)) ? Quaternion.identity : b);
		a2.gameObject.SetActive(true);
		fp fp = a2 as fp;
		if (fp != null)
		{
			fp.cbh();
		}
		return a2;
	}

	// Token: 0x06001ECA RID: 7882 RVA: 0x000FBA9C File Offset: 0x000F9C9C
	public void dip(a a)
	{
		if (a == null || a.gameObject == null)
		{
			Debug.LogWarning(global::<PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC}.a.noo());
			return;
		}
		if (this.koy.Count >= this.kpb)
		{
			global::UnityEngine.Object.Destroy(a.gameObject);
			return;
		}
		fp fp = a as fp;
		if (fp != null)
		{
			fp.cbi();
		}
		a.gameObject.SetActive(false);
		this.koy.Enqueue(a);
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x06001ECB RID: 7883 RVA: 0x000FB8C2 File Offset: 0x000F9AC2
	public int nwq
	{
		get
		{
			return this.koy.Count;
		}
	}

	// Token: 0x06001ECC RID: 7884 RVA: 0x000FB8C2 File Offset: 0x000F9AC2
	public int ggy()
	{
		return this.koy.Count;
	}

	// Token: 0x040008FB RID: 2299
	private Queue<a> koy = new Queue<a>();

	// Token: 0x040008FC RID: 2300
	private GameObject koz;

	// Token: 0x040008FD RID: 2301
	private Transform kpa;

	// Token: 0x040008FE RID: 2302
	private int kpb;
}
