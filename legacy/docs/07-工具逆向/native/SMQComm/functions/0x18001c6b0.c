// rea decompile_all
// name: FUN_18001c6b0
// address: 0x18001c6b0
// body: available
// range: 0x18001c6b0-0x18001c6f0 inclusive
// range: 0x18001c6f2-0x18001c77e inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001c6eb to EXTERNAL:0x49 MSVCP120.DLL::std::_Xbad_alloc (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18001c6b0(longlong *param_1,ulonglong param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  void *pvVar3;
  longlong *plVar4;
  longlong lVar5;
  
  pvVar3 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0x1fffffffffffffff < param_2 || (pvVar3 = operator_new(param_2 * 8), pvVar3 == (void *)0x0)))
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_180021420(*param_1,param_1[1],pvVar3);
  plVar4 = (longlong *)*param_1;
  plVar1 = (longlong *)param_1[1];
  lVar5 = (longlong)plVar1 - (longlong)plVar4;
  if (plVar4 != (longlong *)0x0) {
    for (; plVar4 != plVar1; plVar4 = plVar4 + 1) {
      puVar2 = (undefined8 *)*plVar4;
      if (puVar2 != (undefined8 *)0x0) {
        (**(code **)*puVar2)(puVar2,1);
      }
    }
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)((longlong)pvVar3 + param_2 * 8);
  param_1[1] = (longlong)((longlong)pvVar3 + (lVar5 >> 3) * 8);
  *param_1 = (longlong)pvVar3;
  return;
}

