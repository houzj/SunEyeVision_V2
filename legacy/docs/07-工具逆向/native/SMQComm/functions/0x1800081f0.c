// rea decompile_all
// name: FUN_1800081f0
// address: 0x1800081f0
// body: available
// range: 0x1800081f0-0x18000830e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800081f0(longlong param_1,uint param_2)

{
  longlong *plVar1;
  ulonglong uVar2;
  byte bVar3;
  ulonglong uVar4;
  int iVar5;
  ulonglong uVar6;
  undefined8 local_38;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  ulonglong local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  
  uVar6 = (ulonglong)param_2;
  if (*(int *)(param_1 + 0x10) < 1) {
    *(undefined4 *)(param_1 + 0x10) = 0xffffffff;
  }
  else {
    FUN_1800023b0(param_1,"cannot switch from automatic to manual argument indexing");
  }
  uVar4 = 0x8000000000000000;
  local_38 = 0;
  local_28 = 0;
  uVar2 = *(ulonglong *)(param_1 + 0x20);
  local_38._0_4_ = 0;
  local_38._4_4_ = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  if ((uVar2 & 0x8000000000000000) == 0) {
    if (param_2 < 0x10) {
      uVar4 = (ulonglong)(param_2 * 4);
      bVar3 = (byte)(param_2 * 4);
      local_28 = (0xfL << (bVar3 & 0x3f) & uVar2) >> (bVar3 & 0x3f);
      iVar5 = (int)local_28;
      local_28 = local_28 & 0xffffffff;
      local_20 = (undefined4)local_38;
      uStack_1c = local_38._4_4_;
      if (iVar5 != 0) {
        uVar4 = uVar6 * 2;
        plVar1 = (longlong *)(*(longlong *)(param_1 + 0x28) + uVar6 * 0x10);
        local_38 = *plVar1;
        uStack_30 = (undefined4)plVar1[1];
        uStack_2c = *(undefined4 *)((longlong)plVar1 + 0xc);
        local_20 = (int)*plVar1;
        uStack_1c = *(undefined4 *)((longlong)plVar1 + 4);
      }
      goto LAB_1800082ad;
    }
LAB_1800082da:
    local_20 = 0;
    uStack_1c = 0;
    uStack_18 = 0;
    uStack_14 = 0;
  }
  else {
    if ((uint)uVar2 <= param_2) goto LAB_1800082da;
    uVar4 = uVar6 * 3;
    plVar1 = (longlong *)(*(longlong *)(param_1 + 0x28) + uVar6 * 0x18);
    local_38 = *plVar1;
    uStack_30 = (undefined4)plVar1[1];
    uStack_2c = *(undefined4 *)((longlong)plVar1 + 0xc);
    local_28 = *(ulonglong *)(*(longlong *)(param_1 + 0x28) + 0x10 + uVar6 * 0x18);
    local_20 = (int)*plVar1;
    uStack_1c = *(undefined4 *)((longlong)plVar1 + 4);
    iVar5 = (int)local_28;
LAB_1800082ad:
    if (iVar5 == 1) {
      local_20 = *(undefined4 *)(local_38 + 0x10);
      uStack_1c = *(undefined4 *)(local_38 + 0x14);
      uStack_30 = *(undefined4 *)(local_38 + 0x18);
      uStack_2c = *(undefined4 *)(local_38 + 0x1c);
      local_28 = *(ulonglong *)(local_38 + 0x20);
      iVar5 = (int)local_28;
    }
    uStack_18 = uStack_30;
    uStack_14 = uStack_2c;
    if (iVar5 != 0) goto LAB_1800082f5;
  }
  FUN_1800023b0(uVar4,"argument index out of range");
  uStack_30 = uStack_18;
  uStack_2c = uStack_14;
LAB_1800082f5:
  *(undefined4 *)(param_1 + 0x48) = local_20;
  *(undefined4 *)(param_1 + 0x4c) = uStack_1c;
  *(undefined4 *)(param_1 + 0x50) = uStack_30;
  *(undefined4 *)(param_1 + 0x54) = uStack_2c;
  *(ulonglong *)(param_1 + 0x58) = local_28;
  return;
}

