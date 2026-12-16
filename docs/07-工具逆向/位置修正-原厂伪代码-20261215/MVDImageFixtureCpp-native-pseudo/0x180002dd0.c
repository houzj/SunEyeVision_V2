// rea decompile_all
// name: FUN_180002dd0
// address: 0x180002dd0
// body: available
// range: 0x180002dd0-0x180002eb9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180002dd0(undefined8 param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  char *_Filename;
  undefined8 uVar3;
  longlong lVar4;
  uint uVar5;
  char *pcVar6;
  
  if (param_2 == (char *)0x0) {
    return 0x80100006;
  }
  _Filename = _strdup(param_2);
  if (_Filename == (char *)0x0) {
    return 0x80100009;
  }
  lVar4 = -1;
  pcVar6 = _Filename;
  do {
    if (lVar4 == 0) break;
    lVar4 = lVar4 + -1;
    cVar1 = *pcVar6;
    pcVar6 = pcVar6 + 1;
  } while (cVar1 != '\0');
  uVar5 = 0;
  pcVar6 = _Filename;
  if (~(uint)lVar4 != 1) {
    do {
      if ((*pcVar6 == '\\') || (*pcVar6 == '/')) {
        *pcVar6 = '\0';
        iVar2 = _access(_Filename,0);
        if ((iVar2 != 0) && (iVar2 = _mkdir(_Filename), iVar2 != 0)) goto LAB_180002e86;
        *pcVar6 = '/';
      }
      uVar5 = uVar5 + 1;
      pcVar6 = pcVar6 + 1;
    } while (uVar5 < ~(uint)lVar4 - 1);
  }
  iVar2 = _access(_Filename,0);
  if ((iVar2 == 0) || (iVar2 = _mkdir(_Filename), iVar2 == 0)) {
    free(_Filename);
    uVar3 = 0;
  }
  else {
LAB_180002e86:
    free(_Filename);
    uVar3 = 0x80100009;
  }
  return uVar3;
}

