// rea decompile_all
// name: FUN_180009ba0
// address: 0x180009ba0
// body: available
// range: 0x180009ba0-0x180009c4f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180009ba0(undefined8 param_1,char *param_2,undefined4 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  ulonglong *puVar3;
  ulonglong uVar4;
  
  lVar1 = DAT_18001d650;
  if (param_2 == (char *)0x0) {
    return 0xe0000001;
  }
  if (*(char *)(DAT_18001d650 + 8) != '\0') {
    return 0;
  }
  if (*param_2 == '\0') {
    uVar4 = 0;
  }
  else {
    uVar4 = 0xffffffffffffffff;
    do {
      uVar4 = uVar4 + 1;
    } while (param_2[uVar4] != '\0');
  }
  puVar3 = (ulonglong *)(DAT_18001d650 + 0x10);
  FUN_180006840(puVar3,param_2,uVar4);
  if (DAT_18001d770 == (code *)0x0) {
    return 0xe000000f;
  }
  if (0xf < *(ulonglong *)(lVar1 + 0x28)) {
    puVar3 = (ulonglong *)*puVar3;
  }
  uVar2 = (*DAT_18001d770)(puVar3,param_3);
  if ((int)uVar2 == 0) {
    *(undefined1 *)(lVar1 + 8) = 1;
  }
  return uVar2;
}

