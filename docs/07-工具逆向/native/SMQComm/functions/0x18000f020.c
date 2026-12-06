// rea decompile_all
// name: FUN_18000f020
// address: 0x18000f020
// body: available
// range: 0x18000f020-0x18000f133 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18000f020(longlong param_1,undefined8 param_2,char param_3,undefined4 param_4)

{
  int *piVar1;
  int iVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_180002910();
    FUN_180002af0(uVar5,2,
                  "[%s@%d] want to connect to server [%s],client type[Subject], connect timeout is[%d]ms, this[%p]"
                  ,"CMQCommSubject::Connect",0x17,param_2,param_4,param_1);
  }
  iVar4 = FUN_1800036f0(param_1,param_2,param_3,param_4);
  if (iVar4 == 0) {
    iVar4 = FUN_180004bd0(param_1,1,param_4);
    cVar3 = FUN_180002bf0(2);
    if (cVar3 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,2,
                    "[%s@%d] want to connect to server [%s],client type[Subject],send register cmd ret[%d]"
                    ,"CMQCommSubject::Connect",0x30,param_2,iVar4);
    }
  }
  else if (iVar4 == 0xe) {
    iVar4 = 0xf;
    if (param_3 != '\0') {
      iVar4 = 0;
    }
  }
  else {
    LOCK();
    piVar1 = (int *)(param_1 + 0x1b0);
    iVar2 = *piVar1;
    *piVar1 = *piVar1;
    UNLOCK();
    if (iVar2 != 0) {
      LOCK();
      *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
      UNLOCK();
    }
  }
  return iVar4;
}

