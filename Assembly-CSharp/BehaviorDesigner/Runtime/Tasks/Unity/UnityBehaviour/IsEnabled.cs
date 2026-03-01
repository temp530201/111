using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBehaviour
{
	// Token: 0x02000448 RID: 1096
	[TaskCategory("Unity/Behaviour")]
	[TaskDescription("Returns Success if the object is enabled, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsEnabled : Conditional
	{
		// Token: 0x06004542 RID: 17730 RVA: 0x001BBA5C File Offset: 0x001B9C5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedObject == null && !(this.specifiedObject.Value is Behaviour))
			{
				Debug.LogWarning(a.yhr());
				return TaskStatus.Failure;
			}
			if (!(this.specifiedObject.Value as Behaviour).enabled)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004543 RID: 17731 RVA: 0x001BBAA9 File Offset: 0x001B9CA9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			if (this.specifiedObject != null)
			{
				this.specifiedObject.Value = null;
			}
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x001BBAA9 File Offset: 0x001B9CA9
		public virtual void cxc()
		{
			if (this.specifiedObject != null)
			{
				this.specifiedObject.Value = null;
			}
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x001BBAA9 File Offset: 0x001B9CA9
		public virtual void eza()
		{
			if (this.specifiedObject != null)
			{
				this.specifiedObject.Value = null;
			}
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x001BBAC0 File Offset: 0x001B9CC0
		public virtual TaskStatus oie()
		{
			if (this.specifiedObject == null && !(this.specifiedObject.Value is Behaviour))
			{
				Debug.LogWarning(a.yhs());
				return TaskStatus.Failure;
			}
			if (!(this.specifiedObject.Value as Behaviour).enabled)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004547 RID: 17735 RVA: 0x001BBAA9 File Offset: 0x001B9CA9
		public virtual void jrk()
		{
			if (this.specifiedObject != null)
			{
				this.specifiedObject.Value = null;
			}
		}

		// Token: 0x04001542 RID: 5442
		[Tooltip("The Object to use")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObject specifiedObject;
	}
}
