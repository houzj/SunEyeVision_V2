// rea decompile_all
// name: FUN_180001520
// address: 0x180001520
// body: available
// range: 0x180001520-0x1800015d8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800015d4 to 0x18000cd04 atexit (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180001520(void)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined **ppuVar3;
  undefined8 local_res8;
  
  DAT_18001d8f0 = (longlong *)0x0;
  _DAT_18001d8f8 = 0;
  DAT_18001d8f0 = (longlong *)FUN_180004090();
  ppuVar3 = (undefined **)&DAT_18001c1d0;
  do {
    plVar1 = DAT_18001d8f0;
    plVar2 = (longlong *)FUN_180004730(&DAT_18001d8f0,ppuVar3);
    FUN_180005e00((longlong *)&DAT_18001d8f0,&local_res8,plVar1,(int *)((longlong)plVar2 + 0x1c),
                  plVar2);
    ppuVar3 = ppuVar3 + 1;
  } while (ppuVar3 != &PTR_vftable_18001c220);
  atexit(FUN_18000e5b0);
  return;
}

