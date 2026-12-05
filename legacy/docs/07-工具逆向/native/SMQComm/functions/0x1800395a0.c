// rea decompile_all
// name: FUN_1800395a0
// address: 0x1800395a0
// body: available
// range: 0x1800395a0-0x180039700 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800395a0(void)

{
  undefined4 uVar1;
  int iVar2;
  undefined4 *puVar3;
  undefined1 auStack_1d8 [32];
  WSADATA local_1b8;
  ulonglong local_18;
  
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_1d8;
  DAT_18005f2cc = 0;
  DAT_18005f2d8 = 0;
  DAT_18005f2d0 = 0;
  DAT_18005f2c8 = 0;
  if (DAT_18005f2b8 == 0) {
    DAT_18005f2b8 = 1;
    iVar2 = WSAStartup(0x202,&local_1b8);
    uVar1 = DAT_18005c984;
    if (iVar2 != 0) goto LAB_1800396e0;
  }
  DAT_18005f2d8 = 1;
  iVar2 = FUN_1800383d0(&DAT_18006ef48);
  uVar1 = DAT_18005c984;
  if (iVar2 == 0) {
    puVar3 = &DAT_18006efa0;
    do {
      puVar3[-0xc] = 0;
      *puVar3 = 0;
      *(undefined8 *)(puVar3 + 0x1a) = 0;
      puVar3 = puVar3 + 0x28;
    } while ((longlong)puVar3 < 0x180072e20);
    DAT_18005f2cc = 1;
    iVar2 = FUN_18003d3f0();
    uVar1 = DAT_18005c984;
    if (iVar2 == 0) {
      DAT_18005f2d0 = 1;
      DAT_18005c984 = TlsAlloc();
      if (DAT_18005c984 == 0xffffffff) {
        uVar1 = 0xffffffff;
        if (DAT_18005f2bc == '\0') goto LAB_1800396e0;
      }
      else {
        DAT_18005f2bc = '\x01';
      }
      DAT_18005f2c8 = 1;
      DAT_18005f2e8 = LoadLibraryA("Iphlpapi.dll");
      if (DAT_18005f2e8 != (HMODULE)0x0) {
        DAT_18005f2f0 = GetProcAddress(DAT_18005f2e8,"GetAdaptersInfo");
        DAT_18005f2e0 = GetProcAddress(DAT_18005f2e8,"GetAdaptersAddresses");
      }
      return 0;
    }
  }
LAB_1800396e0:
  DAT_18005c984 = uVar1;
  FUN_180039710();
  return 0xffffffff;
}

