// rea decompile_all
// name: FUN_180009790
// address: 0x180009790
// body: available
// range: 0x180009790-0x1800098c8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180009790(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  ulonglong uVar3;
  byte bVar4;
  ulonglong uVar5;
  int iVar6;
  uint uVar7;
  ulonglong uVar8;
  undefined8 local_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  ulonglong local_38;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  ulonglong local_18;
  
  lVar2 = param_1[1];
  uVar7 = *(uint *)(lVar2 + 0x10);
  uVar8 = (ulonglong)uVar7;
  if ((int)uVar7 < 0) {
    FUN_1800023b0(param_1,"cannot switch from manual to automatic argument indexing");
    uVar8 = 0;
  }
  else {
    *(uint *)(lVar2 + 0x10) = uVar7 + 1;
  }
  uVar5 = 0x8000000000000000;
  local_48 = 0;
  local_38 = 0;
  uVar3 = *(ulonglong *)(lVar2 + 0x20);
  uVar7 = (uint)uVar8;
  local_48._0_4_ = 0;
  local_48._4_4_ = 0;
  uStack_40 = 0;
  uStack_3c = 0;
  if ((uVar3 & 0x8000000000000000) == 0) {
    if (uVar7 < 0x10) {
      uVar5 = (ulonglong)(uVar7 * 4);
      bVar4 = (byte)(uVar7 * 4);
      local_38 = (0xfL << (bVar4 & 0x3f) & uVar3) >> (bVar4 & 0x3f);
      iVar6 = (int)local_38;
      local_38 = local_38 & 0xffffffff;
      local_28 = (undefined4)local_48;
      uStack_24 = local_48._4_4_;
      if (iVar6 != 0) {
        uVar5 = uVar8 * 2;
        plVar1 = (longlong *)(*(longlong *)(lVar2 + 0x28) + uVar8 * 0x10);
        local_48 = *plVar1;
        uStack_40 = (undefined4)plVar1[1];
        uStack_3c = *(undefined4 *)((longlong)plVar1 + 0xc);
        local_28 = (int)*plVar1;
        uStack_24 = *(undefined4 *)((longlong)plVar1 + 4);
      }
      goto LAB_180009858;
    }
LAB_180009880:
    local_28 = 0;
    uStack_24 = 0;
    uStack_20 = 0;
    uStack_1c = 0;
  }
  else {
    if ((uint)uVar3 <= uVar7) goto LAB_180009880;
    uVar5 = uVar8 * 3;
    plVar1 = (longlong *)(*(longlong *)(lVar2 + 0x28) + uVar8 * 0x18);
    local_48 = *plVar1;
    uStack_40 = (undefined4)plVar1[1];
    uStack_3c = *(undefined4 *)((longlong)plVar1 + 0xc);
    local_38 = *(ulonglong *)(*(longlong *)(lVar2 + 0x28) + 0x10 + uVar8 * 0x18);
    local_28 = (int)*plVar1;
    uStack_24 = *(undefined4 *)((longlong)plVar1 + 4);
    iVar6 = (int)local_38;
LAB_180009858:
    if (iVar6 == 1) {
      local_28 = *(undefined4 *)(local_48 + 0x10);
      uStack_24 = *(undefined4 *)(local_48 + 0x14);
      uStack_40 = *(undefined4 *)(local_48 + 0x18);
      uStack_3c = *(undefined4 *)(local_48 + 0x1c);
      local_38 = *(ulonglong *)(local_48 + 0x20);
      iVar6 = (int)local_38;
    }
    uStack_20 = uStack_40;
    uStack_1c = uStack_3c;
    if (iVar6 != 0) goto LAB_180009898;
  }
  FUN_1800023b0(uVar5,"argument index out of range");
  uStack_40 = uStack_20;
  uStack_3c = uStack_1c;
LAB_180009898:
  local_18 = local_38;
  uStack_20 = uStack_40;
  uStack_1c = uStack_3c;
  FUN_18000a8c0(*param_1 + 0xc,&local_28);
  return;
}

