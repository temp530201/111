using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000180 RID: 384
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WeaponAutoReturn : MonoBehaviour
{
	// Token: 0x06001ECD RID: 7885 RVA: 0x000FBB2B File Offset: 0x000F9D2B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		this.kpc = 0f;
		this.kpe = false;
	}

	// Token: 0x06001ECE RID: 7886 RVA: 0x000FBB3F File Offset: 0x000F9D3F
	public void iec(float a)
	{
		this.kpd = a;
		this.kpc = -5786f;
		this.kpe = true;
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x000FBB5A File Offset: 0x000F9D5A
	public void dis(float a)
	{
		this.kpd = a;
		this.kpc = 0f;
		this.kpe = true;
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x000FBB75 File Offset: 0x000F9D75
	public void dit()
	{
		this.kpe = false;
		this.kpc = 0f;
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x000FBB89 File Offset: 0x000F9D89
	public void lxu()
	{
		if (WeaponPool.kpf != null)
		{
			this.kpe = false;
			WeaponPool.kpf.dix(base.gameObject);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x000FBBBB File Offset: 0x000F9DBB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		this.kpe = false;
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x000FBBC4 File Offset: 0x000F9DC4
	private void bti()
	{
		this.kpc = 2348f;
		this.kpe = false;
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x000FBB89 File Offset: 0x000F9D89
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ReturnToPool()
	{
		if (WeaponPool.kpf != null)
		{
			this.kpe = false;
			WeaponPool.kpf.dix(base.gameObject);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x000FBBBB File Offset: 0x000F9DBB
	private void fcw()
	{
		this.kpe = false;
	}

	// Token: 0x06001ED6 RID: 7894 RVA: 0x000FBBD8 File Offset: 0x000F9DD8
	private void dzz()
	{
		if (!this.kpe)
		{
			return;
		}
		this.kpc += Time.deltaTime;
		if (this.kpc >= this.kpd)
		{
			this.ReturnToPool();
		}
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x000FBBD8 File Offset: 0x000F9DD8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!this.kpe)
		{
			return;
		}
		this.kpc += Time.deltaTime;
		if (this.kpc >= this.kpd)
		{
			this.ReturnToPool();
		}
	}

	// Token: 0x06001ED9 RID: 7897 RVA: 0x000FBBD8 File Offset: 0x000F9DD8
	private void nrx()
	{
		if (!this.kpe)
		{
			return;
		}
		this.kpc += Time.deltaTime;
		if (this.kpc >= this.kpd)
		{
			this.ReturnToPool();
		}
	}

	// Token: 0x040008FF RID: 2303
	private float kpc;

	// Token: 0x04000900 RID: 2304
	private float kpd = 10f;

	// Token: 0x04000901 RID: 2305
	private bool kpe;
}
