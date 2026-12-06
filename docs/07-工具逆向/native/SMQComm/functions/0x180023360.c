// rea decompile_all
// name: FUN_180023360
// address: 0x180023360
// body: available
// range: 0x180023360-0x180023438 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180023360(longlong *param_1,ulonglong param_2)

{
  undefined2 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  undefined2 *puVar5;
  uint uVar6;
  int iVar7;
  ulonglong uVar8;
  bool bVar9;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  bVar9 = (longlong)param_2 < 0;
  if (bVar9) {
    param_2 = -param_2;
  }
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  lVar4 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar4 == 0; lVar4 = lVar4 + -1) {
    }
  }
  local_38 = 0;
  uVar6 = (uint)(((int)lVar4 + 1) * 0x4d1) >> 0xc;
  iVar7 = (uVar6 - (param_2 < *(ulonglong *)(&DAT_1800450a0 + (ulonglong)uVar6 * 8))) + 1;
  uVar8 = (longlong)iVar7 + lVar3 + (ulonglong)bVar9;
  if ((ulonglong)puVar2[3] < uVar8) {
    (**(code **)*puVar2)(puVar2,uVar8);
  }
  puVar2[2] = uVar8;
  puVar1 = (undefined2 *)(puVar2[1] + lVar3 * 2);
  puVar5 = puVar1;
  if (bVar9) {
    puVar5 = puVar1 + 1;
    *puVar1 = 0x2d;
  }
  FUN_180024d90(puVar5,param_2,iVar7,0);
  return;
}

