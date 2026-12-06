// rea decompile_all
// name: FUN_180007260
// address: 0x180007260
// body: available
// range: 0x180007260-0x18000737d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180007260(longlong param_1)

{
  longlong *plVar1;
  ulonglong uVar2;
  byte bVar3;
  ulonglong uVar4;
  uint uVar5;
  int iVar6;
  undefined8 local_38;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  ulonglong local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  
  uVar5 = *(uint *)(param_1 + 0x10);
  if ((int)uVar5 < 0) {
    FUN_1800023b0();
    uVar5 = 0;
  }
  else {
    *(uint *)(param_1 + 0x10) = uVar5 + 1;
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
    if (uVar5 < 0x10) {
      uVar4 = (ulonglong)(uVar5 * 4);
      bVar3 = (byte)(uVar5 * 4);
      local_28 = (0xfL << (bVar3 & 0x3f) & uVar2) >> (bVar3 & 0x3f);
      iVar6 = (int)local_28;
      local_28 = local_28 & 0xffffffff;
      local_20 = (undefined4)local_38;
      uStack_1c = local_38._4_4_;
      if (iVar6 != 0) {
        uVar4 = (ulonglong)uVar5 * 2;
        plVar1 = (longlong *)(*(longlong *)(param_1 + 0x28) + (ulonglong)uVar5 * 0x10);
        local_38 = *plVar1;
        uStack_30 = (undefined4)plVar1[1];
        uStack_2c = *(undefined4 *)((longlong)plVar1 + 0xc);
        local_20 = (int)*plVar1;
        uStack_1c = *(undefined4 *)((longlong)plVar1 + 4);
      }
      goto LAB_18000731e;
    }
LAB_18000734e:
    local_20 = 0;
    uStack_1c = 0;
    uStack_18 = 0;
    uStack_14 = 0;
  }
  else {
    if ((uint)uVar2 <= uVar5) goto LAB_18000734e;
    uVar2 = (ulonglong)uVar5;
    uVar4 = uVar2 * 3;
    plVar1 = (longlong *)(*(longlong *)(param_1 + 0x28) + uVar2 * 0x18);
    local_38 = *plVar1;
    uStack_30 = (undefined4)plVar1[1];
    uStack_2c = *(undefined4 *)((longlong)plVar1 + 0xc);
    local_28 = *(ulonglong *)(*(longlong *)(param_1 + 0x28) + 0x10 + uVar2 * 0x18);
    local_20 = (int)*plVar1;
    uStack_1c = *(undefined4 *)((longlong)plVar1 + 4);
    iVar6 = (int)local_28;
LAB_18000731e:
    if (iVar6 == 1) {
      local_20 = *(undefined4 *)(local_38 + 0x10);
      uStack_1c = *(undefined4 *)(local_38 + 0x14);
      uStack_30 = *(undefined4 *)(local_38 + 0x18);
      uStack_2c = *(undefined4 *)(local_38 + 0x1c);
      local_28 = *(ulonglong *)(local_38 + 0x20);
      iVar6 = (int)local_28;
    }
    uStack_18 = uStack_30;
    uStack_14 = uStack_2c;
    if (iVar6 != 0) goto LAB_180007369;
  }
  FUN_1800023b0(uVar4,"argument index out of range");
  uStack_30 = uStack_18;
  uStack_2c = uStack_14;
LAB_180007369:
  *(undefined4 *)(param_1 + 0x48) = local_20;
  *(undefined4 *)(param_1 + 0x4c) = uStack_1c;
  *(undefined4 *)(param_1 + 0x50) = uStack_30;
  *(undefined4 *)(param_1 + 0x54) = uStack_2c;
  *(ulonglong *)(param_1 + 0x58) = local_28;
  return;
}

