// rea decompile_all
// name: __report_gsfailure
// address: 0x18000d1cc
// body: available
// range: 0x18000d1cc-0x18000d29c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* Library Function - Single Match
    __report_gsfailure
   
   Library: Visual Studio 2012 Release */

void __cdecl __report_gsfailure(uintptr_t _StackCookie)

{
  code *pcVar1;
  BOOL BVar2;
  undefined1 *puVar3;
  undefined1 auStack_38 [8];
  undefined1 auStack_30 [48];
  
  puVar3 = auStack_38;
  BVar2 = IsProcessorFeaturePresent(0x17);
  if (BVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)(2);
    puVar3 = auStack_30;
  }
  *(undefined8 *)(puVar3 + -8) = 0x18000d1f6;
  __crtCapturePreviousContext((CONTEXT *)&DAT_18001d160);
  _DAT_18001d0d0 = *(undefined8 *)(puVar3 + 0x38);
  _DAT_18001d1f8 = puVar3 + 0x40;
  _DAT_18001d1e0 = *(undefined8 *)(puVar3 + 0x40);
  _DAT_18001d0c0 = 0xc0000409;
  _DAT_18001d0c4 = 1;
  _DAT_18001d0d8 = 1;
  DAT_18001d0e0 = 2;
  *(undefined8 *)(puVar3 + 0x20) = DAT_18001c000;
  *(undefined8 *)(puVar3 + 0x28) = DAT_18001c008;
  *(undefined8 *)(puVar3 + -8) = 0x18000d298;
  DAT_18001d258 = _DAT_18001d0d0;
  __raise_securityfailure((EXCEPTION_POINTERS *)&PTR_DAT_18000f3e8);
  return;
}

