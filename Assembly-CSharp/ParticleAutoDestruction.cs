using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001B9 RID: 441
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ParticleAutoDestruction : MonoBehaviour
{
	// Token: 0x060023BF RID: 9151 RVA: 0x0011EDA0 File Offset: 0x0011CFA0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		bool flag = true;
		ParticleSystem[] array = this.ktg;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].isStopped)
			{
				flag = false;
			}
		}
		if (flag)
		{
			global::UnityEngine.Object.Destroy(this.gobj);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060023C0 RID: 9152 RVA: 0x0011EDE9 File Offset: 0x0011CFE9
	private void hsk()
	{
		this.ktg = base.GetComponentsInChildren<ParticleSystem>();
	}

	// Token: 0x060023C2 RID: 9154 RVA: 0x0011EDE9 File Offset: 0x0011CFE9
	private void lpn()
	{
		this.ktg = base.GetComponentsInChildren<ParticleSystem>();
	}

	// Token: 0x060023C3 RID: 9155 RVA: 0x0011EDF8 File Offset: 0x0011CFF8
	private void vy()
	{
		bool flag = true;
		ParticleSystem[] array = this.ktg;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].isStopped)
			{
				flag = false;
			}
		}
		if (flag)
		{
			global::UnityEngine.Object.Destroy(this.gobj);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060023C4 RID: 9156 RVA: 0x0011EDE9 File Offset: 0x0011CFE9
	private void guo()
	{
		this.ktg = base.GetComponentsInChildren<ParticleSystem>();
	}

	// Token: 0x060023C5 RID: 9157 RVA: 0x0011EE44 File Offset: 0x0011D044
	private void ggj()
	{
		bool flag = true;
		ParticleSystem[] array = this.ktg;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].isStopped)
			{
				flag = false;
			}
		}
		if (flag)
		{
			global::UnityEngine.Object.Destroy(this.gobj);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060023C6 RID: 9158 RVA: 0x0011EE90 File Offset: 0x0011D090
	private void jqj()
	{
		bool flag = true;
		ParticleSystem[] array = this.ktg;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].isStopped)
			{
				flag = false;
			}
		}
		if (flag)
		{
			global::UnityEngine.Object.Destroy(this.gobj);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060023C7 RID: 9159 RVA: 0x0011EDE9 File Offset: 0x0011CFE9
	private void ets()
	{
		this.ktg = base.GetComponentsInChildren<ParticleSystem>();
	}

	// Token: 0x060023C8 RID: 9160 RVA: 0x0011EDE9 File Offset: 0x0011CFE9
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.ktg = base.GetComponentsInChildren<ParticleSystem>();
	}

	// Token: 0x040009F1 RID: 2545
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gobj;

	// Token: 0x040009F2 RID: 2546
	private ParticleSystem[] ktg;
}
