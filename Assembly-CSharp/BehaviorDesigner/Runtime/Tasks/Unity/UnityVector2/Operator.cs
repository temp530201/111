using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002F1 RID: 753
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Performs a math operation on two Vector2s: Add, Subtract, Multiply, Divide, Min, or Max.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Operator : Action
	{
		// Token: 0x060039AA RID: 14762 RVA: 0x001A13F8 File Offset: 0x0019F5F8
		public virtual void iie()
		{
			this.operation = Operator.Operation.Add;
			this.firstVector2 = Vector2.zero;
			this.secondVector2 = Vector2.zero;
			this.storeResult = Vector2.zero;
		}

		// Token: 0x060039AB RID: 14763 RVA: 0x001A1434 File Offset: 0x0019F634
		public virtual TaskStatus jfk()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector2.Value + this.secondVector2.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector2.Value - this.secondVector2.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector2.Scale(this.firstVector2.Value, this.secondVector2.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060039AC RID: 14764 RVA: 0x001A14D4 File Offset: 0x0019F6D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector2.Value + this.secondVector2.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector2.Value - this.secondVector2.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector2.Scale(this.firstVector2.Value, this.secondVector2.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060039AE RID: 14766 RVA: 0x001A1574 File Offset: 0x0019F774
		public virtual TaskStatus ogm()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector2.Value + this.secondVector2.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector2.Value - this.secondVector2.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector2.Scale(this.firstVector2.Value, this.secondVector2.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x001A13F8 File Offset: 0x0019F5F8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.operation = Operator.Operation.Add;
			this.firstVector2 = Vector2.zero;
			this.secondVector2 = Vector2.zero;
			this.storeResult = Vector2.zero;
		}

		// Token: 0x040010AE RID: 4270
		[Tooltip("The operation to perform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Operator.Operation operation;

		// Token: 0x040010AF RID: 4271
		[Tooltip("The first Vector2")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 firstVector2;

		// Token: 0x040010B0 RID: 4272
		[Tooltip("The second Vector2")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 secondVector2;

		// Token: 0x040010B1 RID: 4273
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;

		// Token: 0x020002F2 RID: 754
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum Operation
		{
			// Token: 0x040010B3 RID: 4275
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Add,
			// Token: 0x040010B4 RID: 4276
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Subtract,
			// Token: 0x040010B5 RID: 4277
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Scale
		}
	}
}
