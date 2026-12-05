// rea decompile_all
// name: FUN_18003b380
// address: 0x18003b380
// body: available
// range: 0x18003b380-0x18003b425 inclusive
// range: 0x18003b427-0x18003b476 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18003b420 to EXTERNAL:0x49 MSVCP120.DLL::std::_Xbad_alloc (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18003b380(undefined8 param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  void *pvVar4;
  
  if ((((int)DAT_18005f440 + (int)DAT_18005f438 & 1U) == 0) &&
     (DAT_18005f430 <= DAT_18005f440 + 2U >> 1)) {
    FUN_18003b650();
  }
  DAT_18005f438 = DAT_18005f438 & DAT_18005f430 * 2 - 1;
  uVar1 = DAT_18005f438 + DAT_18005f440;
  lVar3 = (DAT_18005f430 - 1 & uVar1 >> 1) * 8;
  if (*(longlong *)(lVar3 + DAT_18005f428) == 0) {
    pvVar4 = operator_new(0x10);
    if (pvVar4 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *(void **)(lVar3 + DAT_18005f428) = pvVar4;
  }
  puVar2 = (undefined8 *)(*(longlong *)(lVar3 + DAT_18005f428) + (ulonglong)((uint)uVar1 & 1) * 8);
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = *param_2;
  }
  DAT_18005f440 = DAT_18005f440 + 1;
  return;
}

