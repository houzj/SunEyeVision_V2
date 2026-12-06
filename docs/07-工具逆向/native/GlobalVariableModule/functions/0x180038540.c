// rea decompile_all
// name: FUN_180038540
// address: 0x180038540
// body: available
// range: 0x180038540-0x180038648 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


uint FUN_180038540(_String_val<std::_Simple_types<char>_> *param_1,ulonglong param_2,
                  ulonglong param_3,void *param_4,ulonglong param_5)

{
  char *pcVar1;
  ulonglong local_res18;
  uint local_28;
  uint local_24;
  uint local_20;
  ulonglong local_18;
  
  if (*(ulonglong *)(param_1 + 0x10) < param_2) {
    FUN_1800063d0();
  }
  local_res18 = param_3;
  if (*(longlong *)(param_1 + 0x10) - param_2 < param_3) {
    local_res18 = *(longlong *)(param_1 + 0x10) - param_2;
  }
  if (local_res18 < param_5) {
    local_18 = local_res18;
  }
  else {
    local_18 = param_5;
  }
  pcVar1 = std::_String_val<std::_Simple_types<char>_>::_Myptr(param_1);
  local_20 = FUN_180001750(pcVar1 + param_2,param_4,local_18);
  if (local_20 == 0) {
    if (local_res18 < param_5) {
      local_24 = 0xffffffff;
    }
    else {
      local_28 = (uint)(local_res18 != param_5);
      local_24 = local_28;
    }
    local_20 = local_24;
  }
  return local_20;
}

