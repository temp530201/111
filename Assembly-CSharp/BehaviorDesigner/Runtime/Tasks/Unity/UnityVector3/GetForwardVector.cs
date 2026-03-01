using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D4 RID: 724
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Stores the forward vector value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetForwardVector : Action
	{
		// Token: 0x060038F3 RID: 14579 RVA: 0x0019FBDD File Offset: 0x0019DDDD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.forward;
			return TaskStatus.Success;
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x0019FBDD File Offset: 0x0019DDDD
		public virtual TaskStatus gsk()
		{
			this.storeResult.Value = Vector3.forward;
			return TaskStatus.Success;
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x0019FBF0 File Offset: 0x0019DDF0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x0019FBDD File Offset: 0x0019DDDD
		public virtual TaskStatus kvs()
		{
			this.storeResult.Value = Vector3.forward;
			return TaskStatus.Success;
		}

		// Token: 0x04001060 RID: 4192
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
