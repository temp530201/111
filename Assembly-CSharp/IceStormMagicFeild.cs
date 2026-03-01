using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000E0 RID: 224
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class IceStormMagicFeild : MonoBehaviour
{
	// Token: 0x0600117F RID: 4479 RVA: 0x000A3B51 File Offset: 0x000A1D51
	private IEnumerator ccv()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.magic_unit.param2);
			this.ccu(this.cast_point.position + new Vector3(global::UnityEngine.Random.Range(-25f * this.magic_unit.cast_radius_mul, 25f * this.magic_unit.cast_radius_mul), 0f, 0f));
		}
		yield break;
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x000A3B60 File Offset: 0x000A1D60
	public void gym()
	{
		this.cast_total_time = this.magic_unit.param1;
		this.is_casting = true;
		this.kct = base.StartCoroutine(this.ccv());
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x000A3B8C File Offset: 0x000A1D8C
	public void cct()
	{
		this.is_casting = false;
		if (this.kct != null)
		{
			base.StopCoroutine(this.kct);
			this.kct = null;
		}
		base.Invoke(a.hqh(), 2f);
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x000A3B51 File Offset: 0x000A1D51
	private IEnumerator opx()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.magic_unit.param2);
			this.ccu(this.cast_point.position + new Vector3(global::UnityEngine.Random.Range(-25f * this.magic_unit.cast_radius_mul, 25f * this.magic_unit.cast_radius_mul), 0f, 0f));
		}
		yield break;
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x000A3BC0 File Offset: 0x000A1DC0
	public void ccr(MagicUnit a)
	{
		this.magic_unit = a;
		this.ccs();
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void qu()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x000A3B51 File Offset: 0x000A1D51
	private IEnumerator hns()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.magic_unit.param2);
			this.ccu(this.cast_point.position + new Vector3(global::UnityEngine.Random.Range(-25f * this.magic_unit.cast_radius_mul, 25f * this.magic_unit.cast_radius_mul), 0f, 0f));
		}
		yield break;
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x000A3BC0 File Offset: 0x000A1DC0
	public void bfk(MagicUnit a)
	{
		this.magic_unit = a;
		this.ccs();
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x000A3BCF File Offset: 0x000A1DCF
	public void fsd()
	{
		this.is_casting = false;
		if (this.kct != null)
		{
			base.StopCoroutine(this.kct);
			this.kct = null;
		}
		base.Invoke(a.hqi(), 5535f);
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x000A3BC0 File Offset: 0x000A1DC0
	public void mym(MagicUnit a)
	{
		this.magic_unit = a;
		this.ccs();
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x000A3BC0 File Offset: 0x000A1DC0
	public void gpn(MagicUnit a)
	{
		this.magic_unit = a;
		this.ccs();
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x000A2F12 File Offset: 0x000A1112
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void DestroySelf()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x000A3C04 File Offset: 0x000A1E04
	public void ddp(Vector3 a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.ice_stone, a, Quaternion.identity);
		gameObject.transform.Find(a.hqj()).GetComponent<SpriteRenderer>().sprite = this.ice_stone_textures[global::UnityEngine.Random.Range(0, this.ice_stone_textures.Length)];
		gameObject.transform.SetParent(base.transform);
		gameObject.GetComponent<IceStone>().ccl(this.magic_unit);
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void hed()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x000A3C74 File Offset: 0x000A1E74
	public void ktn(Vector3 a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.ice_stone, a, Quaternion.identity);
		gameObject.transform.Find(a.hqk()).GetComponent<SpriteRenderer>().sprite = this.ice_stone_textures[global::UnityEngine.Random.Range(0, this.ice_stone_textures.Length)];
		gameObject.transform.SetParent(base.transform);
		gameObject.GetComponent<IceStone>().ccl(this.magic_unit);
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x000A3B51 File Offset: 0x000A1D51
	private IEnumerator gvh()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.magic_unit.param2);
			this.ccu(this.cast_point.position + new Vector3(global::UnityEngine.Random.Range(-25f * this.magic_unit.cast_radius_mul, 25f * this.magic_unit.cast_radius_mul), 0f, 0f));
		}
		yield break;
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x000A3CE4 File Offset: 0x000A1EE4
	public void dwp(Vector3 a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.ice_stone, a, Quaternion.identity);
		gameObject.transform.Find(a.hql()).GetComponent<SpriteRenderer>().sprite = this.ice_stone_textures[global::UnityEngine.Random.Range(0, this.ice_stone_textures.Length)];
		gameObject.transform.SetParent(base.transform);
		gameObject.GetComponent<IceStone>().ccl(this.magic_unit);
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x000A3D52 File Offset: 0x000A1F52
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.is_casting)
		{
			this.cast_time += Time.deltaTime;
			if (this.cast_time >= this.cast_total_time)
			{
				this.cct();
				return;
			}
		}
		else
		{
			this.cct();
		}
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x000A3B60 File Offset: 0x000A1D60
	public void ccs()
	{
		this.cast_total_time = this.magic_unit.param1;
		this.is_casting = true;
		this.kct = base.StartCoroutine(this.ccv());
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void omv()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x000A3D8C File Offset: 0x000A1F8C
	public void ccu(Vector3 a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.ice_stone, a, Quaternion.identity);
		gameObject.transform.Find(a.hqm()).GetComponent<SpriteRenderer>().sprite = this.ice_stone_textures[global::UnityEngine.Random.Range(0, this.ice_stone_textures.Length)];
		gameObject.transform.SetParent(base.transform);
		gameObject.GetComponent<IceStone>().ccl(this.magic_unit);
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x000A3B60 File Offset: 0x000A1D60
	public void fze()
	{
		this.cast_total_time = this.magic_unit.param1;
		this.is_casting = true;
		this.kct = base.StartCoroutine(this.ccv());
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x000A3B51 File Offset: 0x000A1D51
	private IEnumerator bwi()
	{
		for (;;)
		{
			yield return new WaitForSeconds(this.magic_unit.param2);
			this.ccu(this.cast_point.position + new Vector3(global::UnityEngine.Random.Range(-25f * this.magic_unit.cast_radius_mul, 25f * this.magic_unit.cast_radius_mul), 0f, 0f));
		}
		yield break;
	}

	// Token: 0x040004FE RID: 1278
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ice_stone;

	// Token: 0x040004FF RID: 1279
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform cast_point;

	// Token: 0x04000500 RID: 1280
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MagicUnit magic_unit;

	// Token: 0x04000501 RID: 1281
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_casting;

	// Token: 0x04000502 RID: 1282
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float cast_time;

	// Token: 0x04000503 RID: 1283
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float cast_total_time;

	// Token: 0x04000504 RID: 1284
	private Coroutine kct;

	// Token: 0x04000505 RID: 1285
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite[] ice_stone_textures;
}
