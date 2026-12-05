// rea decompile_all
// name: FUN_180035110
// address: 0x180035110
// body: available
// range: 0x180035110-0x180035312 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180035110(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined8 local_res18 [2];
  undefined1 auStack_e8 [32];
  undefined8 local_c8;
  longlong local_b8 [2];
  undefined8 local_a8;
  void *local_98 [3];
  ulonglong local_80;
  void *local_70;
  undefined8 local_68;
  undefined8 uStack_60;
  undefined4 local_58 [2];
  void *local_50;
  undefined8 *puStack_48;
  undefined8 local_40;
  ulonglong local_38;
  
  local_a8 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_e8;
  local_res18[0] = param_3;
  FUN_1800282a0(param_1 + 0x200);
  plVar7 = (longlong *)(param_1 + 0x230);
  local_b8[0] = FUN_1800362e0(plVar7,param_2);
  if ((local_b8[0] == *plVar7) || (iVar5 = FUN_18000f980(param_2,local_b8[0] + 0x20), iVar5 < 0)) {
    local_b8[0] = *plVar7;
  }
  lVar4 = local_b8[0];
  if (local_b8[0] == *plVar7) {
    local_58[0] = 0;
    local_50 = (void *)0x0;
    puStack_48 = (undefined8 *)0x0;
    local_40 = 0;
    FUN_180036150(&local_50,1);
    if (puStack_48 != (undefined8 *)0x0) {
      *puStack_48 = param_3;
    }
    puStack_48 = puStack_48 + 1;
    uVar6 = FUN_1800363e0(local_98,param_2,local_58);
    local_c8 = FUN_180036440(plVar7,uVar6);
    FUN_1800364a0(plVar7,local_b8);
    if (local_70 != (void *)0x0) {
      operator_delete(local_70);
      local_70 = (void *)0x0;
      local_68 = 0;
      uStack_60 = 0;
    }
    if (0xf < local_80) {
      operator_delete(local_98[0]);
    }
    if (local_50 != (void *)0x0) {
      operator_delete(local_50);
    }
  }
  else {
    puVar1 = (ulonglong *)(local_b8[0] + 0x48);
    puVar2 = *(undefined8 **)(local_b8[0] + 0x50);
    if ((local_res18 < puVar2) && (puVar3 = (undefined8 *)*puVar1, puVar3 <= local_res18)) {
      if (puVar2 == *(undefined8 **)(local_b8[0] + 0x58)) {
        FUN_180036010(puVar1);
      }
      if (*(undefined8 **)(lVar4 + 0x50) != (undefined8 *)0x0) {
        **(undefined8 **)(lVar4 + 0x50) =
             *(undefined8 *)(*puVar1 + ((longlong)local_res18 - (longlong)puVar3 >> 3) * 8);
      }
      *(longlong *)(lVar4 + 0x50) = *(longlong *)(lVar4 + 0x50) + 8;
    }
    else {
      if (puVar2 == *(undefined8 **)(local_b8[0] + 0x58)) {
        FUN_180036010(puVar1);
      }
      if (*(undefined8 **)(lVar4 + 0x50) != (undefined8 *)0x0) {
        **(undefined8 **)(lVar4 + 0x50) = param_3;
      }
      *(longlong *)(lVar4 + 0x50) = *(longlong *)(lVar4 + 0x50) + 8;
    }
  }
  FUN_1800283f0(param_1 + 0x200);
  return 0;
}

