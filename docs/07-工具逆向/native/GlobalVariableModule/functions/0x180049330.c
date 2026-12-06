// rea decompile_all
// name: FUN_180049330
// address: 0x180049330
// body: available
// range: 0x180049330-0x1800495c7 inclusive
// range: 0x1800495cd-0x18004969a inclusive
// range: 0x18004969d-0x1800497ba inclusive
// range: 0x1800497bd-0x1800497f7 inclusive
// range: 0x1800497fa-0x180049801 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x000180049545) */

undefined8 *
FUN_180049330(longlong *param_1,undefined8 *param_2,char param_3,undefined8 param_4,void *param_5)

{
  longlong *plVar1;
  char local_118;
  undefined1 local_117;
  undefined1 local_116;
  char local_115;
  char local_114;
  undefined1 local_113;
  undefined1 local_112 [2];
  char local_110;
  undefined1 local_10f [7];
  longlong local_108;
  undefined1 local_100;
  undefined1 local_ff [7];
  longlong local_f8;
  uint local_f0;
  longlong local_e8;
  longlong local_e0;
  _String_val<std::_Simple_types<char>_> *local_d8;
  undefined8 local_d0;
  undefined8 *local_c8;
  _String_val<std::_Simple_types<char>_> *local_c0;
  longlong local_b8;
  undefined8 local_b0;
  _String_val<std::_Simple_types<char>_> *local_a8;
  _String_val<std::_Simple_types<char>_> *local_a0;
  _String_val<std::_Simple_types<char>_> *local_98;
  longlong *local_90;
  undefined8 local_88;
  undefined8 local_78;
  char *local_70;
  undefined8 *local_68;
  _String_val<std::_Simple_types<char>_> *local_60;
  longlong *local_50;
  longlong *local_48;
  undefined8 local_40;
  undefined8 local_38;
  undefined8 local_30;
  undefined8 local_28 [2];
  undefined8 local_18 [3];
  
  local_38 = 0xfffffffffffffffe;
  local_50 = (longlong *)FUN_180008180(param_1);
  local_108 = *local_50;
  local_f8 = *param_1;
  local_118 = '\x01';
  while (local_70 = (char *)FUN_1800081a0(local_108), *local_70 == '\0') {
    local_f8 = local_108;
    if (param_3 == '\0') {
      local_60 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_108);
      local_a0 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,param_4);
      local_40 = FUN_180001580(param_1,&local_100);
      local_118 = FUN_180039f60(local_40,local_a0,local_60);
      local_115 = local_118;
    }
    else {
      local_c0 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,param_4);
      local_d8 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_108);
      local_b0 = FUN_180001580(param_1,local_10f);
      local_110 = FUN_180039f60(local_b0,local_d8,local_c0);
      local_118 = local_110 == '\0';
      local_f0 = (uint)(byte)local_118;
    }
    if (local_118 == '\0') {
      local_48 = (longlong *)FUN_1800081b0(local_108);
      local_e0 = *local_48;
    }
    else {
      local_90 = (longlong *)FUN_180002550(local_108);
      local_e0 = *local_90;
    }
    local_108 = local_e0;
  }
  FUN_180007c10(&local_e8,local_f8);
  if (local_118 != '\0') {
    plVar1 = FUN_18000b560(param_1,&local_30);
    local_113 = FUN_180007050(&local_e8,plVar1);
    if ((bool)local_113) {
      local_116 = 1;
      local_d0 = FUN_180002550(param_4);
      local_c8 = FUN_180048f00(param_1,local_28,'\x01',local_f8,local_d0,param_5);
      FUN_18000cb50(param_2,local_c8,&local_116);
      return param_2;
    }
    FUN_18000c9e0(&local_e8);
  }
  local_a8 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,param_4);
  local_b8 = FUN_180007090(&local_e8);
  local_98 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_b8);
  local_88 = FUN_180001580(param_1,local_ff);
  local_114 = FUN_180039f60(local_88,local_98,local_a8);
  if (local_114 == '\0') {
    FUN_180047c80(param_1,param_5);
    local_117 = 0;
    FUN_18000cb50(param_2,&local_e8,&local_117);
  }
  else {
    local_112[0] = 1;
    local_78 = FUN_180002550(param_4);
    local_68 = FUN_180048f00(param_1,local_18,local_118,local_f8,local_78,param_5);
    FUN_18000cb50(param_2,local_68,local_112);
  }
  return param_2;
}

