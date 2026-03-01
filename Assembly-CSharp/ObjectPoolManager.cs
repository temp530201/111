using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200017E RID: 382
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ObjectPoolManager : MonoBehaviour
{
	// Token: 0x06001EAD RID: 7853 RVA: 0x000FB35C File Offset: 0x000F955C
	[CompilerGenerated]
	public static ObjectPoolManager jcy()
	{
		return ObjectPoolManager.<kow>k__BackingField;
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x06001EAE RID: 7854 RVA: 0x000FB35C File Offset: 0x000F955C
	// (set) Token: 0x06001EB4 RID: 7860 RVA: 0x000FB526 File Offset: 0x000F9726
	public static ObjectPoolManager kow { get; private set; }

	// Token: 0x06001EAF RID: 7855 RVA: 0x000FB364 File Offset: 0x000F9564
	public void ksk(string a)
	{
		if (this.kox.ContainsKey(a))
		{
			object obj = this.kox[a];
			if (obj != null)
			{
				MethodInfo method = obj.GetType().GetMethod(a.nnv());
				if (method != null)
				{
					method.Invoke(obj, null);
				}
			}
			this.kox.Remove(a);
			Debug.Log(a.nnw() + a);
		}
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x000FB3CC File Offset: 0x000F95CC
	public void fal(string a)
	{
		if (this.kox.ContainsKey(a))
		{
			object obj = this.kox[a];
			if (obj != null)
			{
				MethodInfo method = obj.GetType().GetMethod(a.nnx());
				if (method != null)
				{
					method.Invoke(obj, null);
				}
			}
			this.kox.Remove(a);
			Debug.Log(a.nny() + a);
		}
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x000FB434 File Offset: 0x000F9634
	public fq<a> dik<a>(string a, GameObject b, int c = 5, int d = 50) where a : MonoBehaviour
	{
		if (this.kox.ContainsKey(a))
		{
			return this.kox[a] as fq<a>;
		}
		GameObject gameObject = new GameObject(a.nnz() + a);
		gameObject.transform.SetParent(this.poolParent);
		fq<a> fq = new fq<a>(b, c, d, gameObject.transform);
		this.kox[a] = fq;
		Debug.Log(string.Format(a.noa(), a, c, d));
		return fq;
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x000FB35C File Offset: 0x000F955C
	[CompilerGenerated]
	public static ObjectPoolManager ehj()
	{
		return ObjectPoolManager.<kow>k__BackingField;
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x000FB4C0 File Offset: 0x000F96C0
	public void nte(string a)
	{
		if (this.kox.ContainsKey(a))
		{
			object obj = this.kox[a];
			if (obj != null)
			{
				MethodInfo method = obj.GetType().GetMethod(a.nob());
				if (method != null)
				{
					method.Invoke(obj, null);
				}
			}
			this.kox.Remove(a);
			Debug.Log(a.noc() + a);
		}
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x000FB530 File Offset: 0x000F9730
	public void din()
	{
		foreach (object obj in this.kox.Values)
		{
			if (obj != null)
			{
				MethodInfo method = obj.GetType().GetMethod(a.nod());
				if (method != null)
				{
					method.Invoke(obj, null);
				}
			}
		}
		this.kox.Clear();
		Debug.Log(a.noe());
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x000FB5B8 File Offset: 0x000F97B8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		this.din();
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x000FB5C0 File Offset: 0x000F97C0
	public void dim(string a)
	{
		if (this.kox.ContainsKey(a))
		{
			object obj = this.kox[a];
			if (obj != null)
			{
				MethodInfo method = obj.GetType().GetMethod(a.nod());
				if (method != null)
				{
					method.Invoke(obj, null);
				}
			}
			this.kox.Remove(a);
			Debug.Log(a.nof() + a);
		}
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x000FB5B8 File Offset: 0x000F97B8
	private void nlq()
	{
		this.din();
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x000FB526 File Offset: 0x000F9726
	[CompilerGenerated]
	private static void nb(ObjectPoolManager a)
	{
		ObjectPoolManager.<kow>k__BackingField = a;
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x000FB526 File Offset: 0x000F9726
	[CompilerGenerated]
	private static void igg(ObjectPoolManager a)
	{
		ObjectPoolManager.<kow>k__BackingField = a;
	}

	// Token: 0x06001EBB RID: 7867 RVA: 0x000FB626 File Offset: 0x000F9826
	public fq<b> dil<b>(string a) where b : MonoBehaviour
	{
		if (this.kox.ContainsKey(a))
		{
			return this.kox[a] as fq<b>;
		}
		return null;
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x000FB64C File Offset: 0x000F984C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (ObjectPoolManager.kow == null)
		{
			ObjectPoolManager.kow = this;
			if (this.poolParent == null)
			{
				GameObject gameObject = new GameObject(a.nog());
				gameObject.transform.SetParent(base.transform);
				this.poolParent = gameObject.transform;
			}
		}
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x000FB35C File Offset: 0x000F955C
	[CompilerGenerated]
	public static ObjectPoolManager mwn()
	{
		return ObjectPoolManager.<kow>k__BackingField;
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x000FB6B8 File Offset: 0x000F98B8
	public void itl()
	{
		foreach (object obj in this.kox.Values)
		{
			if (obj != null)
			{
				MethodInfo method = obj.GetType().GetMethod(a.noh());
				if (method != null)
				{
					method.Invoke(obj, null);
				}
			}
		}
		this.kox.Clear();
		Debug.Log(a.noi());
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x000FB740 File Offset: 0x000F9940
	public void fsx(string a)
	{
		if (this.kox.ContainsKey(a))
		{
			object obj = this.kox[a];
			if (obj != null)
			{
				MethodInfo method = obj.GetType().GetMethod(a.noj());
				if (method != null)
				{
					method.Invoke(obj, null);
				}
			}
			this.kox.Remove(a);
			Debug.Log(a.nok() + a);
		}
	}

	// Token: 0x040008F9 RID: 2297
	[Header("对象池设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform poolParent;

	// Token: 0x040008FA RID: 2298
	private Dictionary<string, object> kox = new Dictionary<string, object>();
}
