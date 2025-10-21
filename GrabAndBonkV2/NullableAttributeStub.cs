
using System;

namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Event |
                    AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue |
                    AttributeTargets.Parameter, AllowMultiple = false)]
    internal sealed class NullableAttribute : Attribute
    {
        public NullableAttribute(byte flag) { }
        public NullableAttribute(byte[] flags) { }
    }
}
