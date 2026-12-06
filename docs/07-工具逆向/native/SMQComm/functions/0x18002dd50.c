// rea decompile_all
// name: FUN_18002dd50
// address: 0x18002dd50
// body: available
// range: 0x18002dd50-0x18002def0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002dd50(int param_1,longlong param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  _FILETIME local_res10;
  
  if (param_2 != 0) {
    uVar3 = *(undefined8 *)(param_2 + 0x40);
    GetSystemTimeAsFileTime(&local_res10);
    lVar4 = (longlong)local_res10 / 10 + -0x295e9648864000;
    if (param_1 == 0x3e3) {
      if (*(longlong *)(param_2 + 0xb8) == -1) {
        *(longlong *)(param_2 + 0xb8) = lVar4;
      }
      else if (1000000 < lVar4 - *(longlong *)(param_2 + 0xb8)) {
        cVar1 = FUN_180002bf0(4);
        if (cVar1 != '\0') {
          uVar3 = FUN_180002910();
          FUN_180002af0(uVar3,4,"[%s@%d] not yet received the data for %d us,pIocp[%p]",
                        "pfnProcSocketExcpetion",0x53,1000000,param_2);
        }
        FUN_18002dad0(0x3e3,*(undefined8 *)(param_2 + 0xc0),param_2);
        return;
      }
      cVar1 = FUN_180002bf0(0);
      if (cVar1 != '\0') {
        uVar2 = FUN_180002910();
        FUN_180002af0(uVar2,0,&DAT_180049648,"pfnProcSocketExcpetion",0x58,0x3e3,uVar3);
      }
      FUN_18002dba0(param_2,param_3);
    }
    else {
      cVar1 = FUN_180002bf0(4);
      if (cVar1 != '\0') {
        uVar2 = FUN_180002910();
        FUN_180002af0(uVar2,4,"[%s@%d] Recv Connect Error %d,Socket ID[%d]---[%p]",
                      "pfnProcSocketExcpetion",0x46,param_1,uVar3,uVar3);
      }
      FUN_18002dad0(param_1,*(undefined8 *)(param_2 + 0xc0),param_2);
    }
  }
  return;
}

