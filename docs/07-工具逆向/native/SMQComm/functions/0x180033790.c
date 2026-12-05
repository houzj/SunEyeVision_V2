// rea decompile_all
// name: FUN_180033790
// address: 0x180033790
// body: available
// range: 0x180033790-0x180033903 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180033790(longlong param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  ulonglong local_50;
  undefined8 local_48;
  undefined8 *local_38;
  ulonglong local_30;
  ulonglong local_28;
  
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_78;
  local_30 = param_2;
  FUN_1800282a0(param_1 + 0x140);
  puVar1 = *(undefined8 **)(param_1 + 0x170);
  cVar3 = *(char *)((longlong)puVar1[1] + 0x19);
  local_38 = puVar1;
  puVar7 = (undefined8 *)puVar1[1];
  while (cVar3 == '\0') {
    if ((ulonglong)puVar7[4] < param_2) {
      puVar4 = (undefined8 *)puVar7[2];
      puVar7 = local_38;
    }
    else {
      puVar4 = (undefined8 *)*puVar7;
    }
    local_38 = puVar7;
    puVar7 = puVar4;
    cVar3 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((local_38 == puVar1) || (param_2 < (ulonglong)local_38[4])) {
    local_38 = puVar1;
  }
  if (local_38 == puVar1) {
    FUN_1800283f0(param_1 + 0x140);
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_180002910();
      local_58 = 0x291;
      local_50 = param_2;
      FUN_180002af0(uVar5,4,"[%s@%d] not find socket id[%d] in map",
                    "CMQCommBaseServer::RemoveFromAllConnClientInfo");
    }
  }
  else {
    lVar2 = local_38[5];
    FUN_180033fd0(param_1 + 0x170,&local_30);
    FUN_1800283f0(param_1 + 0x140);
    if (lVar2 != 0) {
      cVar3 = FUN_180002bf0(2);
      if (cVar3 != '\0') {
        uVar5 = *(undefined8 *)(lVar2 + 0x40);
        uVar6 = FUN_180002910();
        local_58 = 0x29a;
        local_50 = param_2;
        local_48 = uVar5;
        FUN_180002af0(uVar6,2,
                      "[%s@%d] RemoveFromAllConnClientInfo---hClientSocket[%d],ConnSocketFd[%d]",
                      "CMQCommBaseServer::RemoveFromAllConnClientInfo");
      }
      FUN_18002ba70(lVar2);
      FUN_180003520(lVar2);
      closesocket(param_2);
    }
  }
  return;
}

