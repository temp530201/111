using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000D5 RID: 213
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class FXUIMagicField : MonoBehaviour
{
	// Token: 0x060010CB RID: 4299 RVA: 0x0009E034 File Offset: 0x0009C234
	public void cay(float a)
	{
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhf());
		}
		this.kac = this.spriteRenderer.sprite.bounds.size.x;
		ParticleSystem component = this.particle.GetComponent<ParticleSystem>();
		component.shape.scale = new Vector3(a * 2f / this.kac, 1f, 1f);
		if (this.spriteRenderer == null)
		{
			Debug.LogError(a.hhg());
			return;
		}
		this.spriteRenderer.size = new Vector2(a * 2f, this.spriteRenderer.sprite.bounds.size.y);
		component.gameObject.SetActive(true);
	}

	// Token: 0x040004A3 RID: 1187
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SpriteRenderer spriteRenderer;

	// Token: 0x040004A4 RID: 1188
	private float kac;

	// Token: 0x040004A5 RID: 1189
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject particle;
}
