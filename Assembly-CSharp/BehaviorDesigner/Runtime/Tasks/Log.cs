using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200029F RID: 671
	[TaskDescription("Log is a simple task which will output the specified text and return success. It can be used for debugging.")]
	[TaskIcon("{SkinColor}LogIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Log : Action
	{
		// Token: 0x060035CF RID: 13775 RVA: 0x00197DA0 File Offset: 0x00195FA0
		public virtual void cas()
		{
			this.text = a.xkq();
			this.logError = false;
			this.logTime = false;
		}

		// Token: 0x060035D0 RID: 13776 RVA: 0x00197DCC File Offset: 0x00195FCC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.logError.Value)
			{
				Debug.LogError(this.logTime.Value ? string.Format(a.xkr(), Time.time, this.text) : this.text);
			}
			else
			{
				Debug.Log(this.logTime.Value ? string.Format(a.xkr(), Time.time, this.text) : this.text);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x00197E5C File Offset: 0x0019605C
		public virtual TaskStatus jhz()
		{
			if (this.logError.Value)
			{
				Debug.LogError(this.logTime.Value ? string.Format(a.xks(), Time.time, this.text) : this.text);
			}
			else
			{
				Debug.Log(this.logTime.Value ? string.Format(a.xkt(), Time.time, this.text) : this.text);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x00197EEB File Offset: 0x001960EB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.text = a.s();
			this.logError = false;
			this.logTime = false;
		}

		// Token: 0x060035D4 RID: 13780 RVA: 0x00197F18 File Offset: 0x00196118
		public virtual TaskStatus kqs()
		{
			if (this.logError.Value)
			{
				Debug.LogError(this.logTime.Value ? string.Format(a.xku(), Time.time, this.text) : this.text);
			}
			else
			{
				Debug.Log(this.logTime.Value ? string.Format(a.xkv(), Time.time, this.text) : this.text);
			}
			return TaskStatus.Success;
		}

		// Token: 0x04000FAD RID: 4013
		[Tooltip("Text to output to the log")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString text;

		// Token: 0x04000FAE RID: 4014
		[Tooltip("Is this text an error?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool logError;

		// Token: 0x04000FAF RID: 4015
		[Tooltip("Should the time be included in the log message?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool logTime;
	}
}
