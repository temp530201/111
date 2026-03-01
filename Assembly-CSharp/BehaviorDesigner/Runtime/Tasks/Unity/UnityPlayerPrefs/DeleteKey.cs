using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x0200039B RID: 923
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Deletes the specified key from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class DeleteKey : Action
	{
		// Token: 0x06003F94 RID: 16276 RVA: 0x001AE2FB File Offset: 0x001AC4FB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.DeleteKey(this.key.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x001AE30E File Offset: 0x001AC50E
		public virtual void npt()
		{
			this.key = a.xyc();
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x001AE320 File Offset: 0x001AC520
		public virtual void ero()
		{
			this.key = a.xyd();
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x001AE2FB File Offset: 0x001AC4FB
		public virtual TaskStatus fst()
		{
			PlayerPrefs.DeleteKey(this.key.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x001AE332 File Offset: 0x001AC532
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
		}

		// Token: 0x040012EC RID: 4844
		[Tooltip("The key to delete")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;
	}
}
