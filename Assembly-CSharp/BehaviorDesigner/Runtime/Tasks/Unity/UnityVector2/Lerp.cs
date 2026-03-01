using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002ED RID: 749
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Lerp the Vector2 by an amount.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Lerp : Action
	{
		// Token: 0x0600398F RID: 14735 RVA: 0x001A1064 File Offset: 0x0019F264
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromVector2 = Vector2.zero;
			this.toVector2 = Vector2.zero;
			this.storeResult = Vector2.zero;
			this.lerpAmount = 0f;
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x001A10B1 File Offset: 0x0019F2B1
		public virtual TaskStatus eey()
		{
			this.storeResult.Value = Vector2.Lerp(this.fromVector2.Value, this.toVector2.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x001A10B1 File Offset: 0x0019F2B1
		public virtual TaskStatus mgf()
		{
			this.storeResult.Value = Vector2.Lerp(this.fromVector2.Value, this.toVector2.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003992 RID: 14738 RVA: 0x001A10B1 File Offset: 0x0019F2B1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.Lerp(this.fromVector2.Value, this.toVector2.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040010A1 RID: 4257
		[Tooltip("The from value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 fromVector2;

		// Token: 0x040010A2 RID: 4258
		[Tooltip("The to value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 toVector2;

		// Token: 0x040010A3 RID: 4259
		[Tooltip("The amount to lerp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat lerpAmount;

		// Token: 0x040010A4 RID: 4260
		[Tooltip("The lerp resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
