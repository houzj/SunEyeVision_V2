// rea decompile_all
// name: FUN_18001f610
// address: 0x18001f610
// body: available
// range: 0x18001f610-0x18001f6df inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001f610(uint param_1,undefined8 param_2,undefined8 *param_3)

{
  int iVar1;
  longlong lVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_48;
  local_28 = 0;
  iVar1 = 0x1f;
  if ((param_1 | 1) != 0) {
    for (; (param_1 | 1) >> iVar1 == 0; iVar1 = iVar1 + -1) {
    }
  }
  uVar3 = (uint)((iVar1 + 1) * 0x4d1) >> 0xc;
  uVar3 = (uVar3 - (param_1 < *(uint *)(&DAT_180045140 + (ulonglong)uVar3 * 4))) + 1;
  if (uVar3 < 3) {
    lVar2 = -(ulonglong)uVar3;
    uVar4 = param_3[2] + lVar2 + 3;
    if ((ulonglong)param_3[3] < uVar4) {
      (**(code **)*param_3)(param_3,uVar4);
    }
    memmove((void *)(param_3[1] + param_3[2]),"0000000000000000000",lVar2 + 3);
    param_3[2] = uVar4;
  }
  FUN_18001d110(param_1,param_3);
  return;
}

