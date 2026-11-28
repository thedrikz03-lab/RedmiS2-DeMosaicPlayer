using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000006")]
public class Mapping3D : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000013")]
	public GameObject _cubePrefab;

	[Token(Token = "0x4000014")]
	private const int MaxCubes = 48;

	[Token(Token = "0x4000015")]
	private const float SpawnTime = 0.25f;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000016")]
	private float _timer;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000017")]
	private List<GameObject> _cubes;

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x8FB913", Offset = "0x8FB913", VA = "0x8FB913")]
	public Mapping3D()
	{
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x8FB999", Offset = "0x8FB999", VA = "0x8FB999")]
	private void Update()
	{
		int num = 0;
		float deltaTime = Time.deltaTime;
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x8FBA53", Offset = "0x8FBA53", VA = "0x8FBA53")]
	private void SpawnCube()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x8FBD39", Offset = "0x8FBD39", VA = "0x8FBD39")]
	private void RemoveCube()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
