// rea decompile_all
// name: FUN_180011860
// address: 0x180011860
// body: available
// range: 0x180011860-0x180011a39 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_180011860(longlong *param_1,FILE *param_2)

{
  int iVar1;
  undefined4 uVar2;
  size_t _Count;
  void *pvVar3;
  size_t sVar4;
  
  FUN_1800115b0((longlong)param_1);
  _fseeki64(param_2,0,0);
  iVar1 = fgetc(param_2);
  if ((iVar1 == -1) && (iVar1 = ferror(param_2), iVar1 != 0)) {
    FUN_180011cb0((longlong)param_1,5,0,(char *)0x0);
    return *(undefined4 *)((longlong)param_1 + 0x6c);
  }
  _fseeki64(param_2,0,2);
  _Count = _ftelli64(param_2);
  _fseeki64(param_2,0,0);
  if (_Count == 0xffffffffffffffff) {
    FUN_180011cb0((longlong)param_1,5,0,(char *)0x0);
    uVar2 = *(undefined4 *)((longlong)param_1 + 0x6c);
  }
  else if (_Count == 0xffffffffffffffff) {
    FUN_180011cb0((longlong)param_1,5,0,(char *)0x0);
    uVar2 = *(undefined4 *)((longlong)param_1 + 0x6c);
  }
  else if (_Count == 0) {
    FUN_180011cb0((longlong)param_1,0xd,0,(char *)0x0);
    uVar2 = *(undefined4 *)((longlong)param_1 + 0x6c);
  }
  else {
    pvVar3 = operator_new(_Count + 1);
    param_1[0x13] = (longlong)pvVar3;
    sVar4 = fread((void *)param_1[0x13],1,_Count,param_2);
    if (sVar4 == _Count) {
      *(undefined1 *)(param_1[0x13] + _Count) = 0;
      FUN_180011ec0(param_1);
      uVar2 = *(undefined4 *)((longlong)param_1 + 0x6c);
    }
    else {
      FUN_180011cb0((longlong)param_1,5,0,(char *)0x0);
      uVar2 = *(undefined4 *)((longlong)param_1 + 0x6c);
    }
  }
  return uVar2;
}

