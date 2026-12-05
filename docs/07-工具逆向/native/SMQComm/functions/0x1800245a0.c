// rea decompile_all
// name: FUN_1800245a0
// address: 0x1800245a0
// body: available
// range: 0x1800245a0-0x1800246a4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800245a0(undefined8 *param_1)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  undefined8 local_58;
  uint local_50;
  longlong local_48;
  ulonglong uStack_40;
  ulonglong local_38;
  longlong local_30;
  uint uStack_28;
  undefined4 uStack_24;
  undefined2 local_20;
  ulonglong local_18;
  undefined8 local_10;
  
  if ((*(byte *)(param_1[1] + 0x10) & 8) != 0) {
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) = 0x30;
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) =
         *(undefined1 *)(param_1[1] + 0x11);
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
  }
  local_18 = 0;
  local_38 = local_18;
  uVar2 = *(uint *)(param_1 + 2);
  do {
    uVar3 = (int)local_38 + 1;
    local_38 = (ulonglong)uVar3;
    uVar2 = uVar2 >> 1;
  } while (uVar2 != 0);
  uStack_28 = *(uint *)(param_1 + 3);
  uStack_40 = (ulonglong)uStack_28;
  local_48 = (longlong)param_1 + 0x14;
  puVar1 = (uint *)param_1[1];
  local_20 = (undefined2)puVar1[1];
  local_38 = local_38 + uStack_40;
  if (puVar1[2] == 4) {
    uVar2 = *puVar1;
    if (local_38 < uVar2) {
      local_18 = uVar2 - local_38;
      local_38 = (ulonglong)uVar2;
    }
  }
  else {
    uVar2 = puVar1[3];
    if ((int)uVar3 < (int)uVar2) {
      local_38 = uStack_40 + uVar2;
      local_20 = 0x30;
      local_18 = (ulonglong)(uVar2 - uVar3);
    }
  }
  local_50 = puVar1[2];
  local_58 = *(undefined8 *)puVar1;
  if (local_50 == 0) {
    local_50 = 2;
  }
  local_10 = CONCAT44(uVar3,*(uint *)(param_1 + 2));
  uStack_24 = 0;
  local_30 = local_48;
  FUN_180025e80(*param_1,&local_58,&local_38);
  return;
}

