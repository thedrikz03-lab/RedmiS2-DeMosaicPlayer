using System;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine.Bindings;

[assembly: AssemblyVersion("0.0.0.0")]
namespace UnityEngine.XR
{
	[Token(Token = "0x2000002")]
	[AttributeAttribute(Name = "NativeHeaderAttribute", RVA = "0x0", Offset = "0x0")]
	[AttributeAttribute(Name = "NativeHeaderAttribute", RVA = "0x0", Offset = "0x0")]
	[AttributeAttribute(Name = "NativeHeaderAttribute", RVA = "0x0", Offset = "0x0")]
	[AttributeAttribute(Name = "NativeConditionalAttribute", RVA = "0x0", Offset = "0x0")]
	public static class XRSettings
	{
		[Token(Token = "0x17000001")]
		public static bool enabled
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x715CEF", Offset = "0x715CEF", VA = "0x715CEF")]
			[AttributeAttribute(Name = "StaticAccessorAttribute", RVA = "0x0", Offset = "0x0")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x715D4B", Offset = "0x715D4B", VA = "0x715D4B")]
			[UnityEngine.Bindings.NativeMethod]
			set
			{
			}
		}

		[Token(Token = "0x6000003")]
		[Address(RVA = "0x715DB2", Offset = "0x715DB2", VA = "0x715DB2")]
		public static void LoadDeviceByName(string deviceName)
		{
		}

		[Token(Token = "0x6000004")]
		[Address(RVA = "0x715E73", Offset = "0x715E73", VA = "0x715E73")]
		public static void LoadDeviceByName(string[] prioritizedDeviceNameList)
		{
		}
	}
	[Token(Token = "0x2000003")]
	[AttributeAttribute(Name = "NativeConditionalAttribute", RVA = "0x0", Offset = "0x0")]
	public static class XRDevice
	{
		[Token(Token = "0x17000002")]
		[AttributeAttribute(Name = "StaticAccessorAttribute", RVA = "0x0", Offset = "0x0")]
		[AttributeAttribute(Name = "NativeNameAttribute", RVA = "0x0", Offset = "0x0")]
		public static bool isPresent
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x715BD0", Offset = "0x715BD0", VA = "0x715BD0")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000003")]
		public static float fovZoomFactor
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x715C2C", Offset = "0x715C2C", VA = "0x715C2C")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x715C85", Offset = "0x715C85", VA = "0x715C85")]
			[AttributeAttribute(Name = "StaticAccessorAttribute", RVA = "0x0", Offset = "0x0")]
			[AttributeAttribute(Name = "NativeNameAttribute", RVA = "0x0", Offset = "0x0")]
			set
			{
			}
		}
	}
}
namespace Cpp2IlInjected
{
	internal class AddressAttribute : Attribute
	{
		public string RVA;

		public string Offset;

		public string VA;

		public string Slot;
	}
	internal class FieldOffsetAttribute : Attribute
	{
		public string Offset;
	}
	internal class AttributeAttribute : Attribute
	{
		public string Name;

		public string RVA;

		public string Offset;
	}
	internal class MetadataOffsetAttribute : Attribute
	{
		public string Offset;
	}
	internal class TokenAttribute : Attribute
	{
		public string Token;
	}
	internal class AnalysisFailedException : Exception
	{
		public AnalysisFailedException(string message)
			: base(message)
		{
		}
	}
}
