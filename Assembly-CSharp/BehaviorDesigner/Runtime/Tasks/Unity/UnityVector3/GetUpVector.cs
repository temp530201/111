using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D8 RID: 728
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Stores the up vector value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetUpVector : Action
	{
		// Token: 0x06003907 RID: 14599 RVA: 0x0019FD0C File Offset: 0x0019DF0C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.up;
			return TaskStatus.Success;
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x0019FD0C File Offset: 0x0019DF0C
		public virtual TaskStatus ctz()
		{
			this.storeResult.Value = Vector3.up;
			return TaskStatus.Success;
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x0019FD1F File Offset: 0x0019DF1F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x0019FD0C File Offset: 0x0019DF0C
		public virtual TaskStatus hgb()
		{
			this.storeResult.Value = Vector3.up;
			return TaskStatus.Success;
		}

		// Token: 0x04001066 RID: 4198
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
