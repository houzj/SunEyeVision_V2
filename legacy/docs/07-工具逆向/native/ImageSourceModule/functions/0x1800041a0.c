// rea decompile_all
// name: FUN_1800041a0
// address: 0x1800041a0
// body: available
// range: 0x1800041a0-0x18000422b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_1800041a0(longlong *param_1,longlong *param_2)

{
  int iVar1;
  longlong *plVar2;
  longlong lVar3;
  char *_Str2;
  char *_Str1;
  undefined4 extraout_var;
  
  plVar2 = (longlong *)(**(code **)(*param_2 + 0x10))(param_2);
  _Str1 = (char *)0x0;
  if (plVar2 != (longlong *)0x0) {
    lVar3 = (**(code **)(*param_1 + 0x30))(param_1);
    if (lVar3 == 0) {
      _Str2 = (char *)FUN_180003340((uint *)(param_1 + 3));
    }
    else {
      _Str2 = (char *)0x0;
    }
    lVar3 = (**(code **)(*plVar2 + 0x30))(plVar2);
    if (lVar3 == 0) {
      _Str1 = (char *)FUN_180003340((uint *)(plVar2 + 3));
    }
    else {
      _Str1 = (char *)0x0;
    }
    if (_Str1 != _Str2) {
      iVar1 = strncmp(_Str1,_Str2,0x7fffffff);
      _Str1 = (char *)CONCAT44(extraout_var,iVar1);
      if (iVar1 != 0) goto LAB_18000421f;
    }
    return CONCAT71((int7)((ulonglong)_Str1 >> 8),1);
  }
LAB_18000421f:
  return (ulonglong)_Str1 & 0xffffffffffffff00;
}

