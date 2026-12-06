// rea decompile_all
// name: FUN_180008580
// address: 0x180008580
// body: available
// range: 0x180008580-0x180008619 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180008580(undefined8 *param_1,undefined8 *param_2,longlong param_3)

{
  undefined8 *local_38;
  longlong local_30;
  longlong local_28;
  undefined1 local_20;
  undefined4 local_1c;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  local_30 = param_1[2];
  if (local_30 == 0) {
    FUN_180009550(param_1,param_3);
    goto LAB_180008606;
  }
  local_1c = 0;
  if (param_3 < 0) {
    local_20 = 0x2d;
    local_28 = -param_3;
LAB_1800085e3:
    local_1c = 1;
  }
  else {
    local_28 = param_3;
    if ((*(byte *)(local_30 + 0x10) & 1) != 0) {
      local_20 = 0x20;
      if ((*(byte *)(local_30 + 0x10) & 2) != 0) {
        local_20 = 0x2b;
      }
      goto LAB_1800085e3;
    }
  }
  local_38 = param_1;
  FUN_1800092c0(*(undefined1 *)(local_30 + 0x11),&local_38);
LAB_180008606:
  *param_2 = *param_1;
  return param_2;
}

