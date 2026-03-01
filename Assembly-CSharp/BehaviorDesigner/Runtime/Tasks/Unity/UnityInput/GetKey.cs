using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x02000408 RID: 1032
	[TaskCategory("Unity/Input")]
	[TaskDescription("Stores the pressed state of the specified key.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetKey : Action
	{
		// Token: 0x06004326 RID: 17190 RVA: 0x001B793C File Offset: 0x001B5B3C
		public virtual void iqq()
		{
			this.key = KeyCode.None;
			this.storeResult = false;
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x001B793C File Offset: 0x001B5B3C
		public virtual void nmz()
		{
			this.key = KeyCode.None;
			this.storeResult = false;
		}

		// Token: 0x06004329 RID: 17193 RVA: 0x001B793C File Offset: 0x001B5B3C
		public virtual void bym()
		{
			this.key = KeyCode.None;
			this.storeResult = false;
		}

		// Token: 0x0600432A RID: 17194 RVA: 0x001B7951 File Offset: 0x001B5B51
		public virtual TaskStatus jeg()
		{
			this.storeResult.Value = Input.GetKey(this.key);
			return TaskStatus.Success;
		}

		// Token: 0x0600432B RID: 17195 RVA: 0x001B793C File Offset: 0x001B5B3C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = KeyCode.None;
			this.storeResult = false;
		}

		// Token: 0x0600432C RID: 17196 RVA: 0x001B7951 File Offset: 0x001B5B51
		public virtual TaskStatus buk()
		{
			this.storeResult.Value = Input.GetKey(this.key);
			return TaskStatus.Success;
		}

		// Token: 0x0600432D RID: 17197 RVA: 0x001B7951 File Offset: 0x001B5B51
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.GetKey(this.key);
			return TaskStatus.Success;
		}

		// Token: 0x0600432E RID: 17198 RVA: 0x001B7951 File Offset: 0x001B5B51
		public virtual TaskStatus nur()
		{
			this.storeResult.Value = Input.GetKey(this.key);
			return TaskStatus.Success;
		}

		// Token: 0x0600432F RID: 17199 RVA: 0x001B793C File Offset: 0x001B5B3C
		public virtual void lnm()
		{
			this.key = KeyCode.None;
			this.storeResult = false;
		}

		// Token: 0x0400147F RID: 5247
		[Tooltip("The key to test.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public KeyCode key;

		// Token: 0x04001480 RID: 5248
		[RequiredField]
		[Tooltip("The stored result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;
	}
}
