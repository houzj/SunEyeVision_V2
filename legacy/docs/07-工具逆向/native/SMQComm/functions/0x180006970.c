// rea decompile_all
// name: FUN_180006970
// address: 0x180006970
// body: available
// range: 0x180006970-0x180006a39 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180006970(longlong *param_1,uint param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined1 *puVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  bool bVar7;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  bVar7 = (int)param_2 < 0;
  if (bVar7) {
    param_2 = -param_2;
  }
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  iVar5 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar5 == 0; iVar5 = iVar5 + -1) {
    }
  }
  local_38 = 0;
  uVar4 = (uint)((iVar5 + 1) * 0x4d1) >> 0xc;
  iVar5 = (uVar4 - (param_2 < *(uint *)(&DAT_180045140 + (ulonglong)uVar4 * 4))) + 1;
  uVar6 = (longlong)iVar5 + lVar2 + (ulonglong)bVar7;
  if ((ulonglong)puVar1[3] < uVar6) {
    (**(code **)*puVar1)(puVar1,uVar6);
  }
  puVar1[2] = uVar6;
  puVar3 = (undefined1 *)(puVar1[1] + lVar2);
  if (bVar7) {
    *puVar3 = 0x2d;
    puVar3 = puVar3 + 1;
  }
  FUN_180007050(puVar3,param_2,iVar5,0);
  return;
}

