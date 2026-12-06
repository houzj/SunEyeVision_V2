// rea decompile_all
// name: HKR_MQ_Fini
// address: 0x18002af70
// body: available
// range: 0x18002af70-0x18002afe6 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002afe2 to 0x18001a220 FUN_18001a220 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void HKR_MQ_Fini(void)

{
  undefined8 uVar1;
  char cVar2;
  
                    /* 0x2af70  7  HKR_MQ_Fini */
  FUN_18002b010();
  cVar2 = FUN_180002bf0(2);
  if (cVar2 != '\0') {
    uVar1 = FUN_180002910();
    FUN_180002af0(uVar1,2,"[%s@%d] ------call PrintCallFini","CCommFactory::PrintCallFini",0x122);
  }
  uVar1 = FUN_180005e30();
  FUN_180028b50(uVar1);
  uVar1 = FUN_180005ec0();
  FUN_18002a360(uVar1);
  uVar1 = FUN_180005ca0();
  FUN_18002cab0(uVar1);
  uVar1 = FUN_18002b010();
  FUN_18001a220(uVar1);
  return;
}

