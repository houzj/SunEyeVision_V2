// rea decompile_all
// name: FUN_180026550
// address: 0x180026550
// body: available
// range: 0x180026550-0x18002666a inclusive
// range: 0x18002666c-0x180026675 inclusive
// range: 0x180026677-0x180026680 inclusive
// range: 0x180026682-0x18002668b inclusive
// range: 0x18002668d-0x180026696 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180026666 to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180026671 to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18002667c to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180026687 to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180026692 to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x000180026661) */

undefined8 FUN_180026550(longlong *param_1,HMODULE param_2,uint param_3)

{
  wchar_t *_S2;
  ushort uVar1;
  uint uVar2;
  errno_t eVar3;
  HRSRC pHVar4;
  ushort *puVar5;
  longlong lVar6;
  uint uVar7;
  
  pHVar4 = FindResourceW(param_2,(LPCWSTR)(ulonglong)(ushort)((short)(param_3 >> 4) + 1),
                         (LPCWSTR)0x6);
  if ((pHVar4 == (HRSRC)0x0) ||
     (puVar5 = FUN_18000c5a0(param_2,pHVar4,param_3), puVar5 == (ushort *)0x0)) {
    return 0;
  }
  uVar1 = *puVar5;
  uVar7 = (uint)uVar1;
  if ((int)(1U - *(int *)(*param_1 + -8) | *(int *)(*param_1 + -0xc) - uVar7) < 0) {
    FUN_1800266f0(param_1,uVar7);
  }
  uVar2 = (uint)*puVar5;
  lVar6 = 0;
  _S2 = (wchar_t *)(puVar5 + 1);
  if (*puVar5 == 0xffffffff) {
    if (_S2 != (wchar_t *)0x0) {
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (_S2[lVar6] != L'\0');
    }
    uVar2 = (int)lVar6 + 1;
  }
  eVar3 = wmemcpy_s((wchar_t *)*param_1,(ulonglong)uVar1,_S2,(longlong)(int)uVar2);
  if (eVar3 != 0) {
    if (eVar3 == 0xc) {
                    /* WARNING: Subroutine does not return */
      FUN_18000c580(0x8007000e);
    }
    if ((eVar3 == 0x16) || (eVar3 == 0x22)) {
                    /* WARNING: Subroutine does not return */
      FUN_18000c580(0x80070057);
    }
    if (eVar3 != 0x50) {
                    /* WARNING: Subroutine does not return */
      FUN_18000c580(0x80004005);
    }
  }
  if ((int)uVar7 <= *(int *)(*param_1 + -0xc)) {
    *(uint *)(*param_1 + -0x10) = (uint)uVar1;
    *(undefined2 *)(*param_1 + (ulonglong)uVar1 * 2) = 0;
    return 1;
  }
                    /* WARNING: Subroutine does not return */
  FUN_18000c580(0x80070057);
}

