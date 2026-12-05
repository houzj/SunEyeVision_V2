// rea decompile_all
// name: FUN_180042b40
// address: 0x180042b40
// body: available
// range: 0x180042b40-0x180042be6 inclusive
// range: 0x180042bec-0x180043081 inclusive
// range: 0x180043084-0x1800430f4 inclusive
// range: 0x1800430fa-0x180043335 inclusive
// range: 0x180043338-0x1800433a5 inclusive
// range: 0x1800433a8-0x180043832 inclusive
// range: 0x180043835-0x1800438a5 inclusive
// range: 0x1800438ab-0x180043aec inclusive
// range: 0x180043aef-0x180043bb1 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x000180042bf6) */
/* WARNING: Removing unreachable block (ram,0x000180042d34) */
/* WARNING: Removing unreachable block (ram,0x000180042e79) */
/* WARNING: Removing unreachable block (ram,0x000180042f10) */
/* WARNING: Removing unreachable block (ram,0x000180042fc6) */
/* WARNING: Removing unreachable block (ram,0x000180043084) */
/* WARNING: Removing unreachable block (ram,0x000180043014) */
/* WARNING: Removing unreachable block (ram,0x0001800430fa) */
/* WARNING: Removing unreachable block (ram,0x00018004318b) */
/* WARNING: Removing unreachable block (ram,0x0001800431e0) */
/* WARNING: Removing unreachable block (ram,0x000180043274) */
/* WARNING: Removing unreachable block (ram,0x000180043338) */
/* WARNING: Removing unreachable block (ram,0x0001800432c5) */
/* WARNING: Removing unreachable block (ram,0x0001800433a8) */
/* WARNING: Removing unreachable block (ram,0x000180042d6a) */
/* WARNING: Removing unreachable block (ram,0x000180042e00) */
/* WARNING: Removing unreachable block (ram,0x000180042e74) */
/* WARNING: Removing unreachable block (ram,0x000180042c2c) */
/* WARNING: Removing unreachable block (ram,0x000180042cb9) */
/* WARNING: Removing unreachable block (ram,0x000180042d2a) */
/* WARNING: Removing unreachable block (ram,0x0001800433ad) */

undefined8 *
FUN_180042b40(longlong *param_1,undefined8 *param_2,longlong param_3,undefined8 param_4,
             void *param_5)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong local_res18;
  undefined8 local_res20;
  longlong local_340;
  char local_338;
  undefined1 local_337;
  char local_335;
  char local_333;
  char local_331;
  char local_32e;
  char local_32d;
  undefined1 local_32a;
  undefined1 local_328;
  undefined1 local_325 [2];
  undefined1 local_323 [2];
  undefined1 local_321;
  undefined1 local_320;
  undefined1 local_31f [2];
  undefined1 local_31d [13];
  undefined8 local_310;
  undefined8 local_308;
  longlong local_2f8;
  longlong *local_2e8;
  _String_val<std::_Simple_types<char>_> *local_2d8;
  _String_val<std::_Simple_types<char>_> *local_2c8;
  undefined8 local_2b8;
  undefined8 local_2a8;
  longlong *local_298;
  longlong local_288;
  _String_val<std::_Simple_types<char>_> *local_278;
  _String_val<std::_Simple_types<char>_> *local_268;
  undefined8 local_258;
  longlong *local_248;
  longlong local_238;
  _String_val<std::_Simple_types<char>_> *local_228;
  _String_val<std::_Simple_types<char>_> *local_218;
  undefined8 local_210;
  undefined8 local_208;
  longlong local_1f8;
  longlong *local_1e8;
  char *local_1d8;
  undefined8 local_1c8;
  longlong local_1b8;
  undefined8 local_1a8;
  _String_val<std::_Simple_types<char>_> *local_1a0;
  longlong local_198;
  longlong local_188;
  _String_val<std::_Simple_types<char>_> *local_178;
  _String_val<std::_Simple_types<char>_> *local_168;
  undefined8 local_158;
  longlong *local_148;
  longlong local_138;
  _String_val<std::_Simple_types<char>_> *local_128;
  _String_val<std::_Simple_types<char>_> *local_118;
  undefined8 local_108;
  longlong local_f8;
  longlong *local_e8;
  longlong local_e0;
  char *local_d8;
  undefined8 local_c8;
  longlong local_b8;
  undefined8 local_a8;
  longlong local_98;
  _String_val<std::_Simple_types<char>_> *local_60;
  undefined8 local_50;
  undefined8 local_48 [2];
  undefined8 local_38 [2];
  undefined8 local_28 [2];
  undefined8 local_18 [3];
  
  local_50 = 0xfffffffffffffffe;
  local_res18 = param_3;
  local_res20 = param_4;
  FUN_18000b840(&local_340);
  lVar1 = FUN_180001b00((longlong)param_1);
  if (lVar1 == 0) {
    local_210 = FUN_180002550(local_res20);
    FUN_180048f00(param_1,param_2,'\x01',*param_1,local_210,param_5);
    return param_2;
  }
  plVar2 = FUN_18000b560(param_1,local_48);
  local_328 = FUN_180007050(&local_res18,plVar2);
  if ((bool)local_328) {
    local_e0 = FUN_180007090(&local_res18);
    local_1a0 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_e0);
    local_60 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,local_res20);
    local_310 = FUN_180001580(param_1,&local_320);
    local_32e = FUN_180039f60(local_310,local_60,local_1a0);
    if (local_32e != '\0') {
      local_308 = FUN_180002550(local_res20);
      local_2f8 = FUN_180007090(&local_res18);
      FUN_180048f00(param_1,param_2,'\x01',local_2f8,local_308,param_5);
      return param_2;
    }
    local_32e = 0;
  }
  else {
    plVar2 = FUN_180006d70(param_1,local_38);
    local_32a = FUN_180007050(&local_res18,plVar2);
    if ((bool)local_32a) {
      local_2d8 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,local_res20);
      local_2e8 = (longlong *)FUN_18000b610(param_1);
      local_2c8 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,*local_2e8);
      local_2b8 = FUN_180001580(param_1,local_325);
      local_333 = FUN_180039f60(local_2b8,local_2c8,local_2d8);
      if (local_333 != '\0') {
        local_2a8 = FUN_180002550(local_res20);
        local_298 = (longlong *)FUN_18000b610(param_1);
        FUN_180048f00(param_1,param_2,'\0',*local_298,local_2a8,param_5);
        return param_2;
      }
      local_333 = 0;
    }
    else {
      local_288 = FUN_180007090(&local_res18);
      local_278 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_288);
      local_268 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,local_res20);
      local_258 = FUN_180001580(param_1,local_323);
      local_331 = FUN_180039f60(local_258,local_268,local_278);
      if (local_331 != '\0') {
        local_340 = local_res18;
        local_228 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,local_res20);
        local_248 = FUN_18000b880(&local_340);
        local_238 = FUN_180007090(local_248);
        local_218 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_238);
        local_208 = FUN_180001580(param_1,&local_321);
        local_338 = FUN_180039f60(local_208,local_218,local_228);
        if (local_338 != '\0') {
          local_1f8 = FUN_180007090(&local_340);
          local_1e8 = (longlong *)FUN_1800081b0(local_1f8);
          local_1d8 = (char *)FUN_1800081a0(*local_1e8);
          if (*local_1d8 != '\0') {
            local_1c8 = FUN_180002550(local_res20);
            local_1b8 = FUN_180007090(&local_340);
            FUN_180048f00(param_1,param_2,'\0',local_1b8,local_1c8,param_5);
            return param_2;
          }
          local_1a8 = FUN_180002550(local_res20);
          local_198 = FUN_180007090(&local_res18);
          FUN_180048f00(param_1,param_2,'\x01',local_198,local_1a8,param_5);
          return param_2;
        }
      }
      local_178 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,local_res20);
      local_188 = FUN_180007090(&local_res18);
      local_168 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_188);
      local_158 = FUN_180001580(param_1,local_31f);
      local_32d = FUN_180039f60(local_158,local_168,local_178);
      if (local_32d != '\0') {
        local_340 = local_res18;
        local_148 = FUN_18000b860(&local_340);
        plVar2 = FUN_180006d70(param_1,local_28);
        local_337 = FUN_180007050(local_148,plVar2);
        if (!(bool)local_337) {
          local_138 = FUN_180007090(&local_340);
          local_128 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,local_138);
          local_118 = (_String_val<std::_Simple_types<char>_> *)FUN_1800079b0(param_1,local_res20);
          local_108 = FUN_180001580(param_1,local_31d);
          local_335 = FUN_180039f60(local_108,local_118,local_128);
          if (local_335 == '\0') goto LAB_180043b5a;
        }
        local_f8 = FUN_180007090(&local_res18);
        local_e8 = (longlong *)FUN_1800081b0(local_f8);
        local_d8 = (char *)FUN_1800081a0(*local_e8);
        if (*local_d8 != '\0') {
          local_c8 = FUN_180002550(local_res20);
          local_b8 = FUN_180007090(&local_res18);
          FUN_180048f00(param_1,param_2,'\0',local_b8,local_c8,param_5);
          return param_2;
        }
        local_a8 = FUN_180002550(local_res20);
        local_98 = FUN_180007090(&local_340);
        FUN_180048f00(param_1,param_2,'\x01',local_98,local_a8,param_5);
        return param_2;
      }
    }
  }
LAB_180043b5a:
  uVar3 = FUN_180002550(local_res20);
  puVar4 = FUN_180049330(param_1,local_18,'\0',uVar3,param_5);
  *param_2 = *puVar4;
  return param_2;
}

