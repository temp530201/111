using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E8 RID: 1000
	[TaskCategory("Unity/Math")]
	[TaskDescription("Lerp the float by an amount.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Lerp : Action
	{
		// Token: 0x06004216 RID: 16918 RVA: 0x001B520E File Offset: 0x001B340E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Mathf.Lerp(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x001B5244 File Offset: 0x001B3444
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromValue = 0f;
			this.toValue = 0f;
			this.lerpAmount = 0f;
			this.storeResult = 0f;
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x001B520E File Offset: 0x001B340E
		public virtual TaskStatus lsy()
		{
			this.storeResult.Value = Mathf.Lerp(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x001B520E File Offset: 0x001B340E
		public virtual TaskStatus mfg()
		{
			this.storeResult.Value = Mathf.Lerp(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x001B5294 File Offset: 0x001B3494
		public virtual void ogc()
		{
			this.fromValue = -8408f;
			this.toValue = -4337f;
			this.lerpAmount = -4327f;
			this.storeResult = 4145f;
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x001B52E4 File Offset: 0x001B34E4
		public virtual void dze()
		{
			this.fromValue = 3119f;
			this.toValue = 5613f;
			this.lerpAmount = -8544f;
			this.storeResult = 9259f;
		}

		// Token: 0x04001413 RID: 5139
		[Tooltip("The from value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat fromValue;

		// Token: 0x04001414 RID: 5140
		[Tooltip("The to value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat toValue;

		// Token: 0x04001415 RID: 5141
		[Tooltip("The amount to lerp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat lerpAmount;

		// Token: 0x04001416 RID: 5142
		[Tooltip("The lerp resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
