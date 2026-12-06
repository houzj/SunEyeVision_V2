// rea decompile_all
// name: FUN_180019e80
// address: 0x180019e80
// body: available
// range: 0x180019e80-0x180019f1b inclusive
// range: 0x180019f20-0x18001a090 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180019e80(longlong param_1,char *param_2,undefined4 param_3)

{
  char cVar1;
  uint uVar2;
  undefined2 *puVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  char *local_b0;
  undefined4 local_a8;
  undefined8 local_98;
  void *local_90 [3];
  ulonglong local_78;
  undefined2 local_70;
  undefined6 uStack_6e;
  undefined8 local_60;
  ulonglong local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_98 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_d8;
  if (param_2 == (char *)0x0) {
    uVar6 = 2;
  }
  else if (*(longlong *)(param_1 + 0x20) == 0) {
    uVar6 = 0xffffffffffffffff;
    uVar8 = 0;
    uVar7 = uVar8;
    if (*param_2 != '\0') {
      uVar7 = 0xffffffffffffffff;
      do {
        uVar7 = uVar7 + 1;
      } while (param_2[uVar7] != '\0');
    }
    FUN_180006430(param_1 + 0x10,param_2,uVar7);
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    cVar1 = *param_2;
    uVar7 = uVar8;
    while (cVar1 != '\0') {
      uVar6 = uVar6 + 1;
      uVar7 = uVar6;
      cVar1 = param_2[uVar6];
    }
    FUN_180006430(&local_50,param_2,uVar7);
    FUN_180006240(&local_50,"\\hkrmq.log",10);
    local_58 = 7;
    local_60 = 0;
    local_70 = 0;
    puVar5 = &local_50;
    if (0xf < local_38) {
      puVar5 = (undefined1 *)CONCAT71(uStack_4f,local_50);
    }
    puVar3 = (undefined2 *)FUN_180030fd0(local_90,puVar5);
    if (&local_70 != puVar3) {
      if (7 < local_58) {
        operator_delete((void *)CONCAT62(uStack_6e,local_70));
      }
      local_58 = 7;
      local_60 = 0;
      local_70 = 0;
      FUN_18001bd00(&local_70,puVar3);
    }
    if (7 < local_78) {
      operator_delete(local_90[0]);
    }
    puVar3 = &local_70;
    if (7 < local_58) {
      puVar3 = (undefined2 *)CONCAT62(uStack_6e,local_70);
    }
    uVar4 = FUN_180002910();
    uVar2 = FUN_180019910(uVar4,puVar3);
    uVar6 = (ulonglong)uVar2;
    if (uVar2 == 0) {
      *(undefined4 *)(param_1 + 0x30) = param_3;
      FUN_180019aa0(param_3);
      *(undefined4 *)(param_1 + 0x34) = *(undefined4 *)(param_1 + 0x30);
      cVar1 = FUN_180002bf0(2);
      uVar6 = uVar8;
      if (cVar1 != '\0') {
        uVar4 = FUN_180002910();
        local_a8 = *(undefined4 *)(param_1 + 0x30);
        local_b8 = 0x7b;
        local_b0 = param_2;
        FUN_180002af0(uVar4,2,"[%s@%d] set log---pLogPath[%s],DefultLogLevel[%d]",
                      "CCommFactory::InitLog");
      }
    }
    if (7 < local_58) {
      operator_delete((void *)CONCAT62(uStack_6e,local_70));
    }
    local_58 = 7;
    local_60 = 0;
    local_70 = 0;
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
  }
  else {
    uVar6 = 0;
  }
  return uVar6;
}

