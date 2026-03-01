using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E9 RID: 1001
	[TaskCategory("Unity/Math")]
	[TaskDescription("Lerp the angle by an amount.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class LerpAngle : Action
	{
		// Token: 0x0600421D RID: 16925 RVA: 0x001B5334 File Offset: 0x001B3534
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromValue = 0f;
			this.toValue = 0f;
			this.lerpAmount = 0f;
			this.storeResult = 0f;
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x001B5381 File Offset: 0x001B3581
		public virtual TaskStatus knv()
		{
			this.storeResult.Value = Mathf.LerpAngle(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x001B5381 File Offset: 0x001B3581
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Mathf.LerpAngle(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004221 RID: 16929 RVA: 0x001B5381 File Offset: 0x001B3581
		public virtual TaskStatus jpb()
		{
			this.storeResult.Value = Mathf.LerpAngle(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004222 RID: 16930 RVA: 0x001B5381 File Offset: 0x001B3581
		public virtual TaskStatus ibs()
		{
			this.storeResult.Value = Mathf.LerpAngle(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x04001417 RID: 5143
		[Tooltip("The from value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat fromValue;

		// Token: 0x04001418 RID: 5144
		[Tooltip("The to value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat toValue;

		// Token: 0x04001419 RID: 5145
		[Tooltip("The amount to lerp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat lerpAmount;

		// Token: 0x0400141A RID: 5146
		[Tooltip("The lerp resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
