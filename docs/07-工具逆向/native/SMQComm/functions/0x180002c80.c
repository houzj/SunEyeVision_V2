// rea decompile_all
// name: FUN_180002c80
// address: 0x180002c80
// body: available
// range: 0x180002c80-0x180002e50 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180002c80(longlong param_1,longlong param_2)

{
  short sVar1;
  undefined2 uVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  
  if (param_2 == 0) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] pIocpObj is null","ProcRecvDataFromServerCB",0xd);
    }
    return 0xffffffff;
  }
  plVar3 = *(longlong **)(param_2 + 0xc0);
  if (plVar3 != (longlong *)0x0) {
    sVar1 = *(short *)(param_1 + 0x10);
    if (((sVar1 == 1) || (sVar1 == 5)) || (sVar1 == 7)) {
      iVar6 = (**(code **)(*plVar3 + 0xa0))
                        (plVar3,param_1,*(undefined8 *)(param_2 + 0x18),
                         *(undefined4 *)(param_2 + 0x24));
    }
    else if (sVar1 == 10) {
      iVar6 = (**(code **)(*plVar3 + 0x78))(plVar3,param_1,param_2);
    }
    else {
      cVar5 = FUN_180002bf0(4);
      iVar6 = 0;
      if (cVar5 != '\0') {
        uVar2 = *(undefined2 *)(param_1 + 0x10);
        uVar7 = FUN_180002910();
        FUN_180002af0(uVar7,4,"[%s@%d] not support cmd type[%d]","ProcRecvDataFromServerCB",0x25,
                      uVar2);
        iVar6 = 0;
      }
    }
    lVar4 = *(longlong *)(param_2 + 0x18);
    if (lVar4 != 0) {
      uVar7 = FUN_180005ca0();
      FUN_18002d0b0(uVar7,lVar4,*(undefined4 *)(param_2 + 0x20));
      *(undefined8 *)(param_2 + 0x18) = 0;
      *(undefined4 *)(param_2 + 0x20) = 0;
    }
    if (iVar6 != 0) {
      cVar5 = FUN_180002bf0(4);
      if (cVar5 != '\0') {
        uVar2 = *(undefined2 *)(param_1 + 0x10);
        uVar7 = FUN_180002910();
        FUN_180002af0(uVar7,4,"[%s@%d] Process command type [%d] failed","ProcRecvDataFromServerCB",
                      0x33,uVar2);
      }
      (**(code **)(*plVar3 + 0x70))(plVar3,0,param_2);
    }
    return 0;
  }
  cVar5 = FUN_180002bf0(4);
  if (cVar5 != '\0') {
    uVar7 = FUN_180002910();
    FUN_180002af0(uVar7,4,"[%s@%d] pUserData is null","ProcRecvDataFromServerCB",0x14);
  }
  return 0xffffffff;
}

