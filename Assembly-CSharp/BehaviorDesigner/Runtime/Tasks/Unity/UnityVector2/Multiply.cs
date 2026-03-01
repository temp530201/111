using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002EF RID: 751
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Multiply the Vector2 by a float.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Multiply : Action
	{
		// Token: 0x0600399B RID: 14747 RVA: 0x001A125D File Offset: 0x0019F45D
		public virtual TaskStatus dmf()
		{
			this.storeResult.Value = this.vector2Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600399C RID: 14748 RVA: 0x001A125D File Offset: 0x0019F45D
		public virtual TaskStatus bnc()
		{
			this.storeResult.Value = this.vector2Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600399E RID: 14750 RVA: 0x001A1288 File Offset: 0x0019F488
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Variable = (this.storeResult = Vector2.zero);
			this.multiplyBy = 0f;
		}

		// Token: 0x0600399F RID: 14751 RVA: 0x001A12C0 File Offset: 0x0019F4C0
		public virtual void dmy()
		{
			this.vector2Variable = (this.storeResult = Vector2.zero);
			this.multiplyBy = -5670f;
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x001A125D File Offset: 0x0019F45D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x001A125D File Offset: 0x0019F45D
		public virtual TaskStatus ona()
		{
			this.storeResult.Value = this.vector2Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040010A9 RID: 4265
		[Tooltip("The Vector2 to multiply of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;

		// Token: 0x040010AA RID: 4266
		[Tooltip("The value to multiply the Vector2 of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat multiplyBy;

		// Token: 0x040010AB RID: 4267
		[Tooltip("The multiplication resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
