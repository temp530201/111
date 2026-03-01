using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics2D
{
	// Token: 0x020003A5 RID: 933
	[TaskCategory("Unity/Physics2D")]
	[TaskDescription("Returns success if there is any collider intersecting the line between start and end")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Linecast : Action
	{
		// Token: 0x06003FD9 RID: 16345 RVA: 0x001AEB3F File Offset: 0x001ACD3F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.startPosition = Vector2.zero;
			this.endPosition = Vector2.zero;
			this.layerMask = -1;
		}

		// Token: 0x06003FDA RID: 16346 RVA: 0x001AEB6D File Offset: 0x001ACD6D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Physics2D.Linecast(this.startPosition.Value, this.endPosition.Value, this.layerMask))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x001AEB3F File Offset: 0x001ACD3F
		public virtual void baw()
		{
			this.startPosition = Vector2.zero;
			this.endPosition = Vector2.zero;
			this.layerMask = -1;
		}

		// Token: 0x06003FDD RID: 16349 RVA: 0x001AEB6D File Offset: 0x001ACD6D
		public virtual TaskStatus ood()
		{
			if (!Physics2D.Linecast(this.startPosition.Value, this.endPosition.Value, this.layerMask))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001308 RID: 4872
		[Tooltip("The starting position of the linecast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 startPosition;

		// Token: 0x04001309 RID: 4873
		[Tooltip("The ending position of the linecast.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 endPosition;

		// Token: 0x0400130A RID: 4874
		[Tooltip("Selectively ignore colliders.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask layerMask = -1;
	}
}
