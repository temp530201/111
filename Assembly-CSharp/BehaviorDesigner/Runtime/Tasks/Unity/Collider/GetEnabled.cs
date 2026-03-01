using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Collider
{
	// Token: 0x02000424 RID: 1060
	[TaskCategory("Unity/Collider")]
	[TaskDescription("Stores the enabled state of the collider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetEnabled : Action
	{
		// Token: 0x060043F4 RID: 17396 RVA: 0x001B88A7 File Offset: 0x001B6AA7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.specifiedCollider.Value = null;
			this.storeValue = false;
		}

		// Token: 0x060043F6 RID: 17398 RVA: 0x001B88C1 File Offset: 0x001B6AC1
		public virtual TaskStatus ky()
		{
			if (this.specifiedCollider == null)
			{
				Debug.LogWarning(a.yem());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.specifiedCollider.Value.enabled;
			return TaskStatus.Success;
		}

		// Token: 0x060043F7 RID: 17399 RVA: 0x001B88F3 File Offset: 0x001B6AF3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedCollider == null)
			{
				Debug.LogWarning(a.yen());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.specifiedCollider.Value.enabled;
			return TaskStatus.Success;
		}

		// Token: 0x040014B9 RID: 5305
		[Tooltip("The Collider to use")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedCollider specifiedCollider;

		// Token: 0x040014BA RID: 5306
		[Tooltip("The enabled/disabled state")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;
	}
}
