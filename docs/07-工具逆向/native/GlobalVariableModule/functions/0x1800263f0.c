// rea decompile_all
// name: FUN_1800263f0
// address: 0x1800263f0
// body: available
// range: 0x1800263f0-0x180027031 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800263f0(CAbstractUserModule *param_1,LOAD_MODULE_DATA_PARAM *param_2)

{
  LOAD_MODULE_DATA_PARAM LVar1;
  byte bVar2;
  char cVar3;
  bool bVar4;
  uint uVar5;
  _String_val<std::_Simple_types<char>_> *p_Var6;
  undefined8 uVar7;
  LOAD_MODULE_DATA_PARAM *pLVar8;
  byte *pbVar9;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *pbVar10;
  longlong *plVar11;
  _Container_base0 *p_Var12;
  char *pcVar13;
  longlong lVar14;
  int *piVar15;
  LOAD_MODULE_DATA_PARAM *pLVar16;
  undefined1 auStack_3a8 [32];
  char *local_388;
  undefined4 local_380;
  undefined4 local_378;
  int local_368;
  int local_364;
  int local_360;
  int local_35c;
  LOAD_MODULE_DATA_PARAM *local_358;
  ulonglong local_350;
  int *local_348;
  int local_340;
  int local_33c;
  longlong local_338;
  longlong local_330;
  longlong local_328;
  int local_320;
  int local_31c;
  int *local_318;
  int local_310;
  int local_30c;
  int local_308;
  int local_304;
  longlong local_300;
  CAbstractUserModule *local_2f8;
  _String_val<std::_Simple_types<char>_> *local_2f0;
  shared_ptr<__ExceptionPtr> local_2e8 [16];
  int *local_2d8;
  longlong local_2d0 [2];
  longlong local_2c0 [2];
  shared_ptr<__ExceptionPtr> local_2b0 [16];
  longlong local_2a0;
  longlong local_298;
  _Container_base0 *local_290;
  undefined4 local_288;
  CAbstractUserModule *local_280;
  undefined8 *local_278;
  longlong *local_270;
  shared_ptr<__ExceptionPtr> *local_268;
  longlong *local_260;
  longlong local_258;
  int *local_250;
  _Container_base0 local_248 [24];
  longlong local_230;
  longlong local_228;
  _Container_base0 local_220 [24];
  undefined8 local_208;
  undefined8 local_200;
  undefined8 local_1f8;
  undefined8 local_1f0;
  undefined8 local_1e8;
  undefined8 local_1e0;
  undefined8 local_1d8;
  longlong local_1d0 [2];
  shared_ptr<__ExceptionPtr> local_1c0 [24];
  LOAD_MODULE_DATA_PARAM local_1a8 [264];
  char *local_a0;
  int local_98;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_88 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_68 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_48 [32];
  ulonglong local_28;
  
  local_1f0 = 0xfffffffffffffffe;
  local_28 = DAT_180067000 ^ (ulonglong)auStack_3a8;
  CAbstractUserModule::LoadModuleData(param_1,param_2);
  if (param_2 == (LOAD_MODULE_DATA_PARAM *)0x0) {
    local_30c = -0x1fffffff;
  }
  else {
    cVar3 = HSlog_ShouldLog(2);
    if (cVar3 != '\0') {
      p_Var6 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
      uVar7 = FUN_180003ec0(p_Var6);
      local_378 = *(undefined4 *)(param_2 + 0x58490);
      local_380 = 0x588;
      local_388 = "CVariableModuBase::LoadModuleData";
      HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] struBinaryDataList.nNum is [%d]",uVar7,
                     *(undefined4 *)(param_1 + 0x48));
    }
    local_35c = 0;
    FUN_18001b1e0(local_2d0,(LPCRITICAL_SECTION)(param_1 + 0x558));
    basic_string<>(local_88,"");
    for (local_364 = 0; local_364 < *(int *)(param_2 + 0x58490); local_364 = local_364 + 1) {
      pLVar8 = param_2 + (longlong)local_364 * 0x118 + 0x58498;
      lVar14 = (longlong)"Version" - (longlong)pLVar8;
      do {
        LVar1 = *pLVar8;
        if (LVar1 != pLVar8[lVar14]) {
          uVar5 = -(uint)((byte)LVar1 < (byte)pLVar8[lVar14]) | 1;
          goto LAB_180026558;
        }
        pLVar8 = pLVar8 + 1;
      } while (LVar1 != (LOAD_MODULE_DATA_PARAM)0x0);
      uVar5 = 0;
LAB_180026558:
      if (uVar5 == 0) {
        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                  ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_88,
                   *(char **)(param_2 + (longlong)local_364 * 0x118 + 0x585a0),
                   (longlong)*(int *)(param_2 + (longlong)local_364 * 0x118 + 0x585a8));
        break;
      }
    }
    pbVar9 = (byte *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_88);
    lVar14 = (longlong)&DAT_180058430 - (longlong)pbVar9;
    do {
      bVar2 = *pbVar9;
      if (bVar2 != pbVar9[lVar14]) {
        uVar5 = -(uint)(bVar2 < pbVar9[lVar14]) | 1;
        goto LAB_1800265da;
      }
      pbVar9 = pbVar9 + 1;
    } while (bVar2 != 0);
    uVar5 = 0;
LAB_1800265da:
    if (uVar5 == 0) {
      if (1 < *(int *)(param_2 + 0x58490)) {
        pLVar8 = param_2 + 0x585b0;
        lVar14 = (longlong)"VarData" - (longlong)pLVar8;
        do {
          LVar1 = *pLVar8;
          if (LVar1 != pLVar8[lVar14]) {
            uVar5 = -(uint)((byte)LVar1 < (byte)pLVar8[lVar14]) | 1;
            goto LAB_180026930;
          }
          pLVar8 = pLVar8 + 1;
        } while (LVar1 != (LOAD_MODULE_DATA_PARAM)0x0);
        uVar5 = 0;
LAB_180026930:
        if (uVar5 == 0) {
          FUN_1800361d0(&local_338);
          plVar11 = FUN_18000b560((undefined8 *)(param_1 + 0x10620),&local_1e0);
          local_338 = *plVar11;
          while( true ) {
            plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0x10620),&local_208);
            bVar4 = FUN_180016070(&local_338,plVar11);
            if (!bVar4) break;
            vector<>((undefined8 *)local_220);
            lVar14 = FUN_1800166f0(&local_338);
            FUN_1800353c0((_Container_base0 *)(lVar14 + 0x20),local_220);
            lVar14 = FUN_1800166f0(&local_338);
            FUN_180036810((_Container_base0 *)(lVar14 + 0x20));
            FUN_1800362b0(local_220);
            FUN_1800361f0(&local_338,&local_228);
          }
          FUN_180036150((longlong *)(param_1 + 0x10620));
          local_288 = 0x94;
          local_2f8 = param_1 + 0xf8;
          plVar11 = FUN_180006d70((undefined8 *)local_2f8,&local_1f8);
          local_2a0 = *plVar11;
          plVar11 = FUN_18000b560((undefined8 *)local_2f8,&local_1d8);
          local_328 = *plVar11;
          while (bVar4 = FUN_180016070(&local_328,&local_2a0), bVar4) {
            local_2f0 = (_String_val<std::_Simple_types<char>_> *)FUN_180016710(&local_328);
            std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                      (local_2e8,(shared_ptr<class___ExceptionPtr> *)(local_2f0 + 0x20));
            lVar14 = FUN_180009510((undefined8 *)local_2e8);
            if (0 < *(int *)(lVar14 + 0x43c)) {
              vector<>((undefined8 *)local_248);
              lVar14 = FUN_180009510((undefined8 *)local_2e8);
              FUN_180036600(local_248,(longlong)*(int *)(lVar14 + 0x43c));
              local_360 = 0;
              while (lVar14 = FUN_180009510((undefined8 *)local_2e8),
                    local_360 < *(int *)(lVar14 + 0x43c)) {
                lVar14 = FUN_180009510((undefined8 *)local_2e8);
                FUN_1800366a0(local_248,(longlong)local_360 * 0x94 + *(longlong *)(lVar14 + 0x440));
                local_360 = local_360 + 1;
              }
              local_290 = (_Container_base0 *)FUN_180002550(local_248);
              local_280 = param_1 + 0x10620;
              p_Var12 = (_Container_base0 *)FUN_180036000((longlong *)local_280,local_2f0);
              FUN_180036240(p_Var12,local_290);
              FUN_1800362b0(local_248);
            }
            FUN_180016480((longlong)local_2e8);
            FUN_18000b860(&local_328);
          }
          FUN_180034110((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                        (param_1 + 0x105a8));
          FUN_180034110((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                        (param_1 + 0xd8));
          FUN_180035c60((longlong *)(param_1 + 0xf8));
          pLVar8 = param_2 + 0x585b0;
          pLVar16 = local_1a8;
          for (lVar14 = 0x118; lVar14 != 0; lVar14 = lVar14 + -1) {
            *pLVar16 = *pLVar8;
            pLVar8 = pLVar8 + 1;
            pLVar16 = pLVar16 + 1;
          }
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                    ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                     (param_1 + 0xd8),local_a0,(longlong)local_98);
          pcVar13 = (char *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)(param_1 + 0xd8)
                                         );
          local_340 = FUN_180030eb0((longlong)param_1,pcVar13);
          if (local_340 != 0) {
            local_310 = local_340;
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_88);
            FUN_18001b230(local_2d0);
            return local_310;
          }
        }
        FUN_1800361d0(&local_330);
        plVar11 = FUN_18000b560((undefined8 *)(param_1 + 0xf8),&local_1e8);
        local_330 = *plVar11;
        while( true ) {
          plVar11 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_200);
          bVar4 = FUN_180016070(&local_330,plVar11);
          if (!bVar4) break;
          lVar14 = FUN_1800166f0(&local_330);
          std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                    (local_2b0,(shared_ptr<class___ExceptionPtr> *)(lVar14 + 0x20));
          local_268 = local_1c0;
          local_278 = (undefined8 *)
                      std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                                (local_268,(shared_ptr<class___ExceptionPtr> *)local_2b0);
          FUN_180027080((longlong)param_1,local_278);
          FUN_180009510((undefined8 *)local_2b0);
          lVar14 = FUN_180009510((undefined8 *)local_2b0);
          local_35c = local_35c + *(int *)(lVar14 + 0x43c);
          FUN_180016480((longlong)local_2b0);
          FUN_1800361f0(&local_330,&local_230);
        }
      }
      if ((0 < local_35c) &&
         (local_33c = FUN_180033020((longlong)param_1,local_35c), local_33c != 0)) {
        local_31c = local_33c;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_88)
        ;
        FUN_18001b230(local_2d0);
        return local_31c;
      }
    }
    else {
      pLVar8 = param_2 + 0x58498;
      lVar14 = (longlong)"GlobalValueList" - (longlong)pLVar8;
      do {
        LVar1 = *pLVar8;
        if (LVar1 != pLVar8[lVar14]) {
          uVar5 = -(uint)((byte)LVar1 < (byte)pLVar8[lVar14]) | 1;
          goto LAB_18002661d;
        }
        pLVar8 = pLVar8 + 1;
      } while (LVar1 != (LOAD_MODULE_DATA_PARAM)0x0);
      uVar5 = 0;
LAB_18002661d:
      if (uVar5 == 0) {
        local_304 = *(int *)(param_2 + 0x585a8);
        local_300 = 0xa50014;
        local_318 = (int *)FUN_1800502e4(0xa50014);
        lVar14 = local_300;
        piVar15 = local_318;
        if (local_318 == (int *)0x0) {
          local_2d8 = (int *)0x0;
        }
        else {
          for (; local_2d8 = local_318, lVar14 != 0; lVar14 = lVar14 + -1) {
            *(undefined1 *)piVar15 = 0;
            piVar15 = (int *)((longlong)piVar15 + 1);
          }
        }
        local_348 = local_2d8;
        if (local_2d8 == (int *)0x0) {
          local_320 = -0x1ffffffe;
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_88);
          FUN_18001b230(local_2d0);
          return local_320;
        }
        memcpy_s(local_2d8,0xa50014,*(void **)(param_2 + 0x585a0),(longlong)local_304);
        FUN_180037be0(local_2c0);
        for (local_350 = 2; local_350 < (ulonglong)(longlong)*(int *)(param_2 + 0x58490);
            local_350 = local_350 + 1) {
          basic_string<>(local_48,"");
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                    ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_48,
                     (char *)(param_2 + local_350 * 0x118 + 0x58498));
          local_308 = *(int *)(param_2 + local_350 * 0x118 + 0x585a8);
          basic_string<>(local_68,"");
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                    ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_68,
                     *(char **)(param_2 + local_350 * 0x118 + 0x585a0),(longlong)local_308);
          pbVar10 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                    FUN_180037d90(local_2c0,(_String_val<std::_Simple_types<char>_> *)local_48);
          FID_conflict_operator_
                    (pbVar10,(basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                              *)local_68);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_68);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_48);
        }
        local_270 = local_1d0;
        local_260 = FUN_180037c10(local_270,local_2c0);
        FUN_180032170((longlong)param_1,local_348,local_260);
        if (local_348 != (int *)0x0) {
          local_250 = local_348;
          operator_delete(local_348);
          local_348 = (int *)0x0;
        }
        FUN_180037f20(local_2c0);
        FUN_180025c00(local_2c0);
      }
    }
    local_358 = param_2 + 0x58490;
    for (local_368 = 0; local_368 < *(int *)local_358; local_368 = local_368 + 1) {
      pLVar8 = local_358 + (longlong)local_368 * 0x118 + 8;
      lVar14 = (longlong)"DynamicInData" - (longlong)pLVar8;
      do {
        LVar1 = *pLVar8;
        if (LVar1 != pLVar8[lVar14]) {
          uVar5 = -(uint)((byte)LVar1 < (byte)pLVar8[lVar14]) | 1;
          goto LAB_180026ee3;
        }
        pLVar8 = pLVar8 + 1;
      } while (LVar1 != (LOAD_MODULE_DATA_PARAM)0x0);
      uVar5 = 0;
LAB_180026ee3:
      if (uVar5 == 0) {
        local_258 = *(longlong *)param_1;
        (**(code **)(local_258 + 0x18))
                  (param_1,"DynamicInData",
                   *(undefined8 *)(local_358 + (longlong)local_368 * 0x118 + 0x110),
                   *(undefined4 *)(local_358 + (longlong)local_368 * 0x118 + 0x118));
      }
      else {
        pLVar8 = local_358 + (longlong)local_368 * 0x118 + 8;
        lVar14 = (longlong)"DynamicOutData" - (longlong)pLVar8;
        do {
          LVar1 = *pLVar8;
          if (LVar1 != pLVar8[lVar14]) {
            uVar5 = -(uint)((byte)LVar1 < (byte)pLVar8[lVar14]) | 1;
            goto LAB_180026f83;
          }
          pLVar8 = pLVar8 + 1;
        } while (LVar1 != (LOAD_MODULE_DATA_PARAM)0x0);
        uVar5 = 0;
LAB_180026f83:
        if (uVar5 == 0) {
          local_298 = *(longlong *)param_1;
          (**(code **)(local_298 + 0x18))
                    (param_1,"DynamicOutData",
                     *(undefined8 *)(local_358 + (longlong)local_368 * 0x118 + 0x110),
                     *(undefined4 *)(local_358 + (longlong)local_368 * 0x118 + 0x118));
        }
      }
    }
    local_30c = 0;
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_88);
    FUN_18001b230(local_2d0);
  }
  return local_30c;
}

