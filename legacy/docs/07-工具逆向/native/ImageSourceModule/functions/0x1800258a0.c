// rea decompile_all
// name: FUN_1800258a0
// address: 0x1800258a0
// body: available
// range: 0x1800258a0-0x1800259b4 inclusive
// range: 0x1800259b6-0x1800259bf inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800259b0 to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800259bb to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_1800258a0(longlong *param_1,LPCSTR param_2)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong lVar4;
  
  if (param_2 != (LPCSTR)0x0) {
    iVar3 = MultiByteToWideChar(3,0,param_2,-1,(LPWSTR)0x0,0);
    iVar3 = iVar3 + -1;
    if (0 < iVar3) {
      if ((int)(1U - *(int *)(*param_1 + -8) | *(int *)(*param_1 + -0xc) - iVar3) < 0) {
        FUN_1800266f0(param_1,iVar3);
      }
      MultiByteToWideChar(3,0,param_2,-1,(LPWSTR)*param_1,iVar3);
      if (iVar3 <= *(int *)(*param_1 + -0xc)) {
        *(int *)(*param_1 + -0x10) = iVar3;
        *(undefined2 *)(*param_1 + (longlong)iVar3 * 2) = 0;
        return param_1;
      }
                    /* WARNING: Subroutine does not return */
      FUN_18000c580(0x80070057);
    }
  }
  lVar4 = *param_1;
  plVar2 = *(longlong **)(lVar4 + -0x18);
  if (*(int *)(lVar4 + -0x10) != 0) {
    if (*(int *)(lVar4 + -8) < 0) {
      if (*(int *)(lVar4 + -0xc) < 0) {
                    /* WARNING: Subroutine does not return */
        FUN_18000c580(0x80070057);
      }
      *(undefined4 *)(lVar4 + -0x10) = 0;
      *(undefined2 *)*param_1 = 0;
    }
    else {
      LOCK();
      piVar1 = (int *)(lVar4 + -8);
      iVar3 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0 || SCARRY4(iVar3,-1) != *piVar1 < 0) {
        (**(code **)(**(longlong **)(lVar4 + -0x18) + 8))();
      }
      lVar4 = (**(code **)(*plVar2 + 0x18))(plVar2);
      *param_1 = lVar4 + 0x18;
    }
  }
  return param_1;
}

