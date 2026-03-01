using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D7 RID: 727
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Stores the square magnitude of the Vector3.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSqrMagnitude : Action
	{
		// Token: 0x06003903 RID: 14595 RVA: 0x0019FC77 File Offset: 0x0019DE77
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = 0f;
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x0019FC9C File Offset: 0x0019DE9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector3Variable.Value.sqrMagnitude;
			return TaskStatus.Success;
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x0019FCC8 File Offset: 0x0019DEC8
		public virtual void jyw()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = 7910f;
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x0019FCEA File Offset: 0x0019DEEA
		public virtual void jmd()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = 2048f;
		}

		// Token: 0x04001064 RID: 4196
		[Tooltip("The Vector3 to get the square magnitude of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;

		// Token: 0x04001065 RID: 4197
		[Tooltip("The square magnitude of the vector")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
