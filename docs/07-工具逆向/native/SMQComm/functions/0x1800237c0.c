// rea decompile_all
// name: FUN_1800237c0
// address: 0x1800237c0
// body: available
// range: 0x1800237c0-0x1800238c3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800237c0(undefined8 *param_1)

{
  uint uVar1;
  uint *puVar2;
  ulonglong uVar3;
  undefined8 local_78;
  uint local_70;
  undefined8 *local_68;
  ulonglong uStack_60;
  undefined8 local_58;
  uint uStack_50;
  ulonglong local_48;
  undefined8 *local_40;
  ulonglong uStack_38;
  undefined2 local_30;
  ulonglong local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  uint uStack_18;
  
  if ((*(byte *)(param_1[1] + 0x10) & 8) != 0) {
    *(undefined1 *)((ulonglong)*(uint *)((longlong)param_1 + 0x1c) + 0x18 + (longlong)param_1) =
         0x30;
    *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + 1;
    *(undefined1 *)((ulonglong)*(uint *)((longlong)param_1 + 0x1c) + 0x18 + (longlong)param_1) =
         *(undefined1 *)(param_1[1] + 0x11);
    *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + 1;
  }
  uVar3 = param_1[2];
  local_28 = 0;
  local_48 = local_28;
  do {
    uVar3 = uVar3 >> 4;
    uStack_50 = (int)local_48 + 1;
    local_48 = (ulonglong)uStack_50;
  } while (uVar3 != 0);
  puVar2 = (uint *)param_1[1];
  uStack_60 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  local_30 = (undefined2)puVar2[1];
  local_68 = param_1 + 3;
  local_48 = local_48 + uStack_60;
  if (puVar2[2] == 4) {
    uVar1 = *puVar2;
    if (local_48 < uVar1) {
      local_28 = uVar1 - local_48;
      local_48 = (ulonglong)uVar1;
    }
  }
  else {
    uVar1 = puVar2[3];
    if ((int)uStack_50 < (int)uVar1) {
      local_48 = uStack_60 + uVar1;
      local_30 = 0x30;
      local_28 = (ulonglong)(uVar1 - uStack_50);
    }
  }
  local_78 = *(undefined8 *)puVar2;
  local_70 = puVar2[2];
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
  FUN_1800250d0(*param_1,&local_78,&local_48);
  return;
}

