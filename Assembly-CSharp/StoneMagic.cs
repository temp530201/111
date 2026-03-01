using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000E9 RID: 233
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class StoneMagic : MonoBehaviour, dg
{
	// Token: 0x06001200 RID: 4608 RVA: 0x000A566C File Offset: 0x000A386C
	private void bsx()
	{
		this.lastMousePos = this.mousePosition;
		this.mousePosition = ZZTool.dxn(base.transform);
		if (this.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.hrv()).position.y + this.spriteHeight / 5492f)
		{
			this.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.hrw()).position.y + this.spriteHeight / -9672f;
		}
		base.transform.position = new Vector3(this.mousePosition.x, this.mousePosition.y, base.transform.position.z);
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x000A5744 File Offset: 0x000A3944
	private void cdv(float a)
	{
		DamageTextManager.eip(a, base.transform.Find(a.pf()), a.pr(), false);
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x000A5764 File Offset: 0x000A3964
	private void nzb()
	{
		if (this.isGrab)
		{
			this.isGround = false;
			this.capCollider.excludeLayers = 0;
			this.cdx();
		}
		if (this.isGround)
		{
			if (this.rb.velocity.magnitude < -2330f)
			{
				this.capCollider.excludeLayers = -3;
			}
			else
			{
				this.capCollider.excludeLayers = 0;
			}
			if ((float)this.explode_time == this.magic_unit.param1)
			{
				this.cdw();
			}
		}
		this.lifeTime += Time.deltaTime;
		if (this.lifeTime > this.lifeTime_total)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x000A5824 File Offset: 0x000A3A24
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.isGrab)
		{
			this.isGround = false;
			this.capCollider.excludeLayers = 0;
			this.cdx();
		}
		if (this.isGround)
		{
			if (this.rb.velocity.magnitude < 120f)
			{
				this.capCollider.excludeLayers = 768;
			}
			else
			{
				this.capCollider.excludeLayers = 0;
			}
			if ((float)this.explode_time == this.magic_unit.param1)
			{
				this.cdw();
			}
		}
		this.lifeTime += Time.deltaTime;
		if (this.lifeTime > this.lifeTime_total)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x000A58E8 File Offset: 0x000A3AE8
	public void eql()
	{
		this.isGrab = false;
		this.rb.useGravity = true;
		Vector3 vector = this.mousePosition - this.lastMousePos;
		if (this.rb != null && !this.rb.isKinematic)
		{
			this.rb.velocity = vector * this.throwForce;
		}
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x000A594C File Offset: 0x000A3B4C
	private void gzo()
	{
		this.lastMousePos = this.mousePosition;
		this.mousePosition = ZZTool.dxn(base.transform);
		if (this.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.hrx()).position.y + this.spriteHeight / -2321f)
		{
			this.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.hry()).position.y + this.spriteHeight / -419f;
		}
		base.transform.position = new Vector3(this.mousePosition.x, this.mousePosition.y, base.transform.position.z);
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x000A5A24 File Offset: 0x000A3C24
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
		if (!this.isGround && collision.gameObject.tag == a.bfo())
		{
			this.isGround = true;
			if (this.explode_time != 0 && (float)this.explode_time < this.magic_unit.param1)
			{
				this.cdw();
				return;
			}
		}
		if (collision.gameObject.CompareTag(a.bpu()) && this.rb.velocity.magnitude > 5f)
		{
			if (this.rb.velocity.magnitude * this.magic_unit.param3 > this.magic_unit.base_damage)
			{
				collision.gameObject.GetComponent<MonsterManager>().dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, default(Vector3), a.pr(), false);
				this.hp -= this.magic_unit.base_damage;
			}
			else
			{
				Debug.Log(a.hrz() + float.Parse(lb.gno()[int.Parse(this.magic_unit.level)].mba).ToString());
				collision.gameObject.GetComponent<MonsterManager>().dec(this.rb.velocity.magnitude * this.magic_unit.param3, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, default(Vector3), a.pr(), false);
				this.hp -= this.rb.velocity.magnitude * this.magic_unit.param3;
			}
		}
		if (this.hp <= 0f)
		{
			this.cdw();
		}
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x000A5C08 File Offset: 0x000A3E08
	private void mqy()
	{
		if ((float)this.explode_time < this.magic_unit.param1)
		{
			int num = 0;
			while ((float)num < this.magic_unit.param2)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.gameObject, base.transform.position, Quaternion.identity);
				StoneMagic stoneMagic = gameObject.dun<StoneMagic>();
				stoneMagic.hp = this.magic_unit.base_damage * -3198f;
				stoneMagic.magic_unit.base_damage = this.magic_unit.base_damage * 7347f;
				stoneMagic.explode_time++;
				Debug.Log(a.hsa() + stoneMagic.explode_time.ToString());
				stoneMagic.capCollider.radius /= -6748f;
				stoneMagic.rb.drag /= -7870f;
				stoneMagic.isGrab = false;
				stoneMagic.isGround = false;
				stoneMagic.rb.useGravity = true;
				gameObject.GetComponent<SpriteRenderer>().sprite = this.stone_sprites[global::UnityEngine.Random.Range(0, this.stone_sprites.Length)];
				stoneMagic.GetComponent<SpriteRenderer>().color = new Color(-8784f, 9981f, 2166f, -8999f);
				gameObject.transform.position = base.transform.position + new Vector3((float)global::UnityEngine.Random.Range(29, -79), (float)global::UnityEngine.Random.Range(0, 48), -3812f);
				Vector3 normalized = (gameObject.transform.position - base.transform.position).normalized;
				string text = a.hsb();
				Vector3 vector = normalized;
				Debug.Log(text + vector.ToString());
				stoneMagic.rb.velocity = Vector3.zero;
				stoneMagic.rb.AddForce(new Vector3(normalized.x, -1061f, -8045f) * -3794f, ForceMode.Impulse);
				stoneMagic.rb.AddForce(new Vector3(3575f, 4923f, -6064f) * 2125f, ForceMode.Impulse);
				Debug.Log(a.hsc() + stoneMagic.rb.velocity.ToString());
				if (!stoneMagic.enabled)
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
				num++;
			}
		}
		FXController.ntt.cha(FXController.ntt.fx_stone_magic_explode, base.transform, -1111f);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x000A5E98 File Offset: 0x000A4098
	public void cdu(MagicUnit a)
	{
		this.magic_unit = a;
		this.rb = base.GetComponent<Rigidbody>();
		this.spriteHeight = base.GetComponent<SpriteRenderer>().bounds.size.y;
		this.hp = a.base_damage;
		this.capCollider = base.GetComponent<CapsuleCollider>();
		if (this.explode_time == 0)
		{
			gi.dtl(base.gameObject, a.hnr());
		}
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x000A5F08 File Offset: 0x000A4108
	public void dat()
	{
		this.isGrab = false;
		this.rb.useGravity = true;
		Vector3 vector = this.mousePosition - this.lastMousePos;
		if (this.rb != null && !this.rb.isKinematic)
		{
			this.rb.velocity = vector * this.throwForce;
		}
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x000A5F6C File Offset: 0x000A416C
	public void kqh()
	{
		this.isGrab = false;
		this.rb.useGravity = true;
		Vector3 vector = this.mousePosition - this.lastMousePos;
		if (this.rb != null && !this.rb.isKinematic)
		{
			this.rb.velocity = vector * this.throwForce;
		}
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x000A5FF0 File Offset: 0x000A41F0
	private void cdw()
	{
		if ((float)this.explode_time < this.magic_unit.param1)
		{
			int num = 0;
			while ((float)num < this.magic_unit.param2)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.gameObject, base.transform.position, Quaternion.identity);
				StoneMagic stoneMagic = gameObject.dun<StoneMagic>();
				stoneMagic.hp = this.magic_unit.base_damage * 0.5f;
				stoneMagic.magic_unit.base_damage = this.magic_unit.base_damage * 0.5f;
				stoneMagic.explode_time++;
				Debug.Log(a.hsd() + stoneMagic.explode_time.ToString());
				stoneMagic.capCollider.radius /= 2.5f;
				stoneMagic.rb.drag /= 2f;
				stoneMagic.isGrab = false;
				stoneMagic.isGround = false;
				stoneMagic.rb.useGravity = true;
				gameObject.GetComponent<SpriteRenderer>().sprite = this.stone_sprites[global::UnityEngine.Random.Range(0, this.stone_sprites.Length)];
				stoneMagic.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
				gameObject.transform.position = base.transform.position + new Vector3((float)global::UnityEngine.Random.Range(-20, 20), (float)global::UnityEngine.Random.Range(0, 20), 0f);
				Vector3 normalized = (gameObject.transform.position - base.transform.position).normalized;
				string text = a.hse();
				Vector3 vector = normalized;
				Debug.Log(text + vector.ToString());
				stoneMagic.rb.velocity = Vector3.zero;
				stoneMagic.rb.AddForce(new Vector3(normalized.x, 0f, 0f) * 100000f, ForceMode.Impulse);
				stoneMagic.rb.AddForce(new Vector3(0f, 1f, 0f) * 50000f, ForceMode.Impulse);
				Debug.Log(a.hsf() + stoneMagic.rb.velocity.ToString());
				if (!stoneMagic.enabled)
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
				num++;
			}
		}
		FXController.ntt.cha(FXController.ntt.fx_stone_magic_explode, base.transform, 15f);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x000A6280 File Offset: 0x000A4480
	public void ccw()
	{
		this.isGrab = true;
		if (this.rb != null && !this.rb.isKinematic)
		{
			this.rb.velocity = Vector3.zero;
			this.rb.angularVelocity = Vector3.zero;
		}
		this.rb.useGravity = false;
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x000A62DC File Offset: 0x000A44DC
	private void dod()
	{
		if ((float)this.explode_time < this.magic_unit.param1)
		{
			int num = 0;
			while ((float)num < this.magic_unit.param2)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.gameObject, base.transform.position, Quaternion.identity);
				StoneMagic stoneMagic = gameObject.dun<StoneMagic>();
				stoneMagic.hp = this.magic_unit.base_damage * -9026f;
				stoneMagic.magic_unit.base_damage = this.magic_unit.base_damage * -5266f;
				stoneMagic.explode_time++;
				Debug.Log(a.hsg() + stoneMagic.explode_time.ToString());
				stoneMagic.capCollider.radius /= 344f;
				stoneMagic.rb.drag /= -7504f;
				stoneMagic.isGrab = false;
				stoneMagic.isGround = false;
				stoneMagic.rb.useGravity = true;
				gameObject.GetComponent<SpriteRenderer>().sprite = this.stone_sprites[global::UnityEngine.Random.Range(0, this.stone_sprites.Length)];
				stoneMagic.GetComponent<SpriteRenderer>().color = new Color(9519f, -4365f, -9231f, -4563f);
				gameObject.transform.position = base.transform.position + new Vector3((float)global::UnityEngine.Random.Range(93, -14), (float)global::UnityEngine.Random.Range(0, 69), 1820f);
				Vector3 normalized = (gameObject.transform.position - base.transform.position).normalized;
				string text = a.hsh();
				Vector3 vector = normalized;
				Debug.Log(text + vector.ToString());
				stoneMagic.rb.velocity = Vector3.zero;
				stoneMagic.rb.AddForce(new Vector3(normalized.x, -7798f, -1924f) * -7255f, ForceMode.Impulse);
				stoneMagic.rb.AddForce(new Vector3(7528f, 5832f, -120f) * -6f, ForceMode.Impulse);
				Debug.Log(a.hsi() + stoneMagic.rb.velocity.ToString());
				if (!stoneMagic.enabled)
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
				num++;
			}
		}
		FXController.ntt.cha(FXController.ntt.fx_stone_magic_explode, base.transform, 6450f);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x000A656A File Offset: 0x000A476A
	private void gwd(float a)
	{
		DamageTextManager.eip(a, base.transform.Find(a.hsj()), a.hsk(), false);
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x000A6588 File Offset: 0x000A4788
	private void ipl()
	{
		if (this.isGrab)
		{
			this.isGround = false;
			this.capCollider.excludeLayers = 0;
			this.cdx();
		}
		if (this.isGround)
		{
			if (this.rb.velocity.magnitude < 5506f)
			{
				this.capCollider.excludeLayers = -96;
			}
			else
			{
				this.capCollider.excludeLayers = 0;
			}
			if ((float)this.explode_time == this.magic_unit.param1)
			{
				this.cdw();
			}
		}
		this.lifeTime += Time.deltaTime;
		if (this.lifeTime > this.lifeTime_total)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001211 RID: 4625 RVA: 0x000A6648 File Offset: 0x000A4848
	private void mhl()
	{
		if (this.isGrab)
		{
			this.isGround = false;
			this.capCollider.excludeLayers = 0;
			this.cdx();
		}
		if (this.isGround)
		{
			if (this.rb.velocity.magnitude < 2148f)
			{
				this.capCollider.excludeLayers = -26;
			}
			else
			{
				this.capCollider.excludeLayers = 0;
			}
			if ((float)this.explode_time == this.magic_unit.param1)
			{
				this.cdw();
			}
		}
		this.lifeTime += Time.deltaTime;
		if (this.lifeTime > this.lifeTime_total)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x000A6708 File Offset: 0x000A4908
	private void cdx()
	{
		this.lastMousePos = this.mousePosition;
		this.mousePosition = ZZTool.dxn(base.transform);
		if (this.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + this.spriteHeight / 2f)
		{
			this.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + this.spriteHeight / 2f;
		}
		base.transform.position = new Vector3(this.mousePosition.x, this.mousePosition.y, base.transform.position.z);
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x000A67E0 File Offset: 0x000A49E0
	public void ccx()
	{
		this.isGrab = false;
		this.rb.useGravity = true;
		Vector3 vector = this.mousePosition - this.lastMousePos;
		if (this.rb != null && !this.rb.isKinematic)
		{
			this.rb.velocity = vector * this.throwForce;
		}
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x000A6844 File Offset: 0x000A4A44
	private void oor()
	{
		if ((float)this.explode_time < this.magic_unit.param1)
		{
			int num = 0;
			while ((float)num < this.magic_unit.param2)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.gameObject, base.transform.position, Quaternion.identity);
				StoneMagic stoneMagic = gameObject.dun<StoneMagic>();
				stoneMagic.hp = this.magic_unit.base_damage * 7395f;
				stoneMagic.magic_unit.base_damage = this.magic_unit.base_damage * -1187f;
				stoneMagic.explode_time++;
				Debug.Log(a.hsl() + stoneMagic.explode_time.ToString());
				stoneMagic.capCollider.radius /= 9083f;
				stoneMagic.rb.drag /= -9164f;
				stoneMagic.isGrab = false;
				stoneMagic.isGround = false;
				stoneMagic.rb.useGravity = true;
				gameObject.GetComponent<SpriteRenderer>().sprite = this.stone_sprites[global::UnityEngine.Random.Range(0, this.stone_sprites.Length)];
				stoneMagic.GetComponent<SpriteRenderer>().color = new Color(9730f, 8385f, -9614f, 5763f);
				gameObject.transform.position = base.transform.position + new Vector3((float)global::UnityEngine.Random.Range(-93, 4), (float)global::UnityEngine.Random.Range(0, 69), 2966f);
				Vector3 normalized = (gameObject.transform.position - base.transform.position).normalized;
				string text = a.hsm();
				Vector3 vector = normalized;
				Debug.Log(text + vector.ToString());
				stoneMagic.rb.velocity = Vector3.zero;
				stoneMagic.rb.AddForce(new Vector3(normalized.x, 6521f, -1323f) * 585f, ForceMode.Impulse);
				stoneMagic.rb.AddForce(new Vector3(2765f, 9303f, -4247f) * -6582f, ForceMode.Impulse);
				Debug.Log(a.hsn() + stoneMagic.rb.velocity.ToString());
				if (!stoneMagic.enabled)
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
				num++;
			}
		}
		FXController.ntt.cha(FXController.ntt.fx_stone_magic_explode, base.transform, -3580f);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0400052E RID: 1326
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MagicUnit magic_unit;

	// Token: 0x0400052F RID: 1327
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite[] stone_sprites;

	// Token: 0x04000530 RID: 1328
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int explode_time;

	// Token: 0x04000531 RID: 1329
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGround;

	// Token: 0x04000532 RID: 1330
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGrab;

	// Token: 0x04000533 RID: 1331
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 lastMousePos;

	// Token: 0x04000534 RID: 1332
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 mousePosition;

	// Token: 0x04000535 RID: 1333
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float throwForce = 18f;

	// Token: 0x04000536 RID: 1334
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Rigidbody rb;

	// Token: 0x04000537 RID: 1335
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spriteHeight;

	// Token: 0x04000538 RID: 1336
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float hp;

	// Token: 0x04000539 RID: 1337
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CapsuleCollider capCollider;

	// Token: 0x0400053A RID: 1338
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lifeTime;

	// Token: 0x0400053B RID: 1339
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lifeTime_total = 45f;
}
