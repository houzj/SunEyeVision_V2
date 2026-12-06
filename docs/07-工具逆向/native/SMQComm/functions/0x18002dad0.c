// rea decompile_all
// name: FUN_18002dad0
// address: 0x18002dad0
// body: available
// range: 0x18002dad0-0x18002db9d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002dad0(undefined4 param_1,longlong *param_2,longlong param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar3;
  
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  if ((param_3 != 0) && (param_2 != (longlong *)0x0)) {
    cVar1 = FUN_180002bf0(2);
    if (cVar1 != '\0') {
      uVar2 = FUN_180002910();
      FUN_180002af0(uVar2,2,"[%s@%d] Recv ConnExceptionCB,pCommObj[%p] error code[%d]",
                    "ProcConnExceptionCB",0x16,param_2,CONCAT44(uVar3,param_1));
    }
                    /* WARNING: Could not recover jumptable at 0x00018002db4a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (**(code **)(*param_2 + 0x70))(param_2,param_1,param_3);
    return;
  }
  cVar1 = FUN_180002bf0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_180002910();
    FUN_180002af0(uVar2,4,"[%s@%d] pIocpObj is[%p],pUserData is[%p]","ProcConnExceptionCB",0x11,
                  param_3,param_2);
  }
  return;
}

