// rea decompile_all
// name: FUN_180017930
// address: 0x180017930
// body: available
// range: 0x180017930-0x180017aab inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180017930(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_a8 [32];
  undefined2 local_88;
  undefined6 uStack_86;
  undefined8 local_78;
  ulonglong local_70;
  undefined4 local_68;
  undefined8 local_60;
  void *local_58 [3];
  ulonglong local_40;
  undefined2 local_38 [4];
  ulonglong local_30;
  
  local_60 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_a8;
  local_68 = 0;
  local_38[0] = 0x2e;
  lVar1 = FUN_18001bd70(param_2,local_38);
  if ((lVar1 - 1U < 0xfffffffffffffffe) && (lVar1 != *(longlong *)(param_2 + 0x10) + -1)) {
    local_38[0] = 0x5c;
    uVar2 = FUN_18001bd70(param_2,local_38);
    if ((uVar2 == 0xffffffffffffffff) || (uVar2 < lVar1 - 1U)) {
      uVar3 = FUN_18001ac90(param_2,local_58,lVar1,0xffffffffffffffff);
      uVar4 = FUN_18001ac90(param_2,&local_88,0,lVar1);
      FUN_18001e360(param_1,uVar4,uVar3);
      if (7 < local_70) {
        operator_delete((void *)CONCAT62(uStack_86,local_88));
      }
      local_70 = 7;
      local_78 = 0;
      local_88 = 0;
      if (local_40 < 8) {
        return param_1;
      }
      goto LAB_180017a80;
    }
    local_70 = 7;
    local_78 = 0;
    local_88 = 0;
    FUN_18001e340(param_1,param_2,&local_88);
  }
  else {
    local_70 = 7;
    local_78 = 0;
    local_88 = 0;
    FUN_18001e340(param_1,param_2,&local_88);
  }
  if (local_70 < 8) {
    return param_1;
  }
  local_58[0] = (void *)CONCAT62(uStack_86,local_88);
LAB_180017a80:
  operator_delete(local_58[0]);
  return param_1;
}

