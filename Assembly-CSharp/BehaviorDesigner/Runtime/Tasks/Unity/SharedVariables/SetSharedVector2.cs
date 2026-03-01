using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000349 RID: 841
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedVector2 variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedVector2 : Action
	{
		// Token: 0x06003C87 RID: 15495 RVA: 0x001A7770 File Offset: 0x001A5970
		public virtual void cmt()
		{
			this.targetValue = Vector2.zero;
			this.targetVariable = Vector2.zero;
		}

		// Token: 0x06003C88 RID: 15496 RVA: 0x001A7770 File Offset: 0x001A5970
		public virtual void dtx()
		{
			this.targetValue = Vector2.zero;
			this.targetVariable = Vector2.zero;
		}

		// Token: 0x06003C8A RID: 15498 RVA: 0x001A7792 File Offset: 0x001A5992
		public virtual TaskStatus oro()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x001A7792 File Offset: 0x001A5992
		public virtual TaskStatus dtm()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x001A7792 File Offset: 0x001A5992
		public virtual TaskStatus ccz()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x001A7770 File Offset: 0x001A5970
		public virtual void eib()
		{
			this.targetValue = Vector2.zero;
			this.targetVariable = Vector2.zero;
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x001A7770 File Offset: 0x001A5970
		public virtual void jkf()
		{
			this.targetValue = Vector2.zero;
			this.targetVariable = Vector2.zero;
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x001A7770 File Offset: 0x001A5970
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = Vector2.zero;
			this.targetVariable = Vector2.zero;
		}

		// Token: 0x06003C90 RID: 15504 RVA: 0x001A7792 File Offset: 0x001A5992
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040011C1 RID: 4545
		[Tooltip("The value to set the SharedVector2 to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 targetValue;

		// Token: 0x040011C2 RID: 4546
		[RequiredField]
		[Tooltip("The SharedVector2 to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 targetVariable;
	}
}
