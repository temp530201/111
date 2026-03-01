using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000321 RID: 801
	[TaskCategory("Unity/String")]
	[TaskDescription("Stores a string with the specified format.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Format : Action
	{
		// Token: 0x06003B71 RID: 15217 RVA: 0x001A57FA File Offset: 0x001A39FA
		public virtual void bbq()
		{
			this.format = a.xsi();
			this.variables = null;
			this.storeResult = null;
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x001A581A File Offset: 0x001A3A1A
		public virtual void jou()
		{
			this.variableValues = new object[this.variables.Length];
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x001A582F File Offset: 0x001A3A2F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.format = a.s();
			this.variables = null;
			this.storeResult = null;
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x001A5850 File Offset: 0x001A3A50
		public virtual TaskStatus hjp()
		{
			for (int i = 0; i < this.variableValues.Length; i++)
			{
				this.variableValues[i] = this.variables[i].Value.value.GetValue();
			}
			try
			{
				this.storeResult.Value = string.Format(this.format.Value, this.variableValues);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x001A58D4 File Offset: 0x001A3AD4
		public virtual void rj()
		{
			this.format = a.xsj();
			this.variables = null;
			this.storeResult = null;
		}

		// Token: 0x06003B77 RID: 15223 RVA: 0x001A58F4 File Offset: 0x001A3AF4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.variableValues.Length; i++)
			{
				this.variableValues[i] = this.variables[i].Value.value.GetValue();
			}
			try
			{
				this.storeResult.Value = string.Format(this.format.Value, this.variableValues);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B78 RID: 15224 RVA: 0x001A5978 File Offset: 0x001A3B78
		public virtual void hdp()
		{
			this.format = a.xsk();
			this.variables = null;
			this.storeResult = null;
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x001A581A File Offset: 0x001A3A1A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.variableValues = new object[this.variables.Length];
		}

		// Token: 0x04001163 RID: 4451
		[Tooltip("The format of the string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString format;

		// Token: 0x04001164 RID: 4452
		[Tooltip("Any variables to appear in the string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGenericVariable[] variables;

		// Token: 0x04001165 RID: 4453
		[Tooltip("The result of the format")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeResult;

		// Token: 0x04001166 RID: 4454
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private object[] variableValues;
	}
}
