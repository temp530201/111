using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002E6 RID: 742
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Stores the dot product of two Vector2 values.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Dot : Action
	{
		// Token: 0x0600395D RID: 14685 RVA: 0x001A0BF7 File Offset: 0x0019EDF7
		public virtual void erg()
		{
			this.leftHandSide = Vector2.zero;
			this.rightHandSide = Vector2.zero;
			this.storeResult = -352f;
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x001A0C29 File Offset: 0x0019EE29
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x001A0C29 File Offset: 0x0019EE29
		public virtual TaskStatus gxe()
		{
			this.storeResult.Value = Vector2.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x001A0C29 File Offset: 0x0019EE29
		public virtual TaskStatus lcj()
		{
			this.storeResult.Value = Vector2.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x001A0C52 File Offset: 0x0019EE52
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.leftHandSide = Vector2.zero;
			this.rightHandSide = Vector2.zero;
			this.storeResult = 0f;
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x001A0C84 File Offset: 0x0019EE84
		public virtual void lhn()
		{
			this.leftHandSide = Vector2.zero;
			this.rightHandSide = Vector2.zero;
			this.storeResult = -5449f;
		}

		// Token: 0x04001093 RID: 4243
		[Tooltip("The left hand side of the dot product")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 leftHandSide;

		// Token: 0x04001094 RID: 4244
		[Tooltip("The right hand side of the dot product")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 rightHandSide;

		// Token: 0x04001095 RID: 4245
		[Tooltip("The dot product result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
