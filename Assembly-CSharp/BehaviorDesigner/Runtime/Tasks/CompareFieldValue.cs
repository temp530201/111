using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C1 RID: 705
	[TaskDescription("Compares the field value to the value specified. Returns success if the values are the same.")]
	[TaskCategory("Reflection")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareFieldValue : Conditional
	{
		// Token: 0x060037F0 RID: 14320 RVA: 0x0019D7B0 File Offset: 0x0019B9B0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xoc());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xod());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xoe() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetField(this.fieldName.Value).GetValue(component);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x0019D87C File Offset: 0x0019BA7C
		public virtual TaskStatus iri()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xof());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xog());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xoh() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetField(this.fieldName.Value).GetValue(component);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x0019D945 File Offset: 0x0019BB45
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.fieldName = null;
			this.compareValue = null;
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x0019D964 File Offset: 0x0019BB64
		public virtual TaskStatus mqg()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xoi());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xoj());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xok() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetField(this.fieldName.Value).GetValue(component);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x0019DA30 File Offset: 0x0019BC30
		public virtual TaskStatus hth()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning(a.xol());
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning(a.xom());
				return TaskStatus.Failure;
			}
			Component component = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning(a.xon() + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = component.GetType().GetField(this.fieldName.Value).GetValue(component);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			if (!value.Equals(this.compareValue.GetValue()))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400102C RID: 4140
		[Tooltip("The GameObject to compare the field on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400102D RID: 4141
		[Tooltip("The component to compare the field on")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString componentName;

		// Token: 0x0400102E RID: 4142
		[Tooltip("The name of the field")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString fieldName;

		// Token: 0x0400102F RID: 4143
		[Tooltip("The value to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable compareValue;
	}
}
