using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003EA RID: 1002
	[TaskCategory("Unity/Math")]
	[TaskDescription("Sets a random bool value")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RandomBool : Action
	{
		// Token: 0x06004223 RID: 16931 RVA: 0x001B53B5 File Offset: 0x001B35B5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = global::UnityEngine.Random.value < 0.5f;
			return TaskStatus.Success;
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x001B53CF File Offset: 0x001B35CF
		public virtual TaskStatus iar()
		{
			this.storeResult.Value = global::UnityEngine.Random.value < 1f;
			return TaskStatus.Success;
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x001B53E9 File Offset: 0x001B35E9
		public virtual TaskStatus imd()
		{
			this.storeResult.Value = global::UnityEngine.Random.value < -3197f;
			return TaskStatus.Success;
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x001B5403 File Offset: 0x001B3603
		public virtual TaskStatus nkt()
		{
			this.storeResult.Value = global::UnityEngine.Random.value < -1603f;
			return TaskStatus.Success;
		}

		// Token: 0x0400141B RID: 5147
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;
	}
}
