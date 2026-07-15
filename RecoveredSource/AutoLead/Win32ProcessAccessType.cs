using System;

namespace AutoLead;

[Flags]
public enum Win32ProcessAccessType
{
	Terminate = 1,
	CreateThread = 2,
	VMOperation = 8,
	VMRead = 0x10,
	VMWrite = 0x20,
	DuplicateHandle = 0x40,
	SetInformation = 0x200,
	QueryInformation = 0x400,
	Synchronize = 0x100000,
	AllAccess = 0x10067B
}
