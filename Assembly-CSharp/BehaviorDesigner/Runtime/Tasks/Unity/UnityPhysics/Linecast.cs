using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics
{
	// Token: 0x020003A7 RID: 935
	[TaskCategory("Unity/Physics")]
	[TaskDescription("Returns success if there is any collider intersecting the line between start and end")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Linecast : Action
	{
		// Token: 0x06003FE6 RID: 16358 RVA: 0x001AEFD7 File Offset: 0x001AD1D7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.startPosition = Vector3.zero;
			this.endPosition = Vector3.zero;
			this.layerMask = -1;
		}

		// Token: 0x06003FE7 RID: 16359 RVA: 0x001AF005 File Offset: 0x001AD205
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Physics.Linecast(this.startPosition.Value, this.endPosition.Value, this.layerMask))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x001AEFD7 File Offset: 0x001AD1D7
		public virtual void nsv()
		{
			this.startPosition = Vector3.zero;
			this.endPosition = Vector3.zero;
			this.layerMask = -1;
		}

		// Token: 0x06003FE9 RID: 16361 RVA: 0x001AF005 File Offset: 0x001AD205
		public virtual TaskStatus nnc()
		{
			if (!Physics.Linecast(this.startPosition.Value, this.endPosition.Value, this.layerMask))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003FEB RID: 16363 RVA: 0x001AEFD7 File Offset: 0x001AD1D7
		public virtual void hhp()
		{
			this.startPosition = Vector3.zero;
			this.endPosition = Vector3.zero;
			this.layerMask = -1;
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x001AF005 File Offset: 0x001AD205
		public virtual TaskStatus ktq()
		{
			if (!Physics.Linecast(this.startPosition.Value, this.endPosition.Value, this.layerMask))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001315 RID: 4885
		[Tooltip("The starting position of the linecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 startPosition;

		// Token: 0x04001316 RID: 4886
		[Tooltip("The ending position of the linecast")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 endPosition;

		// Token: 0x04001317 RID: 4887
		[Tooltip("Selectively ignore colliders.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask layerMask = -1;
	}
}
