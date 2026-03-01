using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug
{
	// Token: 0x02000420 RID: 1056
	[TaskCategory("Unity/Debug")]
	[TaskDescription("Draws a debug line")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class DrawLine : Action
	{
		// Token: 0x060043D2 RID: 17362 RVA: 0x001B8300 File Offset: 0x001B6500
		public virtual TaskStatus dxu()
		{
			Debug.DrawLine(this.start.Value, this.end.Value, this.color.Value, this.duration.Value, this.depthTest.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043D3 RID: 17363 RVA: 0x001B8340 File Offset: 0x001B6540
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.start = Vector3.zero;
			this.end = Vector3.zero;
			this.color = Color.white;
			this.duration = 0f;
			this.depthTest = true;
		}

		// Token: 0x060043D5 RID: 17365 RVA: 0x001B8300 File Offset: 0x001B6500
		public virtual TaskStatus jzr()
		{
			Debug.DrawLine(this.start.Value, this.end.Value, this.color.Value, this.duration.Value, this.depthTest.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043D6 RID: 17366 RVA: 0x001B8300 File Offset: 0x001B6500
		public virtual TaskStatus jvb()
		{
			Debug.DrawLine(this.start.Value, this.end.Value, this.color.Value, this.duration.Value, this.depthTest.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043D7 RID: 17367 RVA: 0x001B8300 File Offset: 0x001B6500
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Debug.DrawLine(this.start.Value, this.end.Value, this.color.Value, this.duration.Value, this.depthTest.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040014AA RID: 5290
		[Tooltip("The start position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 start;

		// Token: 0x040014AB RID: 5291
		[Tooltip("The end position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 end;

		// Token: 0x040014AC RID: 5292
		[Tooltip("The color")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor color = Color.white;

		// Token: 0x040014AD RID: 5293
		[Tooltip("Duration the line will be visible for in seconds.\nDefault: 0 means 1 frame.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat duration;

		// Token: 0x040014AE RID: 5294
		[Tooltip("Whether the line should show through world geometry.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool depthTest = true;
	}
}
