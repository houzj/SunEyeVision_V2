// rea decompile_all
// name: FUN_1800037a0
// address: 0x1800037a0
// body: available
// range: 0x1800037a0-0x180003972 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


byte * FUN_1800037a0(longlong param_1,byte *param_2,undefined8 *param_3)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  undefined8 *puVar4;
  byte *_Str1;
  
  piVar1 = (int *)(param_1 + 0xa0);
  iVar3 = *piVar1;
  _Str1 = param_2;
  while ((((uint)(int)(char)*_Str1 >> 7 & 1) == 0 && (iVar2 = isspace((uint)*_Str1), iVar2 != 0))) {
    if ((piVar1 != (int *)0x0) && (*_Str1 == 10)) {
      *piVar1 = *piVar1 + 1;
    }
    _Str1 = _Str1 + 1;
  }
  if (*_Str1 == 0) {
    *param_3 = 0;
    return _Str1;
  }
  if ((_Str1 == &DAT_18002dadc) || (iVar2 = strncmp((char *)_Str1,"<?",2), iVar2 == 0)) {
    puVar4 = FUN_180006be0(param_1,(longlong *)(param_1 + 0x288));
LAB_180003948:
    param_2 = _Str1 + 2;
LAB_18000394c:
    iVar3 = *piVar1;
  }
  else {
    if ((_Str1 == &DAT_18002dae0) || (iVar2 = strncmp((char *)_Str1,"<!--",4), iVar2 == 0)) {
      puVar4 = FUN_180006c80(param_1,(longlong *)(param_1 + 0x288));
      param_2 = _Str1 + 4;
      goto LAB_18000394c;
    }
    if ((_Str1 != (byte *)"<![CDATA[") && (iVar2 = strncmp((char *)_Str1,"<![CDATA[",9), iVar2 != 0)
       ) {
      if ((_Str1 == &DAT_18002daf4) || (iVar2 = strncmp((char *)_Str1,"<!",2), iVar2 == 0)) {
        puVar4 = FUN_180006dd0(param_1,(longlong *)(param_1 + 0x288));
        goto LAB_180003948;
      }
      if ((_Str1 != &DAT_18002daf8) && (iVar2 = strncmp((char *)_Str1,"<",1), iVar2 != 0)) {
        puVar4 = FUN_180006d20(param_1,(longlong *)(param_1 + 0x208));
        *(int *)(puVar4 + 6) = *piVar1;
        *piVar1 = iVar3;
        goto LAB_180003954;
      }
      puVar4 = FUN_180006e70(param_1,(longlong *)(param_1 + 0x108));
      param_2 = _Str1 + 1;
      goto LAB_18000394c;
    }
    puVar4 = FUN_180006d20(param_1,(longlong *)(param_1 + 0x208));
    param_2 = _Str1 + 9;
    iVar3 = *piVar1;
    *(undefined1 *)(puVar4 + 0xd) = 1;
  }
  *(int *)(puVar4 + 6) = iVar3;
LAB_180003954:
  *param_3 = puVar4;
  return param_2;
}

