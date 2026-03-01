using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000477 RID: 1143
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Converts the state name to its corresponding hash code. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetStringToHash : Action
	{
		// Token: 0x06004702 RID: 18178 RVA: 0x001C02FD File Offset: 0x001BE4FD
		public virtual void gwx()
		{
			this.stateName = a.yll();
			this.storeValue = 0;
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x001C031B File Offset: 0x001BE51B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.stateName = a.s();
			this.storeValue = 0;
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x001C0339 File Offset: 0x001BE539
		public virtual void gpb()
		{
			this.stateName = a.ylm();
			this.storeValue = 0;
		}

		// Token: 0x06004705 RID: 18181 RVA: 0x001C0357 File Offset: 0x001BE557
		public virtual void ebi()
		{
			this.stateName = a.yln();
			this.storeValue = 0;
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x001C0375 File Offset: 0x001BE575
		public virtual void bnn()
		{
			this.stateName = a.ylo();
			this.storeValue = 0;
		}

		// Token: 0x06004707 RID: 18183 RVA: 0x001C0393 File Offset: 0x001BE593
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = Animator.StringToHash(this.stateName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040015FD RID: 5629
		[Tooltip("The name of the state to convert to a hash code")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString stateName;

		// Token: 0x040015FE RID: 5630
		[Tooltip("The hash value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeValue;
	}
}
