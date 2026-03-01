using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200010C RID: 268
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class InteractObject : MonoBehaviour
{
	// Token: 0x06001431 RID: 5169 RVA: 0x000B3995 File Offset: 0x000B1B95
	public virtual void ljo(HeroManager a)
	{
		this.isInteracting = true;
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x000B3995 File Offset: 0x000B1B95
	public virtual void ciz(HeroManager a)
	{
		this.isInteracting = true;
	}

	// Token: 0x0400062E RID: 1582
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isInteractable = true;

	// Token: 0x0400062F RID: 1583
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isInteracting;

	// Token: 0x04000630 RID: 1584
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isFinished;
}
