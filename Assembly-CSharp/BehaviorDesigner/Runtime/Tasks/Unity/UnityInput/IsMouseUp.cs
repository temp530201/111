using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x02000410 RID: 1040
	[TaskCategory("Unity/Input")]
	[TaskDescription("Returns success when the specified mouse button is pressed.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsMouseUp : Conditional
	{
		// Token: 0x06004365 RID: 17253 RVA: 0x001B7A98 File Offset: 0x001B5C98
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Input.GetMouseButtonUp(this.buttonIndex.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004366 RID: 17254 RVA: 0x001B7A98 File Offset: 0x001B5C98
		public virtual TaskStatus biz()
		{
			if (!Input.GetMouseButtonUp(this.buttonIndex.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004367 RID: 17255 RVA: 0x001B7AAF File Offset: 0x001B5CAF
		public virtual void gyv()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x06004368 RID: 17256 RVA: 0x001B7AAF File Offset: 0x001B5CAF
		public virtual void jcg()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x0600436A RID: 17258 RVA: 0x001B7AAF File Offset: 0x001B5CAF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x0600436B RID: 17259 RVA: 0x001B7AAF File Offset: 0x001B5CAF
		public virtual void coa()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x001B7AAF File Offset: 0x001B5CAF
		public virtual void kyu()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x04001489 RID: 5257
		[Tooltip("The button index")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt buttonIndex;
	}
}
