using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBehaviour
{
	// Token: 0x02000447 RID: 1095
	[TaskCategory("Unity/Behaviour")]
	[TaskDescription("Stores the enabled state of the object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetEnabled : Action
	{
		// Token: 0x0600453B RID: 17723 RVA: 0x001BB9AB File Offset: 0x001B9BAB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedObject == null)
			{
				Debug.LogWarning(a.yen());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.specifiedObject.Value.enabled;
			return TaskStatus.Success;
		}

		// Token: 0x0600453C RID: 17724 RVA: 0x001BB9DD File Offset: 0x001B9BDD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.specifiedObject.Value = null;
			this.storeValue = false;
		}

		// Token: 0x0600453D RID: 17725 RVA: 0x001BB9F7 File Offset: 0x001B9BF7
		public virtual TaskStatus ctn()
		{
			if (this.specifiedObject == null)
			{
				Debug.LogWarning(a.yhp());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.specifiedObject.Value.enabled;
			return TaskStatus.Success;
		}

		// Token: 0x0600453E RID: 17726 RVA: 0x001BB9DD File Offset: 0x001B9BDD
		public virtual void cal()
		{
			this.specifiedObject.Value = null;
			this.storeValue = false;
		}

		// Token: 0x0600453F RID: 17727 RVA: 0x001BB9DD File Offset: 0x001B9BDD
		public virtual void fmz()
		{
			this.specifiedObject.Value = null;
			this.storeValue = false;
		}

		// Token: 0x06004540 RID: 17728 RVA: 0x001BBA29 File Offset: 0x001B9C29
		public virtual TaskStatus oog()
		{
			if (this.specifiedObject == null)
			{
				Debug.LogWarning(a.yhq());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.specifiedObject.Value.enabled;
			return TaskStatus.Success;
		}

		// Token: 0x04001540 RID: 5440
		[Tooltip("The Behavior to use")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBehaviour specifiedObject;

		// Token: 0x04001541 RID: 5441
		[Tooltip("The enabled/disabled state")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;
	}
}
