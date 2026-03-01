using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Collider
{
	// Token: 0x02000425 RID: 1061
	[TaskCategory("Unity/Collider")]
	[TaskDescription("Enables/Disables the collider. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetEnabled : Action
	{
		// Token: 0x060043F8 RID: 17400 RVA: 0x001B8925 File Offset: 0x001B6B25
		public virtual void kiy()
		{
			this.specifiedCollider.Value = null;
			this.enabled = false;
		}

		// Token: 0x060043F9 RID: 17401 RVA: 0x001B8925 File Offset: 0x001B6B25
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.specifiedCollider.Value = null;
			this.enabled = false;
		}

		// Token: 0x060043FA RID: 17402 RVA: 0x001B893F File Offset: 0x001B6B3F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedCollider == null)
			{
				Debug.LogWarning(a.yeo());
				return TaskStatus.Failure;
			}
			this.specifiedCollider.Value.enabled = this.enabled.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040014BB RID: 5307
		[Tooltip("The Behavior to use")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedCollider specifiedCollider;

		// Token: 0x040014BC RID: 5308
		[Tooltip("The enabled/disabled state")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool enabled;
	}
}
