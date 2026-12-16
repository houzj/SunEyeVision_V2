// rea decompile_all
// name: FUN_1800025b0
// address: 0x1800025b0
// body: available
// range: 0x1800025b0-0x18000269b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_1800025b0(int param_1)

{
  if (param_1 < 0x12d) {
    if (param_1 == 300) {
      return 300;
    }
    switch(param_1) {
    case 1:
      return 1;
    case 2:
      return 2;
    case 3:
      return 3;
    case 100:
      return 100;
    case 0x65:
      return 0x65;
    case 0x66:
      return 0x66;
    case 0x67:
      return 0x67;
    case 0x68:
      return 0x68;
    case 0x69:
      return 0x69;
    case 200:
      return 200;
    case 0xc9:
      return 0xc9;
    case 0xca:
      return 0xca;
    case 0xcb:
      return 0xcb;
    case 0xcc:
      return 0xcc;
    case 0xcd:
      return 0xcd;
    }
  }
  else {
    switch(param_1) {
    case 0x12d:
      return 0x12d;
    case 0x12e:
      return 0x12e;
    case 0x12f:
      return 0x12f;
    case 0x130:
      return 0x130;
    case 0x131:
      return 0x131;
    case 0x132:
      return 0x132;
    case 0x133:
      return 0x133;
    }
  }
  return 0;
}

