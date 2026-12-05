// rea decompile_all
// name: FUN_18000afc0
// address: 0x18000afc0
// body: available
// range: 0x18000afc0-0x18000b0dd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000afc0(undefined8 *param_1)

{
  uint *puVar1;
  int iVar2;
  uint uVar3;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  uint local_60;
  longlong local_58;
  ulonglong uStack_50;
  ulonglong local_48;
  longlong local_40;
  uint uStack_38;
  undefined4 uStack_34;
  undefined1 local_30;
  ulonglong local_28;
  undefined8 local_20;
  uint local_18;
  uint uStack_14;
  ulonglong local_10;
  
  local_10 = DAT_18005c000 ^ (ulonglong)auStack_88;
  local_18 = *(uint *)(param_1 + 2);
  local_28 = 0;
  iVar2 = 0x1f;
  if ((local_18 | 1) != 0) {
    for (; (local_18 | 1) >> iVar2 == 0; iVar2 = iVar2 + -1) {
    }
  }
  local_58 = (longlong)param_1 + 0x14;
  uVar3 = (uint)((iVar2 + 1) * 0x4d1) >> 0xc;
  uStack_38 = *(uint *)(param_1 + 3);
  uStack_50 = (ulonglong)uStack_38;
  puVar1 = (uint *)param_1[1];
  local_60 = puVar1[2];
  local_30 = (undefined1)puVar1[1];
  uStack_14 = (uVar3 - (local_18 < *(uint *)(&DAT_180045140 + (ulonglong)uVar3 * 4))) + 1;
  local_48 = uStack_14 + uStack_50;
  if (local_60 == 4) {
    uVar3 = *puVar1;
    if (local_48 < uVar3) {
      local_28 = uVar3 - local_48;
      local_48 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uStack_14 < (int)uVar3) {
      local_48 = uStack_50 + uVar3;
      local_30 = 0x30;
      local_28 = (ulonglong)(uVar3 - uStack_14);
    }
  }
  local_68 = *(undefined8 *)puVar1;
  if (local_60 == 0) {
    local_60 = 2;
  }
  local_20 = CONCAT44(uStack_14,local_18);
  uStack_34 = 0;
  local_40 = local_58;
  FUN_18000c2f0(*param_1,&local_68,&local_48);
  return;
}

