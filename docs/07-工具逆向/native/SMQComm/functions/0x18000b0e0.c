// rea decompile_all
// name: FUN_18000b0e0
// address: 0x18000b0e0
// body: available
// range: 0x18000b0e0-0x18000b1dd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000b0e0(undefined8 *param_1)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  undefined8 local_78;
  uint local_70;
  longlong local_68;
  ulonglong uStack_60;
  undefined8 local_58;
  uint uStack_50;
  ulonglong local_48;
  longlong local_40;
  ulonglong uStack_38;
  undefined1 local_30;
  ulonglong local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  uint uStack_18;
  
  if ((*(byte *)(param_1[1] + 0x10) & 8) != 0) {
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) = 0x30;
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) =
         *(undefined1 *)(param_1[1] + 0x11);
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
  }
  local_28 = 0;
  local_48 = local_28;
  uVar3 = *(uint *)(param_1 + 2);
  do {
    uStack_50 = (int)local_48 + 1;
    local_48 = (ulonglong)uStack_50;
    uVar2 = uVar3 >> 4;
    uVar3 = uVar3 >> 4;
  } while (uVar2 != 0);
  puVar1 = (uint *)param_1[1];
  uStack_60 = (ulonglong)*(uint *)(param_1 + 3);
  local_30 = (undefined1)puVar1[1];
  local_68 = (longlong)param_1 + 0x14;
  local_48 = local_48 + uStack_60;
  if (puVar1[2] == 4) {
    uVar3 = *puVar1;
    if (local_48 < uVar3) {
      local_28 = uVar3 - local_48;
      local_48 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uStack_50 < (int)uVar3) {
      local_48 = uStack_60 + uVar3;
      local_30 = 0x30;
      local_28 = (ulonglong)(uVar3 - uStack_50);
    }
  }
  local_78 = *(undefined8 *)puVar1;
  local_70 = puVar1[2];
  if (local_70 == 0) {
    local_70 = 2;
  }
  local_58._0_4_ = SUB84(param_1,0);
  local_58._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
  local_20 = (undefined4)local_58;
  uStack_1c = local_58._4_4_;
  local_58 = param_1;
  local_40 = local_68;
  uStack_38 = uStack_60;
  uStack_18 = uStack_50;
  FUN_18000c490(*param_1,&local_78,&local_48);
  return;
}

