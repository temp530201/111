using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000D8 RID: 216
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class CoinObject : MonoBehaviour, fp
{
	// Token: 0x060010F0 RID: 4336 RVA: 0x0009F860 File Offset: 0x0009DA60
	private void jup()
	{
		ObjectPoolManager objectPoolManager = ObjectPoolManager.kow;
		fq<CoinObject> fq = ((objectPoolManager != null) ? objectPoolManager.dil<CoinObject>(a.hjh()) : null);
		if (fq != null)
		{
			fq.dip(this);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x0009F89A File Offset: 0x0009DA9A
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (base.GetComponent<Collider>() == null)
		{
			base.gameObject.AddComponent<SphereCollider>();
		}
		this.rb = base.GetComponent<Rigidbody>();
		base.GetComponent<Collider>().isTrigger = true;
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x0009F8D0 File Offset: 0x0009DAD0
	private void nng()
	{
		try
		{
			Vector3 position = base.transform.position;
			if (TownMng.kli != null)
			{
				if (this.coinValue > 0)
				{
					TownMng.kli.cze(a.hji(), this.coinValue, position, a.hjj(), a.hjk());
				}
				if (this.gloryValue > 0)
				{
					TownMng.kli.cze(a.hjl(), this.gloryValue, position + new Vector3(global::UnityEngine.Random.Range(6016f, 1550f), global::UnityEngine.Random.Range(-9431f, 2511f), 6003f), a.hjm(), a.hjn());
				}
			}
			FXController.ntt != null;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hjo() + ex.Message);
		}
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x0009F89A File Offset: 0x0009DA9A
	private void mdo()
	{
		if (base.GetComponent<Collider>() == null)
		{
			base.gameObject.AddComponent<SphereCollider>();
		}
		this.rb = base.GetComponent<Rigidbody>();
		base.GetComponent<Collider>().isTrigger = true;
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0009F9B0 File Offset: 0x0009DBB0
	public void jmh()
	{
		this.kbe = false;
		this.coinValue = 1;
		this.rb.velocity = Vector3.zero;
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0009F9D0 File Offset: 0x0009DBD0
	private void cbg()
	{
		try
		{
			Vector3 position = base.transform.position;
			if (TownMng.kli != null)
			{
				if (this.coinValue > 0)
				{
					TownMng.kli.cze(a.ku(), this.coinValue, position, a.hjp(), a.s());
				}
				if (this.gloryValue > 0)
				{
					TownMng.kli.cze(a.elm(), this.gloryValue, position + new Vector3(global::UnityEngine.Random.Range(-0.5f, 0.5f), global::UnityEngine.Random.Range(-0.5f, 0.5f), 0f), a.hjp(), a.s());
				}
			}
			FXController.ntt != null;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hjq() + ex.Message);
		}
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x0009FAB0 File Offset: 0x0009DCB0
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void DestroySelf()
	{
		ObjectPoolManager objectPoolManager = ObjectPoolManager.kow;
		fq<CoinObject> fq = ((objectPoolManager != null) ? objectPoolManager.dil<CoinObject>(a.gwl()) : null);
		if (fq != null)
		{
			fq.dip(this);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x0009FAEA File Offset: 0x0009DCEA
	public void cbh()
	{
		this.kbe = false;
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x0009FAF3 File Offset: 0x0009DCF3
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name.ToLower().Contains(a.hjr()))
		{
			this.cbg();
			this.DestroySelf();
		}
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x0009FB1D File Offset: 0x0009DD1D
	private void ell(Collision collision)
	{
		if (collision.gameObject.name.ToLower().Contains(a.hjs()))
		{
			this.cbg();
			this.DestroySelf();
		}
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x0009FB48 File Offset: 0x0009DD48
	private void csr()
	{
		try
		{
			Vector3 position = base.transform.position;
			if (TownMng.kli != null)
			{
				if (this.coinValue > 0)
				{
					TownMng.kli.cze(a.hjt(), this.coinValue, position, a.hju(), a.hjv());
				}
				if (this.gloryValue > 0)
				{
					TownMng.kli.cze(a.hjw(), this.gloryValue, position + new Vector3(global::UnityEngine.Random.Range(332f, -943f), global::UnityEngine.Random.Range(-7393f, 6454f), -4549f), a.hjx(), a.hjy());
				}
			}
			FXController.ntt != null;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hjz() + ex.Message);
		}
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0009FC28 File Offset: 0x0009DE28
	private void iwy(Collision collision)
	{
		if (collision.gameObject.name.ToLower().Contains(a.hka()))
		{
			this.cbg();
			this.DestroySelf();
		}
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0009FC52 File Offset: 0x0009DE52
	private void jyz(Collision collision)
	{
		if (collision.gameObject.name.ToLower().Contains(a.hkb()))
		{
			this.cbg();
			this.DestroySelf();
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0009FC7C File Offset: 0x0009DE7C
	private void irs()
	{
		try
		{
			Vector3 position = base.transform.position;
			if (TownMng.kli != null)
			{
				if (this.coinValue > 0)
				{
					TownMng.kli.cze(a.hkc(), this.coinValue, position, a.hkd(), a.hke());
				}
				if (this.gloryValue > 0)
				{
					TownMng.kli.cze(a.hkf(), this.gloryValue, position + new Vector3(global::UnityEngine.Random.Range(7887f, -3057f), global::UnityEngine.Random.Range(9073f, 9992f), 9052f), a.hkg(), a.hkh());
				}
			}
			FXController.ntt != null;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hki() + ex.Message);
		}
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x0009FD5C File Offset: 0x0009DF5C
	private void lyt(Collision collision)
	{
		if (collision.gameObject.name.ToLower().Contains(a.hkj()))
		{
			this.cbg();
			this.DestroySelf();
		}
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x0009F9B0 File Offset: 0x0009DBB0
	public void nxd()
	{
		this.kbe = false;
		this.coinValue = 1;
		this.rb.velocity = Vector3.zero;
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x0009F9B0 File Offset: 0x0009DBB0
	public void cbi()
	{
		this.kbe = false;
		this.coinValue = 1;
		this.rb.velocity = Vector3.zero;
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x0009FAEA File Offset: 0x0009DCEA
	public void kqi()
	{
		this.kbe = false;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0009FD86 File Offset: 0x0009DF86
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.name.ToLower().Contains(a.hjr()))
		{
			this.cbg();
			this.DestroySelf();
		}
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0009FDB0 File Offset: 0x0009DFB0
	private void gss()
	{
		try
		{
			Vector3 position = base.transform.position;
			if (TownMng.kli != null)
			{
				if (this.coinValue > 0)
				{
					TownMng.kli.cze(a.hkk(), this.coinValue, position, a.hkl(), a.hkm());
				}
				if (this.gloryValue > 0)
				{
					TownMng.kli.cze(a.hkn(), this.gloryValue, position + new Vector3(global::UnityEngine.Random.Range(6166f, 3573f), global::UnityEngine.Random.Range(-3364f, -1624f), 9014f), a.hko(), a.hkp());
				}
			}
			FXController.ntt != null;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hkq() + ex.Message);
		}
	}

	// Token: 0x040004C6 RID: 1222
	[Header("金币设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int coinValue;

	// Token: 0x040004C7 RID: 1223
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int gloryValue;

	// Token: 0x040004C8 RID: 1224
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Rigidbody rb;

	// Token: 0x040004C9 RID: 1225
	[Header("物理设置")]
	private bool kbe;
}
