// rea decompile_all
// name: FUN_1800353c0
// address: 0x1800353c0
// body: available
// range: 0x1800353c0-0x1800354d2 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800354c8 to EXTERNAL:0x9f MSVCR120.DLL::terminate (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x000180035474) */

void FUN_1800353c0(_Container_base0 *param_1,_Container_base0 *param_2)

{
  char cVar1;
  undefined1 local_18;
  undefined1 local_17 [7];
  undefined8 local_10;
  
  if (param_1 != param_2) {
    local_10 = Getal(param_2,&local_18);
    Getal(param_1,local_17);
    cVar1 = operator==<>();
    if (cVar1 == '\0') {
                    /* WARNING: Subroutine does not return */
      terminate();
    }
    std::_Container_base0::_Swap_all(param_1,param_2);
    FUN_18003fef0((undefined8 *)param_1,(undefined8 *)param_2);
    FUN_18003fef0((undefined8 *)(param_1 + 8),(undefined8 *)(param_2 + 8));
    FUN_18003fef0((undefined8 *)(param_1 + 0x10),(undefined8 *)(param_2 + 0x10));
  }
  return;
}

