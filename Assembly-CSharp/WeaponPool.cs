using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000181 RID: 385
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WeaponPool : MonoBehaviour
{
	// Token: 0x06001EDA RID: 7898 RVA: 0x000FBC1C File Offset: 0x000F9E1C
	public GameObject jww(string a, GameObject b, Transform c = null)
	{
		if (!this.kpg.ContainsKey(a))
		{
			this.kpg[a] = new Dictionary<GameObject, Queue<GameObject>>();
		}
		if (!this.kpg[a].ContainsKey(b))
		{
			this.kpg[a][b] = new Queue<GameObject>();
		}
		Queue<GameObject> queue = this.kpg[a][b];
		GameObject gameObject;
		if (queue.Count > 0)
		{
			gameObject = queue.Dequeue();
			if (gameObject == null)
			{
				gameObject = this.diy(a, b, c);
			}
			else
			{
				this.diz(gameObject);
				gameObject.SetActive(true);
				if (c != null)
				{
					gameObject.transform.SetParent(c);
				}
			}
		}
		else
		{
			gameObject = this.diy(a, b, c);
		}
		this.kph[gameObject] = new ValueTuple<GameObject, string>(b, a);
		return gameObject;
	}

	// Token: 0x06001EDB RID: 7899 RVA: 0x000FBCF0 File Offset: 0x000F9EF0
	public GameObject diw(string a, GameObject b, Transform c = null)
	{
		if (!this.kpg.ContainsKey(a))
		{
			this.kpg[a] = new Dictionary<GameObject, Queue<GameObject>>();
		}
		if (!this.kpg[a].ContainsKey(b))
		{
			this.kpg[a][b] = new Queue<GameObject>();
		}
		Queue<GameObject> queue = this.kpg[a][b];
		GameObject gameObject;
		if (queue.Count > 0)
		{
			gameObject = queue.Dequeue();
			if (gameObject == null)
			{
				gameObject = this.diy(a, b, c);
			}
			else
			{
				this.diz(gameObject);
				gameObject.SetActive(true);
				if (c != null)
				{
					gameObject.transform.SetParent(c);
				}
			}
		}
		else
		{
			gameObject = this.diy(a, b, c);
		}
		this.kph[gameObject] = new ValueTuple<GameObject, string>(b, a);
		return gameObject;
	}

	// Token: 0x06001EDC RID: 7900 RVA: 0x000FBDC4 File Offset: 0x000F9FC4
	public void omj()
	{
		foreach (Dictionary<GameObject, Queue<GameObject>> dictionary in this.kpg.Values)
		{
			foreach (Queue<GameObject> queue in dictionary.Values)
			{
				while (queue.Count > 0)
				{
					GameObject gameObject = queue.Dequeue();
					if (gameObject != null)
					{
						global::UnityEngine.Object.Destroy(gameObject);
					}
				}
			}
		}
		this.kpg.Clear();
		this.kph.Clear();
	}

	// Token: 0x06001EDD RID: 7901 RVA: 0x000FBE88 File Offset: 0x000FA088
	public void gjn(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		ValueTuple<GameObject, string> valueTuple;
		if (!this.kph.TryGetValue(a, out valueTuple))
		{
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		string item = valueTuple.Item2;
		GameObject item2 = valueTuple.Item1;
		if (!this.kpg.ContainsKey(item))
		{
			this.kpg[item] = new Dictionary<GameObject, Queue<GameObject>>();
		}
		if (!this.kpg[item].ContainsKey(item2))
		{
			this.kpg[item][item2] = new Queue<GameObject>();
		}
		Queue<GameObject> queue = this.kpg[item][item2];
		if (queue.Count >= this.maxPoolSize)
		{
			this.kph.Remove(a);
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		this.diz(a);
		a.SetActive(false);
		a.transform.SetParent(base.transform);
		queue.Enqueue(a);
	}

	// Token: 0x06001EDE RID: 7902 RVA: 0x000FBF6C File Offset: 0x000FA16C
	private GameObject nzb(string a, GameObject b, Transform c)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(b, c);
		if (gameObject.GetComponent<WeaponAutoReturn>() == null)
		{
			gameObject.AddComponent<WeaponAutoReturn>();
		}
		return gameObject;
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000FC154 File Offset: 0x000FA354
	// (set) Token: 0x06001EDF RID: 7903 RVA: 0x000FBF97 File Offset: 0x000FA197
	public static WeaponPool kpf { get; private set; }

	// Token: 0x06001EE0 RID: 7904 RVA: 0x000FBFA0 File Offset: 0x000FA1A0
	private GameObject diy(string a, GameObject b, Transform c)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(b, c);
		if (gameObject.GetComponent<WeaponAutoReturn>() == null)
		{
			gameObject.AddComponent<WeaponAutoReturn>();
		}
		return gameObject;
	}

	// Token: 0x06001EE1 RID: 7905 RVA: 0x000FBFCC File Offset: 0x000FA1CC
	public void lqo()
	{
		foreach (Dictionary<GameObject, Queue<GameObject>> dictionary in this.kpg.Values)
		{
			foreach (Queue<GameObject> queue in dictionary.Values)
			{
				while (queue.Count > 0)
				{
					GameObject gameObject = queue.Dequeue();
					if (gameObject != null)
					{
						global::UnityEngine.Object.Destroy(gameObject);
					}
				}
			}
		}
		this.kpg.Clear();
		this.kph.Clear();
	}

	// Token: 0x06001EE2 RID: 7906 RVA: 0x000FC090 File Offset: 0x000FA290
	public void djb()
	{
		foreach (Dictionary<GameObject, Queue<GameObject>> dictionary in this.kpg.Values)
		{
			foreach (Queue<GameObject> queue in dictionary.Values)
			{
				while (queue.Count > 0)
				{
					GameObject gameObject = queue.Dequeue();
					if (gameObject != null)
					{
						global::UnityEngine.Object.Destroy(gameObject);
					}
				}
			}
		}
		this.kpg.Clear();
		this.kph.Clear();
	}

	// Token: 0x06001EE3 RID: 7907 RVA: 0x000FC154 File Offset: 0x000FA354
	[CompilerGenerated]
	public static WeaponPool fly()
	{
		return WeaponPool.<kpf>k__BackingField;
	}

	// Token: 0x06001EE4 RID: 7908 RVA: 0x000FC15B File Offset: 0x000FA35B
	private void fjo()
	{
		if (WeaponPool.kpf == null)
		{
			WeaponPool.kpf = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x000FC17C File Offset: 0x000FA37C
	public void dja(string a)
	{
		if (!this.kpg.ContainsKey(a))
		{
			return;
		}
		foreach (Queue<GameObject> queue in this.kpg[a].Values)
		{
			while (queue.Count > 0)
			{
				GameObject gameObject = queue.Dequeue();
				if (gameObject != null)
				{
					this.kph.Remove(gameObject);
					global::UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		this.kpg.Remove(a);
	}

	// Token: 0x06001EE6 RID: 7910 RVA: 0x000FBF97 File Offset: 0x000FA197
	[CompilerGenerated]
	private static void ggd(WeaponPool a)
	{
		WeaponPool.<kpf>k__BackingField = a;
	}

	// Token: 0x06001EE7 RID: 7911 RVA: 0x000FBF97 File Offset: 0x000FA197
	[CompilerGenerated]
	private static void onb(WeaponPool a)
	{
		WeaponPool.<kpf>k__BackingField = a;
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x000FC220 File Offset: 0x000FA420
	public void fyc(string a)
	{
		if (!this.kpg.ContainsKey(a))
		{
			return;
		}
		foreach (Queue<GameObject> queue in this.kpg[a].Values)
		{
			while (queue.Count > 0)
			{
				GameObject gameObject = queue.Dequeue();
				if (gameObject != null)
				{
					this.kph.Remove(gameObject);
					global::UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		this.kpg.Remove(a);
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x000FC2C4 File Offset: 0x000FA4C4
	private void hoy()
	{
		this.djb();
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x000FC2CC File Offset: 0x000FA4CC
	public void dnn(string a)
	{
		if (!this.kpg.ContainsKey(a))
		{
			return;
		}
		foreach (Queue<GameObject> queue in this.kpg[a].Values)
		{
			while (queue.Count > 0)
			{
				GameObject gameObject = queue.Dequeue();
				if (gameObject != null)
				{
					this.kph.Remove(gameObject);
					global::UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		this.kpg.Remove(a);
	}

	// Token: 0x06001EEB RID: 7915 RVA: 0x000FC15B File Offset: 0x000FA35B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (WeaponPool.kpf == null)
		{
			WeaponPool.kpf = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001EEC RID: 7916 RVA: 0x000FC370 File Offset: 0x000FA570
	public void dix(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		ValueTuple<GameObject, string> valueTuple;
		if (!this.kph.TryGetValue(a, out valueTuple))
		{
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		string item = valueTuple.Item2;
		GameObject item2 = valueTuple.Item1;
		if (!this.kpg.ContainsKey(item))
		{
			this.kpg[item] = new Dictionary<GameObject, Queue<GameObject>>();
		}
		if (!this.kpg[item].ContainsKey(item2))
		{
			this.kpg[item][item2] = new Queue<GameObject>();
		}
		Queue<GameObject> queue = this.kpg[item][item2];
		if (queue.Count >= this.maxPoolSize)
		{
			this.kph.Remove(a);
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		this.diz(a);
		a.SetActive(false);
		a.transform.SetParent(base.transform);
		queue.Enqueue(a);
	}

	// Token: 0x06001EED RID: 7917 RVA: 0x000FC454 File Offset: 0x000FA654
	private void diz(GameObject a)
	{
		WeaponCol component = a.GetComponent<WeaponCol>();
		if (component != null)
		{
			component.bun();
		}
		Rigidbody component2 = a.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			if (!component2.isKinematic)
			{
				component2.velocity = Vector3.zero;
				component2.angularVelocity = Vector3.zero;
			}
			component2.isKinematic = true;
			component2.useGravity = false;
		}
		BoxCollider component3 = a.GetComponent<BoxCollider>();
		if (component3 != null)
		{
			component3.enabled = false;
		}
		a.transform.localRotation = Quaternion.identity;
		a.transform.localScale = Vector3.one;
		foreach (MonoBehaviour monoBehaviour in a.GetComponents<MonoBehaviour>())
		{
			if (monoBehaviour != null)
			{
				monoBehaviour.StopAllCoroutines();
			}
		}
		MonoBehaviour component4 = a.GetComponent<MonoBehaviour>();
		if (component4 != null)
		{
			component4.CancelInvoke();
		}
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x000FC534 File Offset: 0x000FA734
	public void hen(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		ValueTuple<GameObject, string> valueTuple;
		if (!this.kph.TryGetValue(a, out valueTuple))
		{
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		string item = valueTuple.Item2;
		GameObject item2 = valueTuple.Item1;
		if (!this.kpg.ContainsKey(item))
		{
			this.kpg[item] = new Dictionary<GameObject, Queue<GameObject>>();
		}
		if (!this.kpg[item].ContainsKey(item2))
		{
			this.kpg[item][item2] = new Queue<GameObject>();
		}
		Queue<GameObject> queue = this.kpg[item][item2];
		if (queue.Count >= this.maxPoolSize)
		{
			this.kph.Remove(a);
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		this.diz(a);
		a.SetActive(false);
		a.transform.SetParent(base.transform);
		queue.Enqueue(a);
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x000FC618 File Offset: 0x000FA818
	public void ewc()
	{
		foreach (Dictionary<GameObject, Queue<GameObject>> dictionary in this.kpg.Values)
		{
			foreach (Queue<GameObject> queue in dictionary.Values)
			{
				while (queue.Count > 0)
				{
					GameObject gameObject = queue.Dequeue();
					if (gameObject != null)
					{
						global::UnityEngine.Object.Destroy(gameObject);
					}
				}
			}
		}
		this.kpg.Clear();
		this.kph.Clear();
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x000FC2C4 File Offset: 0x000FA4C4
	private void hcw()
	{
		this.djb();
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x000FC70C File Offset: 0x000FA90C
	public GameObject kbn(string a, GameObject b, Transform c = null)
	{
		if (!this.kpg.ContainsKey(a))
		{
			this.kpg[a] = new Dictionary<GameObject, Queue<GameObject>>();
		}
		if (!this.kpg[a].ContainsKey(b))
		{
			this.kpg[a][b] = new Queue<GameObject>();
		}
		Queue<GameObject> queue = this.kpg[a][b];
		GameObject gameObject;
		if (queue.Count > 0)
		{
			gameObject = queue.Dequeue();
			if (gameObject == null)
			{
				gameObject = this.diy(a, b, c);
			}
			else
			{
				this.diz(gameObject);
				gameObject.SetActive(true);
				if (c != null)
				{
					gameObject.transform.SetParent(c);
				}
			}
		}
		else
		{
			gameObject = this.diy(a, b, c);
		}
		this.kph[gameObject] = new ValueTuple<GameObject, string>(b, a);
		return gameObject;
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x000FC7E0 File Offset: 0x000FA9E0
	private void fna(GameObject a)
	{
		WeaponCol component = a.GetComponent<WeaponCol>();
		if (component != null)
		{
			component.bun();
		}
		Rigidbody component2 = a.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			if (!component2.isKinematic)
			{
				component2.velocity = Vector3.zero;
				component2.angularVelocity = Vector3.zero;
			}
			component2.isKinematic = true;
			component2.useGravity = false;
		}
		BoxCollider component3 = a.GetComponent<BoxCollider>();
		if (component3 != null)
		{
			component3.enabled = false;
		}
		a.transform.localRotation = Quaternion.identity;
		a.transform.localScale = Vector3.one;
		foreach (MonoBehaviour monoBehaviour in a.GetComponents<MonoBehaviour>())
		{
			if (monoBehaviour != null)
			{
				monoBehaviour.StopAllCoroutines();
			}
		}
		MonoBehaviour component4 = a.GetComponent<MonoBehaviour>();
		if (component4 != null)
		{
			component4.CancelInvoke();
		}
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x000FC8C0 File Offset: 0x000FAAC0
	public void mmv()
	{
		foreach (Dictionary<GameObject, Queue<GameObject>> dictionary in this.kpg.Values)
		{
			foreach (Queue<GameObject> queue in dictionary.Values)
			{
				while (queue.Count > 0)
				{
					GameObject gameObject = queue.Dequeue();
					if (gameObject != null)
					{
						global::UnityEngine.Object.Destroy(gameObject);
					}
				}
			}
		}
		this.kpg.Clear();
		this.kph.Clear();
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x000FC984 File Offset: 0x000FAB84
	public void jcd(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		ValueTuple<GameObject, string> valueTuple;
		if (!this.kph.TryGetValue(a, out valueTuple))
		{
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		string item = valueTuple.Item2;
		GameObject item2 = valueTuple.Item1;
		if (!this.kpg.ContainsKey(item))
		{
			this.kpg[item] = new Dictionary<GameObject, Queue<GameObject>>();
		}
		if (!this.kpg[item].ContainsKey(item2))
		{
			this.kpg[item][item2] = new Queue<GameObject>();
		}
		Queue<GameObject> queue = this.kpg[item][item2];
		if (queue.Count >= this.maxPoolSize)
		{
			this.kph.Remove(a);
			global::UnityEngine.Object.Destroy(a);
			return;
		}
		this.diz(a);
		a.SetActive(false);
		a.transform.SetParent(base.transform);
		queue.Enqueue(a);
	}

	// Token: 0x06001EF7 RID: 7927 RVA: 0x000FC15B File Offset: 0x000FA35B
	private void bkg()
	{
		if (WeaponPool.kpf == null)
		{
			WeaponPool.kpf = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x000FC15B File Offset: 0x000FA35B
	private void wu()
	{
		if (WeaponPool.kpf == null)
		{
			WeaponPool.kpf = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x000FCA68 File Offset: 0x000FAC68
	public void mxq(string a)
	{
		if (!this.kpg.ContainsKey(a))
		{
			return;
		}
		foreach (Queue<GameObject> queue in this.kpg[a].Values)
		{
			while (queue.Count > 0)
			{
				GameObject gameObject = queue.Dequeue();
				if (gameObject != null)
				{
					this.kph.Remove(gameObject);
					global::UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		this.kpg.Remove(a);
	}

	// Token: 0x06001EFA RID: 7930 RVA: 0x000FC2C4 File Offset: 0x000FA4C4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		this.djb();
	}

	// Token: 0x04000903 RID: 2307
	[Header("对象池设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int defaultPoolSize = 10;

	// Token: 0x04000904 RID: 2308
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int maxPoolSize = 30;

	// Token: 0x04000905 RID: 2309
	private Dictionary<string, Dictionary<GameObject, Queue<GameObject>>> kpg = new Dictionary<string, Dictionary<GameObject, Queue<GameObject>>>();

	// Token: 0x04000906 RID: 2310
	[TupleElementNames(new string[] { "prefab", "heroId" })]
	private Dictionary<GameObject, ValueTuple<GameObject, string>> kph = new Dictionary<GameObject, ValueTuple<GameObject, string>>();
}
