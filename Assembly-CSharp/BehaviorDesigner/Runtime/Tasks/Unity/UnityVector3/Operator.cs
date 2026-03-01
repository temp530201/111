using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002DF RID: 735
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Performs a math operation on two Vector3s: Add, Subtract, Multiply, Divide, Min, or Max.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Operator : Action
	{
		// Token: 0x0600393F RID: 14655 RVA: 0x001A046C File Offset: 0x0019E66C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector3.Value + this.secondVector3.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector3.Value - this.secondVector3.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector3.Scale(this.firstVector3.Value, this.secondVector3.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003940 RID: 14656 RVA: 0x001A050C File Offset: 0x0019E70C
		public virtual TaskStatus ikb()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector3.Value + this.secondVector3.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector3.Value - this.secondVector3.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector3.Scale(this.firstVector3.Value, this.secondVector3.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003941 RID: 14657 RVA: 0x001A05AB File Offset: 0x0019E7AB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.operation = Operator.Operation.Add;
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x06003943 RID: 14659 RVA: 0x001A05E4 File Offset: 0x0019E7E4
		public virtual TaskStatus ish()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector3.Value + this.secondVector3.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector3.Value - this.secondVector3.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector3.Scale(this.firstVector3.Value, this.secondVector3.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x001A05AB File Offset: 0x0019E7AB
		public virtual void kjh()
		{
			this.operation = Operator.Operation.Add;
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0400107A RID: 4218
		[Tooltip("The operation to perform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Operator.Operation operation;

		// Token: 0x0400107B RID: 4219
		[Tooltip("The first Vector3")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 firstVector3;

		// Token: 0x0400107C RID: 4220
		[Tooltip("The second Vector3")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 secondVector3;

		// Token: 0x0400107D RID: 4221
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;

		// Token: 0x020002E0 RID: 736
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum Operation
		{
			// Token: 0x0400107F RID: 4223
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Add,
			// Token: 0x04001080 RID: 4224
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Subtract,
			// Token: 0x04001081 RID: 4225
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Scale
		}
	}
}
