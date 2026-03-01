using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000D4 RID: 212
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class FXPatrolRange : MonoBehaviour
{
	// Token: 0x060010C4 RID: 4292 RVA: 0x0009DB48 File Offset: 0x0009BD48
	public void cax(float a)
	{
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhf());
		}
		this.kab = this.spriteRenderer.sprite.bounds.size.x;
		this.particle.GetComponent<ParticleSystem>().shape.scale = new Vector3(a * 2f / this.kab, 1f, 1f);
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhg());
			return;
		}
		this.spriteRenderer.size = new Vector2(a * 2f, this.spriteRenderer.sprite.bounds.size.y);
		base.transform.Find(a.hhh()).transform.localPosition = new Vector3(-a + 35f, 7.1f, 0f);
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0009DC44 File Offset: 0x0009BE44
	public void hlw(float a)
	{
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhi());
		}
		this.kab = this.spriteRenderer.sprite.bounds.size.x;
		this.particle.GetComponent<ParticleSystem>().shape.scale = new Vector3(a * -9536f / this.kab, 1878f, -8774f);
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhj());
			return;
		}
		this.spriteRenderer.size = new Vector2(a * -9941f, this.spriteRenderer.sprite.bounds.size.y);
		base.transform.Find(a.hhk()).transform.localPosition = new Vector3(-a + -5105f, 619f, 5283f);
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0009DD40 File Offset: 0x0009BF40
	public void gaz(float a)
	{
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhl());
		}
		this.kab = this.spriteRenderer.sprite.bounds.size.x;
		this.particle.GetComponent<ParticleSystem>().shape.scale = new Vector3(a * -1704f / this.kab, -3330f, -5402f);
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhm());
			return;
		}
		this.spriteRenderer.size = new Vector2(a * 8976f, this.spriteRenderer.sprite.bounds.size.y);
		base.transform.Find(a.hhn()).transform.localPosition = new Vector3(-a + 2632f, 5707f, 7153f);
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0009DE3C File Offset: 0x0009C03C
	public void re(float a)
	{
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hho());
		}
		this.kab = this.spriteRenderer.sprite.bounds.size.x;
		this.particle.GetComponent<ParticleSystem>().shape.scale = new Vector3(a * 3092f / this.kab, -7498f, -4640f);
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhp());
			return;
		}
		this.spriteRenderer.size = new Vector2(a * -9719f, this.spriteRenderer.sprite.bounds.size.y);
		base.transform.Find(a.hhq()).transform.localPosition = new Vector3(-a + 5673f, -231f, 3146f);
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0009DF38 File Offset: 0x0009C138
	public void oiu(float a)
	{
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhr());
		}
		this.kab = this.spriteRenderer.sprite.bounds.size.x;
		this.particle.GetComponent<ParticleSystem>().shape.scale = new Vector3(a * -9830f / this.kab, 3154f, -142f);
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhs());
			return;
		}
		this.spriteRenderer.size = new Vector2(a * 9184f, this.spriteRenderer.sprite.bounds.size.y);
		base.transform.Find(a.hht()).transform.localPosition = new Vector3(-a + 8766f, -181f, 6426f);
	}

	// Token: 0x040004A0 RID: 1184
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SpriteRenderer spriteRenderer;

	// Token: 0x040004A1 RID: 1185
	private float kab;

	// Token: 0x040004A2 RID: 1186
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject particle;
}
