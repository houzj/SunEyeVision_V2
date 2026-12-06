// rea decompile_all
// name: FUN_180039710
// address: 0x180039710
// body: available
// range: 0x180039710-0x180039829 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180039710(void)

{
  undefined4 *puVar1;
  longlong lVar2;
  
  if (DAT_18005f2c0 != 0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)&DAT_18006ef20);
    DAT_18005f2c0 = 0;
  }
  if (DAT_18005f2d8 != 0) {
    if (DAT_18005f2b8 != 0) {
      WSACleanup();
      DAT_18005f2b8 = 0;
    }
    DAT_18005f2d8 = 0;
  }
  if (DAT_18005f2cc != 0) {
    lVar2 = 100;
    puVar1 = &DAT_18006ef70;
    do {
      FUN_18003cda0(puVar1);
      puVar1 = puVar1 + 0x28;
      lVar2 = lVar2 + -1;
    } while (lVar2 != 0);
    DeleteCriticalSection((LPCRITICAL_SECTION)&DAT_18006ef48);
    DAT_18005f2cc = 0;
  }
  if (DAT_18005f2d0 != 0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)&DAT_180072df0);
    DAT_18005f2d0 = 0;
  }
  if (DAT_18005f2c8 != 0) {
    if (DAT_18005f2bc != '\0') {
      TlsFree(DAT_18005c984);
      DAT_18005c984 = 0xffffffff;
      DAT_18005f2bc = '\0';
    }
    DAT_18005f2c8 = 0;
  }
  FUN_18003d470();
  if (DAT_18005f2e8 != (HMODULE)0x0) {
    FreeLibrary(DAT_18005f2e8);
    DAT_18005f2e8 = (HMODULE)0x0;
  }
  if (DAT_18005f2c4 != 0) {
    FUN_180039b60();
    DAT_18005f2c4 = 0;
  }
  return;
}

