// rea decompile_all
// name: FUN_180009c30
// address: 0x180009c30
// body: available
// range: 0x180009c30-0x180009d5f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180009c30(undefined8 *param_1)

{
  ulonglong uVar1;
  uint *puVar2;
  longlong lVar3;
  uint uVar4;
  undefined1 auStack_a8 [32];
  undefined8 local_88;
  uint local_80;
  undefined8 *local_78;
  ulonglong uStack_70;
  undefined8 local_68;
  uint uStack_60;
  ulonglong local_58;
  undefined8 *local_50;
  ulonglong uStack_48;
  undefined1 local_40;
  ulonglong local_38;
  undefined4 local_30;
  undefined4 uStack_2c;
  uint uStack_28;
  undefined4 local_20;
  ulonglong local_18;
  
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_a8;
  uVar1 = param_1[2];
  local_38 = 0;
  uStack_70 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  lVar3 = 0x3f;
  if ((uVar1 | 1) != 0) {
    for (; (uVar1 | 1) >> lVar3 == 0; lVar3 = lVar3 + -1) {
    }
  }
  local_20 = 0;
  uVar4 = (uint)(((int)lVar3 + 1) * 0x4d1) >> 0xc;
  local_78 = param_1 + 3;
  puVar2 = (uint *)param_1[1];
  local_80 = puVar2[2];
  local_40 = (undefined1)puVar2[1];
  uStack_60 = (uVar4 - (uVar1 < *(ulonglong *)(&DAT_1800450a0 + (ulonglong)uVar4 * 8))) + 1;
  local_58 = uStack_60 + uStack_70;
  if (local_80 == 4) {
    uVar4 = *puVar2;
    if (local_58 < uVar4) {
      local_38 = uVar4 - local_58;
      local_58 = (ulonglong)uVar4;
    }
  }
  else {
    uVar4 = puVar2[3];
    if ((int)uStack_60 < (int)uVar4) {
      local_58 = uStack_70 + uVar4;
      local_40 = 0x30;
      local_38 = (ulonglong)(uVar4 - uStack_60);
    }
  }
  local_88 = *(undefined8 *)puVar2;
  if (local_80 == 0) {
    local_80 = 2;
  }
  local_68._0_4_ = (undefined4)uVar1;
  local_68._4_4_ = (undefined4)(uVar1 >> 0x20);
  local_30 = (undefined4)local_68;
  uStack_2c = local_68._4_4_;
  local_68 = uVar1;
  local_50 = local_78;
  uStack_48 = uStack_70;
  uStack_28 = uStack_60;
  FUN_18000b7e0(*param_1,&local_88,&local_58);
  return;
}

