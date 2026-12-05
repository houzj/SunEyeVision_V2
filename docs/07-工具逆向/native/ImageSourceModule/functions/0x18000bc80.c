// rea decompile_all
// name: FUN_18000bc80
// address: 0x18000bc80
// body: available
// range: 0x18000bc80-0x18000bd4f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000bcf9 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18000bd31 to 0x18000c250 FUN_18000c250 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Ghidra Listing reports a terminal call at 0x18000bd45 to 0x18000c250 FUN_18000c250 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000bc80(longlong *param_1)

{
  ulonglong uVar1;
  code *pcVar2;
  longlong lVar3;
  longlong lVar4;
  ulonglong uVar5;
  
  lVar4 = param_1[2] - param_1[1];
  lVar3 = lVar4 >> 0x3f;
  if (lVar4 / 0x310 + lVar3 != lVar3) {
    return;
  }
  lVar3 = (param_1[1] - *param_1) / 0x310;
  if (lVar3 == 0x5397829cbc14e5) {
    std::_Xlength_error("vector<T> too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  uVar1 = lVar3 + 1;
  uVar5 = (param_1[2] - *param_1) / 0x310;
  if (0x5397829cbc14e5 - (uVar5 >> 1) < uVar5) {
    uVar5 = 0;
    if (uVar1 != 0) {
      uVar5 = uVar1;
    }
    FUN_18000c250(param_1,uVar5);
    return;
  }
  uVar5 = uVar5 + (uVar5 >> 1);
  if (uVar5 < uVar1) {
    uVar5 = uVar1;
  }
  FUN_18000c250(param_1,uVar5);
  return;
}

