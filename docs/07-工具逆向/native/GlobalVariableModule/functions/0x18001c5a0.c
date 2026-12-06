// rea decompile_all
// name: FUN_18001c5a0
// address: 0x18001c5a0
// body: available
// range: 0x18001c5a0-0x18001d352 inclusive
// range: 0x18001d358-0x18001dc4b inclusive
// range: 0x18001dc51-0x18001e02b inclusive
// range: 0x18001e031-0x18001e546 inclusive
// range: 0x18001e54c-0x18001ea3d inclusive
// range: 0x18001ea43-0x18001f5df inclusive
// range: 0x18001f5e5-0x18001f79f inclusive
// range: 0x18001f7a2-0x18001f83f inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18001c5a0(longlong param_1,byte *param_2,int *param_3,uint param_4,uint *param_5)

{
  byte bVar1;
  bool bVar2;
  bool bVar3;
  char cVar4;
  bool bVar5;
  uint uVar6;
  int iVar7;
  char *pcVar8;
  undefined8 uVar9;
  longlong lVar10;
  longlong *plVar11;
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *pbVar12;
  undefined1 *puVar13;
  _String_val<std::_Simple_types<char>_> *p_Var14;
  ulonglong uVar15;
  void *_Src;
  __uint64 _Var16;
  int *piVar17;
  byte *pbVar18;
  undefined1 *puVar19;
  undefined1 auStackY_11b8 [32];
  longlong local_1170 [2];
  int local_1160;
  int local_115c;
  int local_1158;
  int local_1154;
  uint local_1150;
  undefined4 local_114c;
  int local_1148;
  int local_1144;
  int local_1140;
  int local_113c;
  undefined4 local_1138;
  int local_1134;
  undefined4 local_1130;
  uint local_112c;
  longlong local_1128;
  rsize_t local_1120;
  ulonglong local_1118;
  _Container_base0 local_1110 [24];
  shared_ptr<__ExceptionPtr> local_10f8 [16];
  int local_10e8;
  int local_10e4;
  int local_10e0;
  int local_10dc;
  int local_10d8;
  undefined4 local_10d4;
  int local_10d0;
  int local_10cc;
  int local_10c8;
  longlong local_10c0;
  int local_10b8;
  longlong local_10b0;
  int local_10a8;
  undefined8 *local_10a0;
  int local_1098;
  longlong local_1090;
  int local_1088;
  longlong local_1080;
  int local_1078;
  longlong local_1070;
  int local_1068;
  int local_1064;
  int local_1060;
  int local_105c;
  int local_1058;
  int local_1054;
  int local_1050;
  int local_104c;
  int local_1048;
  int local_1044;
  int local_1040;
  int local_103c;
  int local_1038;
  int local_1034;
  int local_1030;
  int local_102c;
  int local_1028;
  int local_1024;
  int local_1020;
  int local_101c;
  int local_1018;
  int local_1014;
  int local_1010;
  int local_100c;
  int local_1008;
  int local_1004;
  int local_1000;
  int local_ffc;
  undefined8 *local_ff8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ff0;
  undefined8 *local_fe8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_fe0;
  longlong local_fd8;
  longlong local_fd0;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_fc8;
  undefined8 *local_fc0;
  longlong local_fb8;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_fb0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_fa8;
  longlong local_fa0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_f98;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_f90;
  undefined8 *local_f88;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_f80;
  undefined8 *local_f78;
  undefined8 *local_f70;
  shared_ptr<__ExceptionPtr> local_f68 [16];
  _Container_base0 local_f58 [24];
  _Container_base0 local_f40 [24];
  _Container_base0 local_f28 [24];
  shared_ptr<__ExceptionPtr> *local_f10;
  longlong local_f08;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_f00;
  rsize_t local_ef8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ef0;
  char *local_ee8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ee0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ed8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ed0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ec8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ec0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_eb8;
  shared_ptr<__ExceptionPtr> *local_eb0;
  rsize_t local_ea8;
  int *local_ea0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e98;
  undefined8 *local_e90;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e88;
  undefined8 local_e80;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_e78;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e70;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e68;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e60;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e58;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e50;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_e48;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e38;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e30;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e28;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_e20;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_e18;
  shared_ptr<__ExceptionPtr> *local_e10;
  undefined8 *local_e08;
  undefined8 *local_e00;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_df8;
  longlong local_df0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_de8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_de0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_dd8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_dd0;
  undefined8 *local_dc8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_dc0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_db8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_db0;
  char *local_da8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_da0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d98;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d90;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d88;
  shared_ptr<__ExceptionPtr> *local_d80;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d78;
  undefined8 *local_d70;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d68;
  ulonglong local_d60;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d58;
  longlong local_d50;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d48;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d38;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d30;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d28;
  longlong local_d20;
  longlong local_d18;
  shared_ptr<__ExceptionPtr> *local_d10;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_d08;
  undefined8 *local_d00;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_cf8;
  ulonglong local_cf0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ce8;
  undefined8 *local_ce0;
  undefined4 local_cd8;
  longlong local_cd0;
  shared_ptr<__ExceptionPtr> *local_cc8;
  undefined4 local_cc0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_cb8;
  undefined4 local_cb0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_ca8;
  ulonglong local_ca0;
  longlong local_c98;
  longlong local_c90;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_c88;
  shared_ptr<__ExceptionPtr> *local_c80;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_c78;
  undefined8 *local_c70;
  undefined8 local_c68;
  undefined8 local_c60;
  undefined8 local_c58;
  undefined8 local_c50;
  undefined8 local_c48;
  undefined8 local_c40;
  undefined8 local_c38;
  undefined8 local_c30;
  undefined8 local_c28;
  undefined8 local_c20;
  undefined8 local_c18;
  undefined8 local_c10;
  undefined8 local_c08;
  shared_ptr<__ExceptionPtr> local_c00 [16];
  shared_ptr<__ExceptionPtr> local_bf0 [16];
  shared_ptr<__ExceptionPtr> local_be0 [16];
  shared_ptr<__ExceptionPtr> local_bd0 [16];
  shared_ptr<__ExceptionPtr> local_bc0 [16];
  shared_ptr<__ExceptionPtr> local_bb0 [16];
  shared_ptr<__ExceptionPtr> local_ba0 [24];
  longlong local_b88 [98];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_878 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_858 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_838 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_818 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_7f8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_7d8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_7b8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_798 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_778 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_758 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_738 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_718 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_6f8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_6d8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_6b8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_698 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_678 [32];
  shared_ptr<class___ExceptionPtr> local_658 [16];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_648 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_628 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_608 [32];
  shared_ptr<class___ExceptionPtr> local_5e8 [16];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_5d8 [32];
  undefined8 local_5b8 [2];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_5a8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_588 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_568 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_548 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_528 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_508 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_4e8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_4c8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_4a8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_488 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_468 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_448 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_428 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_408 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_3e8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_3c8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_3a8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_388 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_368 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_348 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_328 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_308 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_2e8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_2c8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_2a8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_288 [32];
  CRecentDockSiteInfo local_268 [320];
  char local_128 [256];
  ulonglong local_28;
  undefined8 uStack_18;
  
  uStack_18 = 0x18001c5c0;
  local_c68 = 0xfffffffffffffffe;
  local_28 = DAT_180067000 ^ (ulonglong)auStackY_11b8;
  if (param_2 == (byte *)0x0) {
    return -0x1fffffff;
  }
  if (param_3 == (int *)0x0) {
    return -0x1fffffff;
  }
  FUN_18001b1e0(local_1170,(LPCRITICAL_SECTION)(param_1 + 0x558));
  basic_string<>(local_878,(char *)param_2);
  pcVar8 = "GlobalValueList";
  do {
    bVar1 = *pcVar8;
    if (bVar1 != pcVar8[(longlong)(param_2 + -0x180057cb8)]) {
      uVar6 = -(uint)(bVar1 < (byte)pcVar8[(longlong)(param_2 + -0x180057cb8)]) | 1;
      goto LAB_18001c66f;
    }
    pcVar8 = pcVar8 + 1;
  } while (bVar1 != 0);
  uVar6 = 0;
LAB_18001c66f:
  if (uVar6 == 0) {
    uVar9 = FUN_180001b00(param_1 + 0xf8);
    *param_5 = (int)uVar9 * 0x498;
    local_ca0 = (ulonglong)(int)param_4;
    lVar10 = FUN_180001b00(param_1 + 0xf8);
    if (local_ca0 < (ulonglong)(lVar10 * 0x498)) {
      local_10dc = -0x1fffffee;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_10dc;
    }
    local_115c = 0;
    local_ff8 = (undefined8 *)(param_1 + 0xf8);
    plVar11 = FUN_180006d70(local_ff8,&local_c30);
    local_c90 = *plVar11;
    plVar11 = FUN_18000b560(local_ff8,&local_c08);
    local_10c0 = *plVar11;
    while (bVar3 = FUN_180016070(&local_10c0,&local_c90), bVar3) {
      pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                FUN_180016710(&local_10c0);
      FUN_18001f840(local_608,pbVar12);
      local_c80 = local_be0;
      local_c70 = (undefined8 *)
                  std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>(local_c80,local_5e8);
      FUN_18002c730(param_1,local_c70,'\0',-1,'\0');
      puVar13 = (undefined1 *)FUN_180009510((undefined8 *)local_5e8);
      puVar19 = (undefined1 *)((longlong)param_3 + (longlong)local_115c);
      for (lVar10 = 0x498; lVar10 != 0; lVar10 = lVar10 + -1) {
        *puVar19 = *puVar13;
        puVar13 = puVar13 + 1;
        puVar19 = puVar19 + 1;
      }
      local_115c = local_115c + 0x498;
      FUN_18001f890((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_608);
      FUN_18000b860(&local_10c0);
    }
    goto LAB_18001f7fc;
  }
  pcVar8 = "VarCount";
  do {
    bVar1 = *pcVar8;
    if (bVar1 != pcVar8[(longlong)(param_2 + -0x180057cc8)]) {
      uVar6 = -(uint)(bVar1 < (byte)pcVar8[(longlong)(param_2 + -0x180057cc8)]) | 1;
      goto LAB_18001c878;
    }
    pcVar8 = pcVar8 + 1;
  } while (bVar1 != 0);
  uVar6 = 0;
LAB_18001c878:
  if (uVar6 == 0) {
    uVar9 = FUN_180001b00(param_1 + 0xf8);
    local_10d4 = (undefined4)uVar9;
    local_10cc = _snprintf_s((char *)param_3,(longlong)(int)param_4,(longlong)(int)(param_4 - 1),
                             "%d");
    *param_5 = local_10cc + 1;
    goto LAB_18001f7fc;
  }
  pcVar8 = "GlobalValueList-str";
  do {
    bVar1 = *pcVar8;
    if (bVar1 != pcVar8[(longlong)(param_2 + -0x180057ce8)]) {
      uVar6 = -(uint)(bVar1 < (byte)pcVar8[(longlong)(param_2 + -0x180057ce8)]) | 1;
      goto LAB_18001c91b;
    }
    pcVar8 = pcVar8 + 1;
  } while (bVar1 != 0);
  uVar6 = 0;
LAB_18001c91b:
  if (uVar6 == 0) {
    basic_string<>(local_798,"");
    local_100c = FUN_180030470(param_1,(basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                        *)local_798,'\x01');
    if (local_100c == 0) {
      uVar9 = FUN_180003ee0((longlong)local_798);
      *param_5 = (int)uVar9 + 1;
      if ((int)param_4 < (int)*param_5) {
        local_1004 = -0x1fffffee;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_798
                       );
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1004;
      }
      *(undefined1 *)((longlong)param_3 + (longlong)(int)(*param_5 - 1)) = 0;
      local_ef8 = FUN_180003ee0((longlong)local_798);
      pcVar8 = (char *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_798);
      strncpy_s((char *)param_3,(longlong)(int)param_4,pcVar8,local_ef8);
    }
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_798);
    goto LAB_18001f7fc;
  }
  pcVar8 = "ShellScript";
  do {
    bVar1 = *pcVar8;
    if (bVar1 != pcVar8[(longlong)(param_2 + -0x180057d00)]) {
      uVar6 = -(uint)(bVar1 < (byte)pcVar8[(longlong)(param_2 + -0x180057d00)]) | 1;
      goto LAB_18001ca6f;
    }
    pcVar8 = pcVar8 + 1;
  } while (bVar1 != 0);
  uVar6 = 0;
LAB_18001ca6f:
  if (uVar6 == 0) {
    FUN_180011300(local_b88,1,0);
    local_ce0 = FUN_180011740((longlong)local_b88,(char *)0x0);
    FUN_18000f400((longlong)local_b88,(longlong)local_ce0);
    local_f78 = FUN_180011650((longlong)local_b88,"ArrayOfGlobalVar");
    FUN_18000f320((longlong)local_b88,(longlong)local_f78);
    local_f88 = (undefined8 *)(param_1 + 0xf8);
    plVar11 = FUN_180006d70(local_f88,&local_c20);
    local_cd0 = *plVar11;
    plVar11 = FUN_18000b560(local_f88,&local_c60);
    local_10b0 = *plVar11;
    while (bVar3 = FUN_180016070(&local_10b0,&local_cd0), bVar3) {
      pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                FUN_180016710(&local_10b0);
      FUN_18001f840(local_5d8,pbVar12);
      local_10a0 = FUN_180011650((longlong)local_b88,"GlobalVar");
      FUN_18000f320((longlong)local_f78,(longlong)local_10a0);
      local_f70 = FUN_180011650((longlong)local_b88,&DAT_180057d44);
      lVar10 = FUN_180009510(local_5b8);
      FUN_180010b20((longlong)local_f70,(undefined1 *)(lVar10 + 0x29));
      FUN_18000f320((longlong)local_10a0,(longlong)local_f70);
      local_fe8 = FUN_180011650((longlong)local_b88,&DAT_180057d4c);
      lVar10 = FUN_180009510(local_5b8);
      FUN_180010b20((longlong)local_fe8,(undefined1 *)(lVar10 + 0x129));
      FUN_18000f320((longlong)local_10a0,(longlong)local_fe8);
      FUN_18001f890((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_5d8);
      FUN_18000b860(&local_10b0);
    }
    FUN_180012010((undefined8 *)local_268,0,0,0);
    FUN_180011bb0(local_b88,(longlong)local_268);
    uVar6 = FUN_18001b800((longlong)local_268);
    *param_5 = uVar6;
    iVar7 = FUN_18001b800((longlong)local_268);
    if ((int)param_4 < iVar7) {
      local_ffc = -0x1fffffee;
      CRecentDockSiteInfo::~CRecentDockSiteInfo(local_268);
      FUN_180011470(local_b88);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_ffc;
    }
    iVar7 = FUN_18001b800((longlong)local_268);
    local_c98 = (longlong)iVar7;
    puVar13 = (undefined1 *)FUN_18001b7d0((longlong)local_268);
    for (lVar10 = local_c98; lVar10 != 0; lVar10 = lVar10 + -1) {
      *(undefined1 *)param_3 = *puVar13;
      puVar13 = puVar13 + 1;
      param_3 = (int *)((longlong)param_3 + 1);
    }
    CRecentDockSiteInfo::~CRecentDockSiteInfo(local_268);
    FUN_180011470(local_b88);
    goto LAB_18001f7fc;
  }
  pcVar8 = "GlobalVarAddr";
  do {
    bVar1 = *pcVar8;
    if (bVar1 != pcVar8[(longlong)(param_2 + -0x180057d68)]) {
      uVar6 = -(uint)(bVar1 < (byte)pcVar8[(longlong)(param_2 + -0x180057d68)]) | 1;
      goto LAB_18001cd9d;
    }
    pcVar8 = pcVar8 + 1;
  } while (bVar1 != 0);
  uVar6 = 0;
LAB_18001cd9d:
  if (uVar6 == 0) {
    local_128[0] = '\0';
    pcVar8 = local_128;
    for (lVar10 = 0xff; pcVar8 = pcVar8 + 1, lVar10 != 0; lVar10 = lVar10 + -1) {
      *pcVar8 = '\0';
    }
    FUN_18003f770(local_128,0x100,"%p",param_1 + 0xf8);
    local_ee8 = local_128;
    local_1128 = -1;
    do {
      local_1128 = local_1128 + 1;
    } while (local_ee8[local_1128] != '\0');
    *param_5 = (int)local_1128 + 1;
    if ((int)param_4 < (int)*param_5) {
      local_1060 = -0x1fffffee;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_1060;
    }
    local_da8 = local_128;
    local_1120 = 0xffffffffffffffff;
    do {
      local_1120 = local_1120 + 1;
    } while (local_da8[local_1120] != '\0');
    memcpy_s(param_3,(longlong)(int)param_4,local_128,local_1120);
    *(undefined1 *)((longlong)param_3 + (longlong)(int)(*param_5 - 1)) = 0;
    goto LAB_18001f7fc;
  }
  lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_878,"VarSubIO-",0);
  if (lVar10 != -1) {
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::erase
              ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878,0,9);
    pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                        ,0);
    if (*pcVar8 == '%') {
      lVar10 = FUN_180003ee0((longlong)local_878);
      pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878,lVar10 - 1);
      if (*pcVar8 == '%') {
        local_f80 = basic_string<>(local_348,
                                   (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                    *)local_878);
        bVar2 = false;
        bVar5 = false;
        bVar3 = true;
        local_ed8 = local_f80;
        local_d08 = local_f80;
        goto LAB_18001d041;
      }
    }
    local_ec8 = FUN_180008660(local_388,"%",
                              (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                               *)local_878);
    local_d98 = local_ec8;
    local_f80 = FUN_18003f7c0(local_468,
                              (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_ec8,"%");
    bVar2 = true;
    bVar5 = true;
    bVar3 = false;
    local_eb8 = local_f80;
LAB_18001d041:
    local_cb8 = local_f80;
    basic_string<>(local_7b8,local_f80);
    if (bVar5) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_468);
    }
    if (bVar2) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_388);
    }
    if (bVar3) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_348);
    }
    FUN_180035ce0((longlong *)(param_1 + 0xf8),&local_fd8,
                  (_String_val<std::_Simple_types<char>_> *)local_7b8);
    plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_c58);
    bVar3 = FUN_180007050(&local_fd8,plVar11);
    if (bVar3) {
      local_10e0 = -0x1ffffcf3;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7b8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_10e0;
    }
    lVar10 = FUN_1800166f0(&local_fd8);
    std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
              (local_10f8,(shared_ptr<class___ExceptionPtr> *)(lVar10 + 0x20));
    lVar10 = FUN_180009510((undefined8 *)local_10f8);
    if (*(char *)(lVar10 + 0x448) == '\0') {
      local_1064 = -0x1fffffe8;
      FUN_180016480((longlong)local_10f8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7b8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_1064;
    }
    lVar10 = FUN_180009510((undefined8 *)local_10f8);
    local_1150 = *(int *)(lVar10 + 0x450) * 0x130;
    *param_5 = local_1150;
    if ((int)param_4 < (int)local_1150) {
      local_10d8 = -0x1fffffee;
      FUN_180016480((longlong)local_10f8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7b8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_10d8;
    }
    lVar10 = FUN_180009510((undefined8 *)local_10f8);
    if (*(longlong *)(lVar10 + 0x470) == 0) {
      local_105c = -0x1fffffe8;
      FUN_180016480((longlong)local_10f8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7b8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_105c;
    }
    local_ea8 = (rsize_t)(int)local_1150;
    lVar10 = FUN_180009510((undefined8 *)local_10f8);
    memcpy_s(param_3,(longlong)(int)param_4,*(void **)(lVar10 + 0x470),local_ea8);
    local_10d0 = 0;
    FUN_180016480((longlong)local_10f8);
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7b8);
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
    FUN_18001b230(local_1170);
    return local_10d0;
  }
  lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_878,"VarIOValue-",0);
  if (lVar10 == -1) {
    lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_878,"VarSubValue-",0);
    if (lVar10 != -1) {
      local_1130 = 0x38;
      *param_5 = 0x38;
      if ((int)param_4 < 0x38) {
        local_1044 = -0x1fffffee;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1044;
      }
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::erase
                ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878,0,0xc)
      ;
      pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878,0);
      if (*pcVar8 == '%') {
        lVar10 = FUN_180003ee0((longlong)local_878);
        pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                           ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_878,lVar10 - 1);
        if (*pcVar8 == '%') {
          local_fa8 = basic_string<>(local_2c8,
                                     (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                      *)local_878);
          bVar2 = true;
          bVar5 = false;
          bVar3 = false;
          local_df8 = local_fa8;
          local_d38 = local_fa8;
          goto LAB_18001ddf2;
        }
      }
      local_de8 = FUN_180008660(local_5a8,"%",
                                (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                 *)local_878);
      local_c88 = local_de8;
      local_fa8 = FUN_18003f7c0(local_368,
                                (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_de8,"%");
      bVar2 = false;
      bVar5 = true;
      bVar3 = true;
      local_d28 = local_fa8;
LAB_18001ddf2:
      local_dd8 = local_fa8;
      basic_string<>(local_6d8,local_fa8);
      if (bVar3) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_368
                       );
      }
      if (bVar5) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_5a8
                       );
      }
      if (bVar2) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_2c8
                       );
      }
      FUN_180035ce0((longlong *)(param_1 + 0xf8),&local_1090,
                    (_String_val<std::_Simple_types<char>_> *)local_6d8);
      plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_c38);
      bVar3 = FUN_180007050(&local_1090,plVar11);
      if (bVar3) {
        local_10a8 = -0x1ffffcf3;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_6d8
                       );
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_10a8;
      }
      local_cd8 = 0;
      local_cc8 = local_bd0;
      lVar10 = FUN_1800166f0(&local_1090);
      local_dc8 = (undefined8 *)
                  std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                            (local_cc8,(shared_ptr<class___ExceptionPtr> *)(lVar10 + 0x20));
      local_1144 = FUN_18002c730(param_1,local_dc8,'\x01',-1,'\0');
      if (local_1144 == 0) {
        local_d18 = (longlong)(int)param_4;
        piVar17 = param_3;
        for (lVar10 = local_d18; lVar10 != 0; lVar10 = lVar10 + -1) {
          *(undefined1 *)piVar17 = 0;
          piVar17 = (int *)((longlong)piVar17 + 1);
        }
        lVar10 = FUN_1800166f0(&local_1090);
        lVar10 = FUN_180009510((undefined8 *)(lVar10 + 0x20));
        memcpy_s(param_3,(longlong)(int)param_4,(void *)(lVar10 + 0x450),0x38);
      }
      local_103c = local_1144;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_6d8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_103c;
    }
    lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_878,"VarValueForCplus-",0
                          );
    if (lVar10 != -1) {
      local_114c = 0xb408;
      *param_5 = 0xb408;
      if ((int)param_4 < 0xb408) {
        local_1098 = -0x1fffffee;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1098;
      }
      vector<>((undefined8 *)local_f40);
      pcVar8 = (char *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_878);
      local_1034 = FUN_180002730(pcVar8,"-",3,local_f40);
      if (local_1034 != 0) {
        local_1088 = -0x1fffffff;
        FUN_180004780(local_f40);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1088;
      }
      local_1134 = -1;
      p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_f40,1);
      lVar10 = FUN_180003ec0(p_Var14);
      pbVar18 = &DAT_180057de4;
      do {
        bVar1 = *pbVar18;
        if (bVar1 != pbVar18[lVar10 + -0x180057de4]) {
          uVar6 = -(uint)(bVar1 < pbVar18[lVar10 + -0x180057de4]) | 1;
          goto LAB_18001e174;
        }
        pbVar18 = pbVar18 + 1;
      } while (bVar1 != 0);
      uVar6 = 0;
LAB_18001e174:
      if (uVar6 != 0) {
        p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_f40,1);
        pcVar8 = (char *)FUN_180003ec0(p_Var14);
        local_1134 = atoi(pcVar8);
      }
      pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                FUN_180035730((longlong *)local_f40,2);
      FID_conflict_operator_
                ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878,
                 pbVar12);
      pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878,0);
      if (*pcVar8 == '%') {
        lVar10 = FUN_180003ee0((longlong)local_878);
        pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                           ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_878,lVar10 - 1);
        if (*pcVar8 == '%') {
          local_f98 = basic_string<>(local_3e8,
                                     (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                      *)local_878);
          bVar2 = true;
          bVar5 = false;
          bVar3 = false;
          local_f00 = local_f98;
          local_db8 = local_f98;
          goto LAB_18001e2d1;
        }
      }
      local_ef0 = FUN_180008660(local_328,"%",
                                (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                 *)local_878);
      local_ee0 = local_ef0;
      local_f98 = FUN_18003f7c0(local_428,
                                (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_ef0,"%");
      bVar2 = false;
      bVar5 = true;
      bVar3 = true;
      local_ed0 = local_f98;
LAB_18001e2d1:
      local_ec0 = local_f98;
      basic_string<>(local_718,local_f98);
      if (bVar3) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_428
                       );
      }
      if (bVar5) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_328
                       );
      }
      if (bVar2) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_3e8
                       );
      }
      FUN_180035ce0((longlong *)(param_1 + 0xf8),&local_fa0,
                    (_String_val<std::_Simple_types<char>_> *)local_718);
      plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_c10);
      bVar3 = FUN_180007050(&local_fa0,plVar11);
      if (bVar3) {
        local_102c = -0x1ffffcf3;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_718
                       );
        FUN_180004780(local_f40);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_102c;
      }
      local_eb0 = local_ba0;
      local_ea0 = param_3;
      lVar10 = FUN_1800166f0(&local_fa0);
      local_e90 = (undefined8 *)
                  std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                            (local_eb0,(shared_ptr<class___ExceptionPtr> *)(lVar10 + 0x20));
      local_1154 = FUN_18002d200(param_1,local_e90,local_ea0,local_1134);
      if ((local_1154 != 0) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
        local_e80 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_718);
        p_Var14 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar9 = FUN_180003ec0(p_Var14);
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] GetVarIOValue name:[%s] is error:[%x]",uVar9,
                       *(undefined4 *)(param_1 + 0x48));
      }
      local_1078 = local_1154;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_718);
      FUN_180004780(local_f40);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_1078;
    }
    lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_878,"VarValue-",0);
    if (lVar10 != -1) {
      local_1138 = 0x498;
      *param_5 = 0x498;
      if ((int)param_4 < 0x498) {
        local_1024 = -0x1fffffee;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1024;
      }
      vector<>((undefined8 *)local_f28);
      pcVar8 = (char *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_878);
      local_1068 = FUN_180002730(pcVar8,"-",3,local_f28);
      if (local_1068 != 0) {
        local_101c = -0x1fffffff;
        FUN_180004780(local_f28);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_101c;
      }
      local_1140 = -1;
      p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_f28,1);
      lVar10 = FUN_180003ec0(p_Var14);
      pbVar18 = &DAT_180057e6c;
      do {
        bVar1 = *pbVar18;
        if (bVar1 != pbVar18[lVar10 + -0x180057e6c]) {
          uVar6 = -(uint)(bVar1 < pbVar18[lVar10 + -0x180057e6c]) | 1;
          goto LAB_18001e695;
        }
        pbVar18 = pbVar18 + 1;
      } while (bVar1 != 0);
      uVar6 = 0;
LAB_18001e695:
      if (uVar6 != 0) {
        p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_f28,1);
        pcVar8 = (char *)FUN_180003ec0(p_Var14);
        local_1140 = atoi(pcVar8);
      }
      pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                FUN_180035730((longlong *)local_f28,2);
      FID_conflict_operator_
                ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878,
                 pbVar12);
      pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878,0);
      if (*pcVar8 == '%') {
        lVar10 = FUN_180003ee0((longlong)local_878);
        pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                           ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_878,lVar10 - 1);
        if (*pcVar8 == '%') {
          local_ff0 = basic_string<>(local_508,
                                     (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                      *)local_878);
          bVar2 = true;
          bVar5 = false;
          bVar3 = false;
          local_e70 = local_ff0;
          local_e60 = local_ff0;
          goto LAB_18001e7ef;
        }
      }
      local_e50 = FUN_180008660(local_548,"%",
                                (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                 *)local_878);
      local_e40 = local_e50;
      local_ff0 = FUN_18003f7c0(local_588,
                                (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_e50,"%");
      bVar2 = false;
      bVar5 = true;
      bVar3 = true;
      local_e30 = local_ff0;
LAB_18001e7ef:
      local_e20 = local_ff0;
      basic_string<>(local_6b8,local_ff0);
      if (bVar3) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_588
                       );
      }
      if (bVar5) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_548
                       );
      }
      if (bVar2) {
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_508
                       );
      }
      FUN_180035ce0((longlong *)(param_1 + 0xf8),&local_1080,
                    (_String_val<std::_Simple_types<char>_> *)local_6b8);
      plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_c50);
      bVar3 = FUN_180007050(&local_1080,plVar11);
      if (bVar3) {
        local_1014 = -0x1fffffe1;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_6b8
                       );
        FUN_180004780(local_f28);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1014;
      }
      local_cc0 = 0;
      local_e10 = local_bb0;
      lVar10 = FUN_1800166f0(&local_1080);
      local_e00 = (undefined8 *)
                  std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                            (local_e10,(shared_ptr<class___ExceptionPtr> *)(lVar10 + 0x20));
      local_113c = FUN_18002c730(param_1,local_e00,'\x01',local_1140,'\0');
      if (local_113c == 0) {
        local_df0 = (longlong)(int)param_4;
        piVar17 = param_3;
        for (lVar10 = local_df0; lVar10 != 0; lVar10 = lVar10 + -1) {
          *(undefined1 *)piVar17 = 0;
          piVar17 = (int *)((longlong)piVar17 + 1);
        }
        lVar10 = FUN_1800166f0(&local_1080);
        _Src = (void *)FUN_180009510((undefined8 *)(lVar10 + 0x20));
        memcpy_s(param_3,(longlong)(int)param_4,_Src,0x498);
      }
      local_1008 = local_113c;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_6b8);
      FUN_180004780(local_f28);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_1008;
    }
    lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_878,"GlobalScipt-",0);
    if (lVar10 == -1) {
      pcVar8 = "IsCurrentParamListEmpty";
      do {
        bVar1 = *pcVar8;
        if (bVar1 != pcVar8[(longlong)(param_2 + -0x180057e98)]) {
          uVar6 = -(uint)(bVar1 < (byte)pcVar8[(longlong)(param_2 + -0x180057e98)]) | 1;
          goto LAB_18001ee97;
        }
        pcVar8 = pcVar8 + 1;
      } while (bVar1 != 0);
      uVar6 = 0;
LAB_18001ee97:
      if (uVar6 != 0) {
        lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_878,
                               "GlobalValueIndex-",0);
        if (lVar10 == -1) {
          pbVar18 = param_2;
          do {
            bVar1 = *pbVar18;
            if (bVar1 != pbVar18[(longlong)"VarGroupInfo" - (longlong)param_2]) {
              uVar6 = -(uint)(bVar1 < pbVar18[(longlong)"VarGroupInfo" - (longlong)param_2]) | 1;
              goto LAB_18001f60f;
            }
            pbVar18 = pbVar18 + 1;
          } while (bVar1 != 0);
          uVar6 = 0;
LAB_18001f60f:
          if (uVar6 != 0) {
            local_1030 = FUN_18004d9c0(param_1,param_2,(char *)param_3,param_4,(int *)param_5);
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_878);
            FUN_18001b230(local_1170);
            return local_1030;
          }
          FUN_180034110((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                        (param_1 + 0x105a8));
          local_1118 = 0;
          while (uVar15 = FUN_1800047a0((longlong *)(param_1 + 0x105c8)), local_1118 < uVar15) {
            pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                       *)FUN_180035730((longlong *)(param_1 + 0x105c8),local_1118);
            std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
                      ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                       (param_1 + 0x105a8),pbVar12);
            std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                      ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                       (param_1 + 0x105a8),"\v");
            local_1118 = local_1118 + 1;
          }
          uVar9 = FUN_180003ee0(param_1 + 0x105a8);
          *param_5 = (int)uVar9 + 1;
          if ((int)param_4 < (int)*param_5) {
            local_1038 = -0x1fffffee;
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_878);
            FUN_18001b230(local_1170);
            return local_1038;
          }
          FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)(param_1 + 0x105a8));
          _snprintf_s((char *)param_3,(longlong)(int)param_4,(longlong)(int)(param_4 - 1),"%s");
          local_1018 = 0;
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878);
          FUN_18001b230(local_1170);
          return local_1018;
        }
        local_1158 = 0;
        basic_string<>(local_648,"-");
        FUN_180002570(local_f58,(_String_val<std::_Simple_types<char>_> *)local_878,
                      (_String_val<std::_Simple_types<char>_> *)local_648);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_648
                       );
        uVar15 = FUN_1800047a0((longlong *)local_f58);
        if (uVar15 < 3) {
          local_1010 = -0x1fffffff;
          FUN_180004780(local_f58);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878);
          FUN_18001b230(local_1170);
          return local_1010;
        }
        p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_f58,1);
        pcVar8 = (char *)FUN_180003ec0(p_Var14);
        local_1048 = atoi(pcVar8);
        pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                  FUN_180035730((longlong *)local_f58,2);
        basic_string<>(local_7f8,pbVar12);
        basic_string<>(local_838);
        basic_string<>(local_7d8);
        local_1148 = 0;
        basic_string<>(local_6f8,(short *)&DAT_180056ec4);
        basic_string<>(local_698,"");
        while (lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_7f8,",",0),
              lVar10 != -1) {
          _Var16 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_7f8,",",0);
          local_d40 = FUN_180003ff0((basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                     *)local_7f8,local_408,0,_Var16);
          FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7d8
                        ,(basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                         local_d40);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_408);
          bVar3 = FUN_18003f820((_String_val<std::_Simple_types<char>_> *)local_7d8,"");
          if (bVar3) break;
          lVar10 = FUN_180034160((_String_val<std::_Simple_types<char>_> *)local_7f8,",",0);
          local_d30 = FUN_180003ff0((basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                     *)local_7f8,local_3c8,lVar10 + 1,0xffffffffffffffff);
          FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7f8
                        ,(basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                         local_d30);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_3c8);
          pcVar8 = (char *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_7d8);
          local_1148 = atoi(pcVar8);
          local_1148 = local_1148 + 1;
          bVar3 = false;
          FUN_180018aa0((undefined8 *)local_f68);
          local_fc0 = (undefined8 *)(param_1 + 0xf8);
          plVar11 = FUN_180006d70(local_fc0,&local_c40);
          local_d20 = *plVar11;
          plVar11 = FUN_18000b560(local_fc0,&local_c18);
          local_1070 = *plVar11;
          while (bVar5 = FUN_180016070(&local_1070,&local_d20), bVar5) {
            pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                       *)FUN_180016710(&local_1070);
            FUN_18001f840(local_678,pbVar12);
            piVar17 = (int *)FUN_180009510((undefined8 *)local_658);
            if (*piVar17 == local_1148) {
              std::shared_ptr<__ExceptionPtr>::operator=(local_f68,local_658);
              bVar3 = true;
              FUN_18001f890((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_678);
              break;
            }
            FUN_18001f890((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_678);
            FUN_18000b860(&local_1070);
          }
          if (bVar3) {
            basic_string<>(local_738,"");
            local_d10 = local_bc0;
            local_d00 = (undefined8 *)
                        std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                                  (local_d10,(shared_ptr<class___ExceptionPtr> *)local_f68);
            local_1158 = FUN_18002c070(param_1,local_d00,
                                       (basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                        *)local_738,local_1048,'\x01');
            if (local_1158 != 0) {
              local_1020 = local_1158;
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_738);
              FUN_180016480((longlong)local_f68);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_698);
              ~basic_string<>((undefined8 *)local_6f8);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_7d8);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_838);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_7f8);
              FUN_180004780(local_f58);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_878);
              FUN_18001b230(local_1170);
              return local_1020;
            }
            FUN_1800059a0((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_838,
                          (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                           *)local_7d8);
            std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                      ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_838,
                       '\t');
            lVar10 = FUN_180009510((undefined8 *)local_f68);
            FUN_180008b90((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_838,(char *)(lVar10 + 0x129));
            std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                      ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_838,
                       '\t');
            pcVar8 = (char *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_738);
            FUN_180008b90((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_838,pcVar8);
            std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                      ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_838,
                       '\v');
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_738);
          }
          FUN_180016480((longlong)local_f68);
        }
        local_cf0 = (ulonglong)(int)param_4;
        uVar15 = FUN_180003ee0((longlong)local_838);
        if (local_cf0 < uVar15) {
          local_1040 = -0x1fffffee;
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_698);
          ~basic_string<>((undefined8 *)local_6f8);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_7d8);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_838);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_7f8);
          FUN_180004780(local_f58);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878);
          FUN_18001b230(local_1170);
          return local_1040;
        }
        local_f08 = (longlong)(int)param_4;
        piVar17 = param_3;
        for (lVar10 = local_f08; lVar10 != 0; lVar10 = lVar10 + -1) {
          *(undefined1 *)piVar17 = 0;
          piVar17 = (int *)((longlong)piVar17 + 1);
        }
        FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_838);
        uVar6 = _snprintf_s((char *)param_3,(longlong)(int)param_4,(longlong)(int)(param_4 - 1),"%s"
                           );
        *param_5 = uVar6;
        local_1000 = 0;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_698
                       );
        ~basic_string<>((undefined8 *)local_6f8);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7d8
                       );
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_838
                       );
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_7f8
                       );
        FUN_180004780(local_f58);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1000;
      }
      lVar10 = FUN_180001b00(param_1 + 0xf8);
      if ((lVar10 == 0) || ((int)param_4 < 1)) {
        *(undefined1 *)param_3 = 0x31;
      }
      else {
        *(undefined1 *)param_3 = 0x30;
      }
      *param_5 = 1;
      goto LAB_18001f7fc;
    }
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::erase
              ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878,0,0xc);
    pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                        ,0);
    if (*pcVar8 == '%') {
      lVar10 = FUN_180003ee0((longlong)local_878);
      pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_878,lVar10 - 1);
      if (*pcVar8 != '%') goto LAB_18001eb09;
      local_fe0 = basic_string<>(local_448,
                                 (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                  *)local_878);
      bVar2 = true;
      bVar5 = false;
      bVar3 = false;
      local_de0 = local_fe0;
      local_dd0 = local_fe0;
    }
    else {
LAB_18001eb09:
      local_dc0 = FUN_180008660(local_488,"%",
                                (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                 *)local_878);
      local_db0 = local_dc0;
      local_fe0 = FUN_18003f7c0(local_4c8,
                                (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_dc0,"%");
      bVar2 = false;
      bVar5 = true;
      bVar3 = true;
      local_da0 = local_fe0;
    }
    local_d90 = local_fe0;
    basic_string<>(local_758,local_fe0);
    if (bVar3) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_4c8);
    }
    if (bVar5) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_488);
    }
    if (bVar2) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_448);
    }
    FUN_180035ce0((longlong *)(param_1 + 0xf8),&local_fd0,
                  (_String_val<std::_Simple_types<char>_> *)local_758);
    plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_c28);
    bVar3 = FUN_180007050(&local_fd0,plVar11);
    if (bVar3) {
      local_10e8 = -0x1fffffe1;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_758);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
      FUN_18001b230(local_1170);
      return local_10e8;
    }
    local_cb0 = 0;
    basic_string<>(local_778,"");
    local_d80 = local_c00;
    lVar10 = FUN_1800166f0(&local_fd0);
    local_d70 = (undefined8 *)
                std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                          (local_d80,(shared_ptr<class___ExceptionPtr> *)(lVar10 + 0x20));
    local_1058 = FUN_18002c070(param_1,local_d70,
                               (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                               local_778,0xffffffff,'\0');
    if (local_1058 == 0) {
      local_d60 = (ulonglong)(int)param_4;
      uVar15 = FUN_180003ee0((longlong)local_778);
      if (local_d60 < uVar15) {
        uVar9 = FUN_180003ee0((longlong)local_778);
        *param_5 = (uint)uVar9;
        local_1028 = -0x1fffffee;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_778
                       );
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_758
                       );
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1028;
      }
      local_d50 = (longlong)(int)param_4;
      piVar17 = param_3;
      for (lVar10 = local_d50; lVar10 != 0; lVar10 = lVar10 + -1) {
        *(undefined1 *)piVar17 = 0;
        piVar17 = (int *)((longlong)piVar17 + 1);
      }
      FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_778);
      local_1050 = _snprintf_s((char *)param_3,(longlong)(int)param_4,(longlong)(int)(param_4 - 1),
                               "%s");
      *param_5 = local_1050 + 1;
    }
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_778);
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_758);
LAB_18001f7fc:
    local_10e4 = 0;
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
    FUN_18001b230(local_1170);
    return local_10e4;
  }
  std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::erase
            ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878,0,0xb);
  basic_string<>(local_628,"\v");
  FUN_180002570(local_1110,(_String_val<std::_Simple_types<char>_> *)local_878,
                (_String_val<std::_Simple_types<char>_> *)local_628);
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_628);
  basic_string<>(local_858,"");
  basic_string<>(local_818,"");
  local_1160 = -1;
  lVar10 = FUN_1800047a0((longlong *)local_1110);
  if (lVar10 != 2) {
    lVar10 = FUN_1800047a0((longlong *)local_1110);
    if (lVar10 != 3) {
      uVar15 = FUN_1800047a0((longlong *)local_1110);
      if (uVar15 < 2) {
        local_1054 = -0x1fffffff;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_818
                       );
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858
                       );
        FUN_180004780(local_1110);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878
                       );
        FUN_18001b230(local_1170);
        return local_1054;
      }
      goto LAB_18001da93;
    }
    p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_1110,0);
    lVar10 = FUN_180003ec0(p_Var14);
    pbVar18 = &DAT_180057da4;
    do {
      bVar1 = *pbVar18;
      if (bVar1 != pbVar18[lVar10 + -0x180057da4]) {
        uVar6 = -(uint)(bVar1 < pbVar18[lVar10 + -0x180057da4]) | 1;
        goto LAB_18001d681;
      }
      pbVar18 = pbVar18 + 1;
    } while (bVar1 != 0);
    uVar6 = 0;
LAB_18001d681:
    if (uVar6 == 0) {
      local_1160 = -1;
    }
    else {
      p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_1110,0);
      pcVar8 = (char *)FUN_180003ec0(p_Var14);
      local_1160 = atoi(pcVar8);
    }
    pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
              FUN_180035730((longlong *)local_1110,1);
    FID_conflict_operator_
              ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858,pbVar12)
    ;
    pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858
                        ,0);
    if (*pcVar8 == '%') {
      lVar10 = FUN_180003ee0((longlong)local_858);
      pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_858,lVar10 - 1);
      if (*pcVar8 != '%') goto LAB_18001d761;
      local_fc8 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                  basic_string<>(local_3a8,
                                 (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                  *)local_858);
      bVar2 = true;
      bVar5 = false;
      bVar3 = false;
      local_e68 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_fc8
      ;
      local_c78 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_fc8
      ;
    }
    else {
LAB_18001d761:
      local_e58 = FUN_180008660(local_528,"%",
                                (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                 *)local_858);
      local_d68 = local_e58;
      local_fc8 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                  FUN_18003f7c0(local_2a8,
                                (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_e58,"%");
      bVar2 = false;
      bVar5 = true;
      bVar3 = true;
      local_ce8 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_fc8
      ;
    }
    local_e48 = local_fc8;
    FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858,
                  local_fc8);
    if (bVar3) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_2a8);
    }
    if (bVar5) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_528);
    }
    if (bVar2) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_3a8);
    }
    pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
              FUN_180035730((longlong *)local_1110,2);
    FID_conflict_operator_
              ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_818,pbVar12)
    ;
    pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_818
                        ,0);
    if (*pcVar8 == '%') {
      lVar10 = FUN_180003ee0((longlong)local_818);
      pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_818,lVar10 - 1);
      if (*pcVar8 != '%') goto LAB_18001d918;
      local_fb0 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                  basic_string<>(local_4a8,
                                 (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                  *)local_818);
      bVar2 = true;
      bVar5 = false;
      bVar3 = false;
      local_e38 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_fb0
      ;
      local_d58 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_fb0
      ;
    }
    else {
LAB_18001d918:
      local_e28 = FUN_180008660(local_2e8,"%",
                                (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                 *)local_818);
      local_ca8 = local_e28;
      local_fb0 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                  FUN_18003f7c0(local_4e8,
                                (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_e28,"%");
      bVar2 = false;
      bVar5 = true;
      bVar3 = true;
      local_d48 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_fb0
      ;
    }
    local_e18 = local_fb0;
    FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_818,
                  local_fb0);
    if (bVar3) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_4e8);
    }
    if (bVar5) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_2e8);
    }
    if (bVar2) {
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_4a8);
    }
    goto LAB_18001da93;
  }
  p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_1110,0);
  lVar10 = FUN_180003ec0(p_Var14);
  pbVar18 = &DAT_180057d9c;
  do {
    bVar1 = *pbVar18;
    if (bVar1 != pbVar18[lVar10 + -0x180057d9c]) {
      uVar6 = -(uint)(bVar1 < pbVar18[lVar10 + -0x180057d9c]) | 1;
      goto LAB_18001d453;
    }
    pbVar18 = pbVar18 + 1;
  } while (bVar1 != 0);
  uVar6 = 0;
LAB_18001d453:
  if (uVar6 == 0) {
    local_1160 = -1;
  }
  else {
    p_Var14 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730((longlong *)local_1110,0);
    pcVar8 = (char *)FUN_180003ec0(p_Var14);
    local_1160 = atoi(pcVar8);
  }
  pbVar12 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
            FUN_180035730((longlong *)local_1110,1);
  FID_conflict_operator_
            ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858,pbVar12);
  pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                     ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858,0
                     );
  if (*pcVar8 == '%') {
    lVar10 = FUN_180003ee0((longlong)local_858);
    pcVar8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858
                        ,lVar10 - 1);
    if (*pcVar8 != '%') goto LAB_18001d530;
    local_f90 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                basic_string<>(local_568,
                               (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                *)local_858);
    bVar2 = true;
    bVar5 = false;
    bVar3 = false;
    local_e98 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_f90;
    local_d88 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_f90;
  }
  else {
LAB_18001d530:
    local_e88 = FUN_180008660(local_288,"%",
                              (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                               *)local_858);
    local_cf8 = local_e88;
    local_f90 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                FUN_18003f7c0(local_308,
                              (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_e88,"%");
    bVar2 = false;
    bVar5 = true;
    bVar3 = true;
    local_d78 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)local_f90;
  }
  local_e78 = local_f90;
  FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858,
                local_f90);
  if (bVar3) {
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_308);
  }
  if (bVar5) {
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_288);
  }
  if (bVar2) {
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_568);
  }
LAB_18001da93:
  FUN_180035ce0((longlong *)(param_1 + 0xf8),&local_fb8,
                (_String_val<std::_Simple_types<char>_> *)local_858);
  plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_c48);
  bVar3 = FUN_180007050(&local_fb8,plVar11);
  if (bVar3) {
    local_10c8 = -0x1ffffcf3;
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_818);
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858);
    FUN_180004780(local_1110);
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
    FUN_18001b230(local_1170);
    return local_10c8;
  }
  local_112c = 0;
  local_f10 = local_bf0;
  lVar10 = FUN_1800166f0(&local_fb8);
  local_e08 = (undefined8 *)
              std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                        (local_f10,(shared_ptr<class___ExceptionPtr> *)(lVar10 + 0x20));
  pbVar18 = (byte *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_818);
  local_10b8 = FUN_18002dcb0(param_1,local_e08,pbVar18,(undefined1 *)param_3,param_4,&local_112c,
                             local_1160);
  *param_5 = local_112c;
  local_104c = local_10b8;
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_818);
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_858);
  FUN_180004780(local_1110);
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_878);
  FUN_18001b230(local_1170);
  return local_10b8;
}

