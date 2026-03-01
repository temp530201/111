using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug
{
	// Token: 0x02000421 RID: 1057
	[TaskCategory("Unity/Debug")]
	[TaskDescription("Draws a debug ray")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class DrawRay : Action
	{
		// Token: 0x060043D8 RID: 17368 RVA: 0x001B83BD File Offset: 0x001B65BD
		public virtual void frh()
		{
			this.start = Vector3.zero;
			this.direction = Vector3.zero;
			this.color = Color.white;
		}

		// Token: 0x060043D9 RID: 17369 RVA: 0x001B83BD File Offset: 0x001B65BD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.start = Vector3.zero;
			this.direction = Vector3.zero;
			this.color = Color.white;
		}

		// Token: 0x060043DA RID: 17370 RVA: 0x001B83EF File Offset: 0x001B65EF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Debug.DrawRay(this.start.Value, this.direction.Value, this.color.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x001B83BD File Offset: 0x001B65BD
		public virtual void cqr()
		{
			this.start = Vector3.zero;
			this.direction = Vector3.zero;
			this.color = Color.white;
		}

		// Token: 0x040014AF RID: 5295
		[Tooltip("The position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 start;

		// Token: 0x040014B0 RID: 5296
		[Tooltip("The direction")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 direction;

		// Token: 0x040014B1 RID: 5297
		[Tooltip("The color")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor color = Color.white;
	}
}
