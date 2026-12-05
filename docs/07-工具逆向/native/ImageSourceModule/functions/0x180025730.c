// rea decompile_all
// name: FUN_180025730
// address: 0x180025730
// body: available
// range: 0x180025730-0x180025811 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong FUN_180025730(undefined8 *param_1,char *param_2,ulonglong param_3,ulonglong param_4)

{
  int iVar1;
  undefined8 *puVar2;
  void *_Buf1;
  ulonglong uVar3;
  size_t _MaxCount;
  void *_Buf;
  
  if ((param_4 == 0) && (param_3 <= (ulonglong)param_1[2])) {
    return param_3;
  }
  if ((param_3 < (ulonglong)param_1[2]) && (uVar3 = param_1[2] - param_3, param_4 <= uVar3)) {
    _MaxCount = uVar3 + (1 - param_4);
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    _Buf = (void *)((longlong)puVar2 + param_3);
    while ((_MaxCount != 0 && (_Buf1 = memchr(_Buf,(int)*param_2,_MaxCount), _Buf1 != (void *)0x0)))
    {
      if ((param_4 == 0) || (iVar1 = memcmp(_Buf1,param_2,param_4), iVar1 == 0)) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)_Buf1 - (longlong)param_1;
      }
      _MaxCount = (longlong)_Buf + _MaxCount + (-1 - (longlong)_Buf1);
      _Buf = (void *)((longlong)_Buf1 + 1);
    }
  }
  return 0xffffffffffffffff;
}

