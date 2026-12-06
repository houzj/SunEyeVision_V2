// rea decompile_all
// name: FUN_1800030c0
// address: 0x1800030c0
// body: available
// range: 0x1800030c0-0x180003181 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


char * FUN_1800030c0(uint *param_1,char *param_2,char *param_3,uint param_4,int *param_5)

{
  char cVar1;
  char cVar2;
  int iVar3;
  char *_Str1;
  size_t _MaxCount;
  
  cVar1 = *param_3;
  _MaxCount = 0xffffffffffffffff;
  do {
    _MaxCount = _MaxCount + 1;
  } while (param_3[_MaxCount] != '\0');
  cVar2 = *param_2;
  _Str1 = param_2;
  while( true ) {
    if (cVar2 == '\0') {
      return (char *)0x0;
    }
    if ((cVar2 == cVar1) && (iVar3 = strncmp(_Str1,param_3,_MaxCount), iVar3 == 0)) break;
    if (*_Str1 == '\n') {
      *param_5 = *param_5 + 1;
    }
    cVar2 = _Str1[1];
    _Str1 = _Str1 + 1;
  }
  if ((*param_1 & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 2));
  }
  *(char **)(param_1 + 2) = param_2;
  *(char **)(param_1 + 4) = _Str1;
  *param_1 = param_4 | 0x100;
  return _Str1 + _MaxCount;
}

