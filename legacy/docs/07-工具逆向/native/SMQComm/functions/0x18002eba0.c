// rea decompile_all
// name: FUN_18002eba0
// address: 0x18002eba0
// body: available
// range: 0x18002eba0-0x18002ed22 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_18002eba0(longlong *param_1,int param_2,undefined4 *param_3,int param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined4 *local_70;
  int local_68;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_98;
  if ((param_2 - 3U < 2) || ((param_3 != (undefined4 *)0x0 && (param_4 != 0)))) {
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    FUN_180006430(&local_50,param_3,(longlong)param_4);
    uVar2 = 0;
    switch(param_2) {
    case 0:
      *(undefined4 *)(param_1 + 0xd) = *param_3;
      uVar2 = 0;
      break;
    case 1:
      *(undefined4 *)((longlong)param_1 + 0x94) = *param_3;
      uVar2 = 0;
      break;
    case 2:
      *(undefined4 *)(param_1 + 0x10) = *param_3;
      break;
    case 3:
      uVar2 = (**(code **)(*param_1 + 0x50))(param_1,param_3,0);
      break;
    case 4:
      uVar2 = (**(code **)(*param_1 + 0x58))(param_1,param_3,0);
      break;
    case 5:
      uVar2 = (**(code **)(*param_1 + 0x60))(param_1,param_3);
    }
    cVar1 = FUN_180002bf0(1);
    if (cVar1 != '\0') {
      uVar3 = FUN_180002910();
      local_70 = (undefined4 *)CONCAT44(local_70._4_4_,param_2);
      local_78 = 0x189;
      local_68 = uVar2;
      FUN_180002af0(uVar3,1,"[%s@%d] Set Socket Opt cmd[%d],ret[%d]","CMQCommBase::SetSocketOpt");
    }
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
  }
  else {
    cVar1 = FUN_180002bf0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_180002910();
      local_78 = 0x16b;
      local_70 = param_3;
      local_68 = param_4;
      FUN_180002af0(uVar3,4,"[%s@%d] inparam is invalid,pInParam[%p],nParamLen[%d]",
                    "CMQCommBase::SetSocketOpt");
    }
    uVar2 = 2;
  }
  return uVar2;
}

