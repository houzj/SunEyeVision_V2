// rea decompile_all
// name: FUN_18002f210
// address: 0x18002f210
// body: available
// range: 0x18002f210-0x18002f375 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002f365 to 0x18002f570 FUN_18002f570 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Ghidra Listing reports a terminal call at 0x18002f371 to 0x18002f7c0 FUN_18002f7c0 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18002f210(longlong param_1,longlong param_2,longlong param_3)

{
  undefined2 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  _FILETIME local_res18;
  
  if (param_3 == 0) {
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,"[%s@%d] pIocp is null","CMQCommBase::ProcessRecvData",0x223);
    }
    return 0xffffffff;
  }
  GetSystemTimeAsFileTime(&local_res18);
  uVar2 = *(undefined4 *)(param_2 + 4);
  lVar6 = *(longlong *)(param_1 + 0x10);
  uVar3 = *(undefined4 *)(param_2 + 8);
  if (lVar6 == -1) {
    lVar6 = *(longlong *)(param_1 + 0x18);
  }
  cVar4 = FUN_180002bf0(1);
  if (cVar4 != '\0') {
    uVar1 = *(undefined2 *)(param_2 + 0x12);
    uVar5 = FUN_180002910();
    FUN_180002af0(uVar5,1,
                  "[%s@%d] Recv Data call back ,datalen [%d]---[%d]--socket handle[%d].SeqNo[%d],used Time[%ld].us"
                  ,"CMQCommBase::ProcessRecvData",0x22d,*(undefined4 *)(param_2 + 0xc),
                  *(undefined4 *)(param_1 + 0x20),lVar6,uVar1,
                  ((longlong)local_res18 / 10 + -0x295e9648864000) - CONCAT44(uVar2,uVar3));
  }
  FUN_18002f3d0(param_1);
  if (*(int *)(param_1 + 0x20) == 0) {
    uVar5 = FUN_18002f570();
    return uVar5;
  }
  uVar5 = FUN_18002f7c0(param_1,param_2,param_3);
  return uVar5;
}

