// rea decompile_all
// name: FUN_18001a880
// address: 0x18001a880
// body: available
// range: 0x18001a880-0x18001a9cd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001a9c9 to 0x180006240 FUN_180006240 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18001a880(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = param_1 + 0x10;
  lVar2 = param_1 + 0x38;
  if (lVar2 != lVar1) {
    FUN_180006350(lVar2,lVar1,0,0xffffffffffffffff);
  }
  FUN_180006240(lVar2,"\\hkrmq_trace",0xc);
  lVar2 = param_1 + 0x58;
  if (lVar2 != lVar1) {
    FUN_180006350(lVar2,lVar1,0,0xffffffffffffffff);
  }
  FUN_180006240(lVar2,"\\hkrmq_debug",0xc);
  lVar2 = param_1 + 0x78;
  if (lVar2 != lVar1) {
    FUN_180006350(lVar2,lVar1,0,0xffffffffffffffff);
  }
  FUN_180006240(lVar2,"\\hkrmq_info",0xb);
  lVar2 = param_1 + 0x98;
  if (lVar2 != lVar1) {
    FUN_180006350(lVar2,lVar1,0,0xffffffffffffffff);
  }
  FUN_180006240(lVar2,"\\hkrmq_warn",0xb);
  lVar2 = param_1 + 0xb8;
  if (lVar2 != lVar1) {
    FUN_180006350(lVar2,lVar1,0,0xffffffffffffffff);
  }
  FUN_180006240(lVar2,"\\hkrmq_err",10);
  param_1 = param_1 + 0xd8;
  if (param_1 != lVar1) {
    FUN_180006350(param_1,lVar1,0,0xffffffffffffffff);
  }
  FUN_180006240(param_1,"\\hkrmq_off",10);
  return;
}

