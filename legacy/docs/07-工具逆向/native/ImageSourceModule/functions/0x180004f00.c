// rea decompile_all
// name: FUN_180004f00
// address: 0x180004f00
// body: available
// range: 0x180004f00-0x180004ff6 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong FUN_180004f00(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  char *_Str1;
  undefined4 extraout_var;
  char *pcVar6;
  undefined4 extraout_var_00;
  char *_Str1_00;
  
  plVar4 = (longlong *)(**(code **)*param_2)(param_2);
  _Str1 = (char *)0x0;
  if (plVar4 != (longlong *)0x0) {
    lVar5 = (**(code **)(*param_1 + 0x30))(param_1);
    pcVar6 = (char *)0x0;
    if (lVar5 == 0) {
      pcVar6 = (char *)FUN_180003340((uint *)(param_1 + 3));
    }
    _Str1 = (char *)(**(code **)(*plVar4 + 0x30))(plVar4);
    _Str1_00 = (char *)0x0;
    if (_Str1 == (char *)0x0) {
      _Str1 = (char *)FUN_180003340((uint *)(plVar4 + 3));
      _Str1_00 = _Str1;
    }
    if (_Str1_00 != pcVar6) {
      iVar3 = strncmp(_Str1_00,pcVar6,0x7fffffff);
      _Str1 = (char *)CONCAT44(extraout_var,iVar3);
      if (iVar3 != 0) goto LAB_180004fe0;
    }
    lVar5 = param_1[0xe];
    for (lVar1 = plVar4[0xe]; (lVar2 = lVar1, lVar5 != 0 && (lVar2 = lVar5, lVar1 != 0));
        lVar1 = *(longlong *)(lVar1 + 0x40)) {
      pcVar6 = (char *)FUN_180003340((uint *)(lVar1 + 0x20));
      _Str1 = (char *)FUN_180003340((uint *)(lVar5 + 0x20));
      if (_Str1 != pcVar6) {
        iVar3 = strncmp(_Str1,pcVar6,0x7fffffff);
        _Str1 = (char *)CONCAT44(extraout_var_00,iVar3);
        if (iVar3 != 0) goto LAB_180004fe0;
      }
      lVar5 = *(longlong *)(lVar5 + 0x40);
    }
    if (lVar2 == 0) {
      return CONCAT71((int7)((ulonglong)_Str1 >> 8),1);
    }
  }
LAB_180004fe0:
  return (ulonglong)_Str1 & 0xffffffffffffff00;
}

