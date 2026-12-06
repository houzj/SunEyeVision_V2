// rea decompile_all
// name: FUN_18002b080
// address: 0x18002b080
// body: available
// range: 0x18002b080-0x18002b1b1 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_18002b080(undefined8 *param_1,undefined4 param_2)

{
  DWORD DVar1;
  _FILETIME local_res8;
  
  *param_1 = 0x686b726d;
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0x80;
  param_1[5] = 0;
  *(undefined2 *)(param_1 + 6) = 0x100;
  *(undefined1 *)((longlong)param_1 + 0x32) = 1;
  param_1[7] = 0;
  param_1[8] = 0xffffffffffffffff;
  param_1[9] = 0;
  FUN_1800383d0(param_1 + 10);
  param_1[0xf] = 0;
  FUN_1800383d0(param_1 + 0x10);
  param_1[0x15] = 0;
  *(undefined4 *)(param_1 + 0x16) = 5000;
  param_1[0x17] = 0xffffffffffffffff;
  param_1[0x18] = 0;
  param_1[0x19] = 0;
  param_1[0x1a] = 0;
  param_1[0x1b] = 0;
  GetSystemTimeAsFileTime(&local_res8);
  *(undefined4 *)(param_1 + 0x1d) = 0xffffffff;
  *(undefined4 *)((longlong)param_1 + 0xec) = param_2;
  param_1[0x1e] = 0;
  param_1[0x1f] = 0;
  param_1[0x20] = 0;
  param_1[0x1c] = (longlong)local_res8 / 10 + -0x295e9648864000;
  DVar1 = GetTickCount();
  *(DWORD *)(param_1 + 0x15) = DVar1;
  return param_1;
}

