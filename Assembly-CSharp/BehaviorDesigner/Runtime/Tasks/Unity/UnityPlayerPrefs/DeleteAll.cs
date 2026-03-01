using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x0200039A RID: 922
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Deletes all entries from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class DeleteAll : Action
	{
		// Token: 0x06003F90 RID: 16272 RVA: 0x001AE2F3 File Offset: 0x001AC4F3
		public virtual TaskStatus mwh()
		{
			PlayerPrefs.DeleteAll();
			return TaskStatus.Success;
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x001AE2F3 File Offset: 0x001AC4F3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.DeleteAll();
			return TaskStatus.Success;
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x001AE2F3 File Offset: 0x001AC4F3
		public virtual TaskStatus @do()
		{
			PlayerPrefs.DeleteAll();
			return TaskStatus.Success;
		}
	}
}
