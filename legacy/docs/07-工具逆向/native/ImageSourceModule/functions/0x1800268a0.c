// rea decompile_all
// name: FUN_1800268a0
// address: 0x1800268a0
// body: available
// range: 0x1800268a0-0x180026943 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002693f to 0x1800269f0 FUN_1800269f0 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800268a0(undefined8 *param_1,int param_2)

{
  int *piVar1;
  int iVar2;
  void *_Src;
  rsize_t _DstSize;
  undefined8 *puVar3;
  longlong lVar4;
  
  _Src = (void *)*param_1;
  iVar2 = *(int *)((longlong)_Src + -0x10);
  puVar3 = (undefined8 *)(**(code **)(**(longlong **)((longlong)_Src + -0x18) + 0x20))();
  lVar4 = (**(code **)*puVar3)(puVar3,param_2,2);
  if (lVar4 != 0) {
    if (iVar2 < param_2) {
      param_2 = iVar2;
    }
    _DstSize = (longlong)(param_2 + 1) * 2;
    memcpy_s((void *)(lVar4 + 0x18),_DstSize,_Src,_DstSize);
    *(int *)(lVar4 + 8) = iVar2;
    LOCK();
    piVar1 = (int *)((longlong)_Src + -8);
    iVar2 = *piVar1;
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0 || SCARRY4(iVar2,-1) != *piVar1 < 0) {
      (**(code **)(**(longlong **)((longlong)_Src + -0x18) + 8))
                (*(longlong **)((longlong)_Src + -0x18),(longlong)_Src + -0x18);
    }
    *param_1 = (void *)(lVar4 + 0x18);
    return;
  }
                    /* WARNING: Subroutine does not return */
  FUN_1800269f0();
}

