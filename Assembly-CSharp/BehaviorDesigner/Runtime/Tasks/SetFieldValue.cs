using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002A4 RID: 676
	[TaskDescription("Sets the field to the value specified. Returns success if the field was set.")]
	[TaskCategory("Reflection")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetFieldValue : Action
	{
		// Token: 0x060035F2 RID: 13810 RVA: 0x00198AD4 File Offset: 0x00196CD4
		public virtual TaskStatus jgu()
		{
			if (this.fieldValue == null)
			{
				Debug.LogWarning(a.xmp());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xmq());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xmr() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			component.GetType().GetField(this.fieldName.Value).SetValue(component, this.fieldValue.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x00198B80 File Offset: 0x00196D80
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.fieldValue == null)
			{
				Debug.LogWarning(a.xkz());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xms());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xmt() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			component.GetType().GetField(this.fieldName.Value).SetValue(component, this.fieldValue.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x00198C2C File Offset: 0x00196E2C
		public virtual TaskStatus jln()
		{
			if (this.fieldValue == null)
			{
				Debug.LogWarning(a.xmu());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xmv());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xmw() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			component.GetType().GetField(this.fieldName.Value).SetValue(component, this.fieldValue.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x00198CD8 File Offset: 0x00196ED8
		public virtual TaskStatus drq()
		{
			if (this.fieldValue == null)
			{
				Debug.LogWarning(a.xmx());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xmy());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xmz() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			component.GetType().GetField(this.fieldName.Value).SetValue(component, this.fieldValue.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x00198D84 File Offset: 0x00196F84
		public virtual TaskStatus oot()
		{
			if (this.fieldValue == null)
			{
				Debug.LogWarning(a.xna());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xnb());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xnc() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			component.GetType().GetField(this.fieldName.Value).SetValue(component, this.fieldValue.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x00198E30 File Offset: 0x00197030
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.fieldName = null;
			this.fieldValue = null;
		}

		// Token: 0x04000FC2 RID: 4034
		[Tooltip("The GameObject to set the field on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000FC3 RID: 4035
		[Tooltip("The component to set the field on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString componentName;

		// Token: 0x04000FC4 RID: 4036
		[Tooltip("The name of the field")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString fieldName;

		// Token: 0x04000FC5 RID: 4037
		[Tooltip("The value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable fieldValue;
	}
}
