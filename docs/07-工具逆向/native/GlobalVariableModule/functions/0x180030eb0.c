// rea decompile_all
// name: FUN_180030eb0
// address: 0x180030eb0
// body: available
// range: 0x180030eb0-0x180032011 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_180030eb0(longlong param_1,char *param_2)

{
  byte bVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  char cVar5;
  bool bVar6;
  int iVar7;
  uint uVar8;
  undefined4 uVar9;
  _String_val<std::_Simple_types<char>_> *p_Var10;
  undefined8 uVar11;
  undefined4 *puVar12;
  ulonglong uVar13;
  byte *pbVar14;
  __uint64 _Var15;
  longlong lVar16;
  shared_ptr<__ExceptionPtr> *this;
  char *pcVar17;
  longlong lVar18;
  undefined1 *puVar19;
  undefined1 auStack_598 [32];
  code *local_578;
  undefined4 local_570;
  undefined4 local_568;
  uint local_558;
  shared_ptr<class___ExceptionPtr> local_550 [16];
  int local_540;
  longlong local_538;
  undefined1 local_530;
  undefined1 local_52f;
  code *local_528;
  int local_520;
  int local_51c;
  undefined4 local_518;
  longlong local_510;
  longlong local_508;
  longlong local_500;
  int local_4f8;
  int local_4f4;
  int *local_4f0;
  char *local_4e8;
  longlong local_4e0;
  ulonglong local_4d8;
  longlong local_4d0;
  longlong local_4c8;
  undefined4 *local_4c0;
  longlong local_4b8;
  undefined4 local_4b0;
  longlong local_4a8;
  undefined4 local_4a0;
  undefined4 local_49c;
  __ExceptionPtr *local_498;
  undefined4 *local_490;
  int *local_488;
  undefined4 *local_480;
  ulonglong local_478;
  ulonglong local_470;
  code *local_468;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_460;
  _Container_base0 *local_458;
  void *local_450;
  _Container_base0 *local_448;
  longlong local_440;
  int *local_438;
  code *local_430;
  undefined8 local_428;
  __ExceptionPtr *local_420;
  undefined8 local_418;
  size_t local_410;
  code *local_408;
  longlong local_400;
  size_t local_3f8;
  undefined8 local_3f0;
  _Container_base0 local_3e8 [32];
  longlong local_3c8 [98];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_b8 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_98 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_78 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_58 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_3f0 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_598;
  local_518 = 0;
  FUN_180011300(local_3c8,1,0);
  iVar7 = FUN_180011a40(local_3c8,param_2,-1);
  if (iVar7 == 0) {
    bVar6 = FUN_18000da20((longlong)local_3c8);
    if (bVar6) {
      local_518 = 0xe0000201;
      cVar5 = HSlog_ShouldLog(4);
      if (cVar5 != '\0') {
        p_Var10 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar11 = FUN_180003ec0(p_Var10);
        local_570 = 0xcac;
        local_578 = (code *)0x180059478;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Parse xml failed",uVar11,
                       *(undefined4 *)(param_1 + 0x48));
      }
      FUN_180011470(local_3c8);
    }
    else {
      local_4b8 = FUN_18001b7b0((longlong)local_3c8);
      if (local_4b8 == 0) {
        local_518 = 0xe0000201;
        cVar5 = HSlog_ShouldLog(4);
        if (cVar5 != '\0') {
          p_Var10 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar11 = FUN_180003ec0(p_Var10);
          local_570 = 0xcb2;
          local_578 = (code *)0x1800594d0;
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Parse xml RootElement failed",uVar11,
                         *(undefined4 *)(param_1 + 0x48));
        }
        FUN_180011470(local_3c8);
      }
      else {
        local_538 = FUN_18001b690(local_4b8,"VarItem");
        while (local_538 != 0) {
          local_480 = (undefined4 *)FUN_1800502e4(0x498);
          if (local_480 == (undefined4 *)0x0) {
            local_498 = (__ExceptionPtr *)0x0;
          }
          else {
            local_498 = (__ExceptionPtr *)FUN_18001bd00(local_480);
          }
          local_420 = local_498;
          FUN_18003f910((undefined8 *)local_550,local_498);
          bVar6 = FUN_1800186e0((undefined8 *)local_550);
          if (bVar6) {
            local_4b0 = 0xe0000003;
            FUN_180016480((longlong)local_550);
            FUN_180011470(local_3c8);
            return local_4b0;
          }
          local_528 = (code *)FUN_1800109a0(local_538,"Name",(char *)0x0);
          if (local_528 == (code *)0x0) {
            local_528 = (code *)0x0;
          }
          else {
            lVar16 = FUN_180009510((undefined8 *)local_550);
            local_578 = local_528;
            _snprintf_s((char *)(lVar16 + 0x29),0x100,0xff,"%s");
            local_528 = (code *)FUN_1800109a0(local_538,"Remark",(char *)0x0);
            if (local_528 != (code *)0x0) {
              lVar16 = FUN_180009510((undefined8 *)local_550);
              local_578 = local_528;
              _snprintf_s((char *)(lVar16 + 0x239),0x100,0xff,"%s");
            }
            local_528 = (code *)FUN_1800109a0(local_538,"Type",(char *)0x0);
            if (local_528 == (code *)0x0) {
              local_528 = (code *)0x0;
            }
            else {
              lVar16 = FUN_180009510((undefined8 *)local_550);
              local_578 = local_528;
              _snprintf_s((char *)(lVar16 + 0x129),0x10,0xff,"%s");
              local_49c = FUN_180010a20(local_538,"Index",0);
              puVar12 = (undefined4 *)FUN_180009510((undefined8 *)local_550);
              *puVar12 = local_49c;
              local_528 = (code *)FUN_1800109a0(local_538,"GroupInfo",(char *)0x0);
              if (local_528 != (code *)0x0) {
                local_430 = (code *)FUN_1800109a0(local_538,"GroupInfo",(char *)0x0);
                lVar16 = FUN_180009510((undefined8 *)local_550);
                local_578 = local_430;
                _snprintf_s((char *)(lVar16 + 0x339),0x100,0xff,"%s");
              }
              local_52f = FUN_180010a60(local_538,"Combination",0);
              lVar16 = FUN_180009510((undefined8 *)local_550);
              *(undefined1 *)(lVar16 + 0x448) = local_52f;
              local_530 = FUN_180010a60(local_538,"CommEnable",0);
              lVar16 = FUN_180009510((undefined8 *)local_550);
              *(undefined1 *)(lVar16 + 0x28) = local_530;
              local_528 = (code *)FUN_1800109a0(local_538,"Guid",(char *)0x0);
              if (local_528 != (code *)0x0) {
                lVar16 = FUN_180009510((undefined8 *)local_550);
                local_578 = local_528;
                _snprintf_s((char *)(lVar16 + 4),0x24,0x23,"%s");
              }
              local_4d0 = FUN_18001b690(local_538,"Value");
              if ((local_4d0 != 0) &&
                 (local_4e8 = (char *)FUN_180010aa0(local_4d0), local_4e8 != (char *)0x0)) {
                basic_string<>(local_b8,"");
                lVar16 = FUN_180010930(local_4d0,"Base64");
                if (lVar16 == 0) {
                  FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_b8,local_4e8);
                }
                else {
                  basic_string<>(local_78,local_4e8);
                  local_460 = FUN_1800033f0(local_38,(
                                                  basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                                  *)local_78);
                  FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_b8,(basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                          *)local_460);
                  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *
                                  )local_38);
                  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *
                                  )local_78);
                }
                lVar16 = FUN_180009510((undefined8 *)local_550);
                puVar19 = (undefined1 *)(lVar16 + 0x139);
                for (lVar18 = 0x100; lVar18 != 0; lVar18 = lVar18 + -1) {
                  *puVar19 = 0;
                  puVar19 = puVar19 + 1;
                }
                local_428 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_b8);
                lVar16 = FUN_180009510((undefined8 *)local_550);
                _snprintf((char *)(lVar16 + 0x139),0xff,"%s");
                uVar13 = FUN_180003ee0((longlong)local_b8);
                if (0xff < uVar13) {
                  lVar16 = FUN_180009510((undefined8 *)local_550);
                  pbVar14 = (byte *)(lVar16 + 0x129);
                  lVar16 = (longlong)"string" - (longlong)pbVar14;
                  do {
                    bVar1 = *pbVar14;
                    if (bVar1 != pbVar14[lVar16]) {
                      uVar8 = -(uint)(bVar1 < pbVar14[lVar16]) | 1;
                      goto LAB_18003157c;
                    }
                    pbVar14 = pbVar14 + 1;
                  } while (bVar1 != 0);
                  uVar8 = 0;
LAB_18003157c:
                  if (uVar8 == 0) {
                    lVar16 = FUN_180009510((undefined8 *)local_550);
                    *(undefined4 *)(lVar16 + 0x450) = 1;
                    lVar16 = FUN_180009510((undefined8 *)local_550);
                    if (*(int *)(lVar16 + 0x450) != 0) {
                      lVar16 = FUN_180009510((undefined8 *)local_550);
                      local_478 = CONCAT44(0,*(uint *)(lVar16 + 0x450));
                      auVar2._8_8_ = 0;
                      auVar2._0_8_ = local_478;
                      uVar13 = SUB168(ZEXT816(0x60) * auVar2,0);
                      if (SUB168(ZEXT816(0x60) * auVar2,8) != 0) {
                        uVar13 = 0xffffffffffffffff;
                      }
                      _Var15 = uVar13 + 8;
                      if (0xfffffffffffffff7 < uVar13) {
                        _Var15 = 0xffffffffffffffff;
                      }
                      local_4c0 = (undefined4 *)thunk_FUN_1800502e4(_Var15);
                      if (local_4c0 == (undefined4 *)0x0) {
                        local_490 = (undefined4 *)0x0;
                      }
                      else {
                        *local_4c0 = (undefined4)local_478;
                        local_490 = local_4c0 + 2;
                      }
                      lVar16 = FUN_180009510((undefined8 *)local_550);
                      *(undefined4 **)(lVar16 + 0x468) = local_490;
                      lVar16 = FUN_180009510((undefined8 *)local_550);
                      if (*(longlong *)(lVar16 + 0x468) == 0) {
                        cVar5 = HSlog_ShouldLog(4);
                        if (cVar5 != '\0') {
                          p_Var10 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
                          uVar11 = FUN_180003ec0(p_Var10);
                          local_570 = 0xcf6;
                          local_578 = (code *)0x1800595a0;
                          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] new pByteValue memroy is error"
                                         ,uVar11,*(undefined4 *)(param_1 + 0x48));
                        }
                        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                         *)local_b8);
                        goto LAB_180031e6a;
                      }
                      lVar16 = FUN_180009510((undefined8 *)local_550);
                      puVar19 = *(undefined1 **)(lVar16 + 0x468);
                      for (lVar18 = 0x60; lVar18 != 0; lVar18 = lVar18 + -1) {
                        *puVar19 = 0;
                        puVar19 = puVar19 + 1;
                      }
                      local_558 = 0;
                      while (lVar16 = FUN_180009510((undefined8 *)local_550),
                            local_558 < *(uint *)(lVar16 + 0x450)) {
                        lVar16 = FUN_180009510((undefined8 *)local_550);
                        if (*(longlong *)
                             (*(longlong *)(lVar16 + 0x468) + (longlong)(int)local_558 * 0x60) != 0)
                        {
                          lVar16 = FUN_180009510((undefined8 *)local_550);
                          local_450 = *(void **)(*(longlong *)(lVar16 + 0x468) +
                                                (longlong)(int)local_558 * 0x60);
                          operator_delete__(local_450);
                          lVar16 = FUN_180009510((undefined8 *)local_550);
                          *(undefined8 *)
                           (*(longlong *)(lVar16 + 0x468) + (longlong)(int)local_558 * 0x60) = 0;
                        }
                        uVar11 = FUN_180003ee0((longlong)local_b8);
                        local_520 = (int)uVar11 + 1;
                        local_418 = thunk_FUN_1800502e4((longlong)local_520);
                        lVar16 = FUN_180009510((undefined8 *)local_550);
                        *(undefined8 *)
                         (*(longlong *)(lVar16 + 0x468) + (longlong)(int)local_558 * 0x60) =
                             local_418;
                        lVar16 = FUN_180009510((undefined8 *)local_550);
                        if (*(longlong *)
                             (*(longlong *)(lVar16 + 0x468) + (longlong)(int)local_558 * 0x60) == 0)
                        {
                          cVar5 = HSlog_ShouldLog(4);
                          if (cVar5 != '\0') {
                            p_Var10 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
                            uVar11 = FUN_180003ec0(p_Var10);
                            local_570 = 0xd04;
                            local_578 = (code *)0x180059600;
                            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] new char memroy is error",
                                           uVar11,*(undefined4 *)(param_1 + 0x48));
                          }
                        }
                        else {
                          lVar16 = FUN_180009510((undefined8 *)local_550);
                          *(undefined4 *)
                           (*(longlong *)(lVar16 + 0x468) + 0x50 + (longlong)(int)local_558 * 0x60)
                               = 1;
                          local_440 = (longlong)local_520;
                          lVar18 = FUN_180009510((undefined8 *)local_550);
                          puVar19 = *(undefined1 **)
                                     (*(longlong *)(lVar18 + 0x468) +
                                     (longlong)(int)local_558 * 0x60);
                          for (lVar16 = local_440; lVar16 != 0; lVar16 = lVar16 + -1) {
                            *puVar19 = 0;
                            puVar19 = puVar19 + 1;
                          }
                          local_408 = (code *)FUN_180003ec0((_String_val<std::_Simple_types<char>_>
                                                             *)local_b8);
                          local_3f8 = (size_t)(local_520 + -1);
                          local_410 = (size_t)local_520;
                          lVar16 = FUN_180009510((undefined8 *)local_550);
                          local_578 = local_408;
                          _snprintf_s(*(char **)(*(longlong *)(lVar16 + 0x468) +
                                                (longlong)(int)local_558 * 0x60),local_410,local_3f8
                                      ,"%s");
                          lVar16 = FUN_180009510((undefined8 *)local_550);
                          *(int *)(*(longlong *)(lVar16 + 0x468) + 8 +
                                  (longlong)(int)local_558 * 0x60) = local_520;
                          lVar16 = FUN_180009510((undefined8 *)local_550);
                          *(int *)(*(longlong *)(lVar16 + 0x468) + 0xc +
                                  (longlong)(int)local_558 * 0x60) = local_520;
                        }
                        local_558 = local_558 + 1;
                      }
                    }
                  }
                }
                ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_b8);
              }
              local_4e0 = FUN_18001b690(local_538,"LinkInfo");
              if (local_4e0 == 0) {
LAB_180031be7:
                local_4c8 = FUN_18001b690(local_538,"SubIOInfo");
                if ((local_4c8 != 0) &&
                   (local_4f4 = FUN_180010a20(local_4c8,"SubCount",0), 0 < local_4f4)) {
                  local_4d8 = (ulonglong)local_4f4;
                  auVar4._8_8_ = 0;
                  auVar4._0_8_ = local_4d8;
                  uVar13 = SUB168(ZEXT816(0x130) * auVar4,0);
                  if (SUB168(ZEXT816(0x130) * auVar4,8) != 0) {
                    uVar13 = 0xffffffffffffffff;
                  }
                  _Var15 = uVar13 + 8;
                  if (0xfffffffffffffff7 < uVar13) {
                    _Var15 = 0xffffffffffffffff;
                  }
                  local_4f0 = (int *)thunk_FUN_1800502e4(_Var15);
                  if (local_4f0 == (int *)0x0) {
                    local_488 = (int *)0x0;
                  }
                  else {
                    *local_4f0 = (int)local_4d8;
                    local_578 = FUN_18001b900;
                    FUN_180050268((longlong)(local_4f0 + 2),0x130,(int)local_4d8,FUN_18001b890);
                    local_488 = local_4f0 + 2;
                  }
                  local_438 = local_488;
                  lVar16 = FUN_180009510((undefined8 *)local_550);
                  *(int **)(lVar16 + 0x470) = local_438;
                  lVar16 = FUN_180009510((undefined8 *)local_550);
                  if (*(longlong *)(lVar16 + 0x470) != 0) {
                    local_51c = 0;
                    for (local_500 = FUN_18001b690(local_4c8,"IOItem"); local_500 != 0;
                        local_500 = FUN_18001b6c0(local_500,"IOItem")) {
                      local_468 = (code *)FUN_1800109a0(local_500,"Name",(char *)0x0);
                      lVar16 = FUN_180009510((undefined8 *)local_550);
                      local_578 = local_468;
                      _snprintf_s((char *)(*(longlong *)(lVar16 + 0x470) +
                                          (longlong)local_51c * 0x130),0x100,0xff,"%s");
                      local_4a0 = FUN_180010a20(local_500,"Type",0);
                      lVar16 = FUN_180009510((undefined8 *)local_550);
                      *(undefined4 *)
                       (*(longlong *)(lVar16 + 0x470) + 0x100 + (longlong)local_51c * 0x130) =
                           local_4a0;
                      local_51c = local_51c + 1;
                    }
                    lVar16 = FUN_180009510((undefined8 *)local_550);
                    *(int *)(lVar16 + 0x450) = local_51c;
                  }
                }
              }
              else {
                local_4f8 = FUN_180010a20(local_4e0,"LinkCount",0);
                if (0 < local_4f8) {
                  local_470 = (ulonglong)local_4f8;
                  auVar3._8_8_ = 0;
                  auVar3._0_8_ = local_470;
                  _Var15 = SUB168(ZEXT816(0x94) * auVar3,0);
                  if (SUB168(ZEXT816(0x94) * auVar3,8) != 0) {
                    _Var15 = 0xffffffffffffffff;
                  }
                  local_510 = thunk_FUN_1800502e4(_Var15);
                  local_400 = local_510;
                  if (local_510 != 0) {
                    local_540 = 0;
                    for (local_508 = FUN_18001b690(local_4e0,"LinkItem"); local_508 != 0;
                        local_508 = FUN_18001b6c0(local_508,"LinkItem")) {
                      uVar9 = FUN_180010a20(local_508,"ModuleID",0);
                      *(undefined4 *)(local_510 + (longlong)local_540 * 0x94) = uVar9;
                      puVar19 = (undefined1 *)(local_510 + 0x14 + (longlong)local_540 * 0x94);
                      for (lVar16 = 0x80; lVar16 != 0; lVar16 = lVar16 + -1) {
                        *puVar19 = 0;
                        puVar19 = puVar19 + 1;
                      }
                      puVar19 = (undefined1 *)(local_510 + 4 + (longlong)local_540 * 0x94);
                      for (lVar16 = 0x10; lVar16 != 0; lVar16 = lVar16 + -1) {
                        *puVar19 = 0;
                        puVar19 = puVar19 + 1;
                      }
                      local_578 = (code *)FUN_1800109a0(local_508,"Name",(char *)0x0);
                      _snprintf_s((char *)(local_510 + 0x14 + (longlong)local_540 * 0x94),0x80,0x7f,
                                  "%s");
                      local_578 = (code *)FUN_1800109a0(local_508,"Type",(char *)0x0);
                      _snprintf_s((char *)(local_510 + 4 + (longlong)local_540 * 0x94),0x10,0xf,"%s"
                                 );
                      local_540 = local_540 + 1;
                    }
                    lVar16 = FUN_180009510((undefined8 *)local_550);
                    *(int *)(lVar16 + 0x43c) = local_540;
                    lVar16 = FUN_180009510((undefined8 *)local_550);
                    *(longlong *)(lVar16 + 0x440) = local_510;
                    goto LAB_180031be7;
                  }
                }
              }
            }
          }
LAB_180031e6a:
          local_538 = FUN_18001b6c0(local_538,"VarItem");
          lVar16 = FUN_180009510((undefined8 *)local_550);
          basic_string<>(local_98,(char *)(lVar16 + 0x29));
          this = (shared_ptr<__ExceptionPtr> *)
                 FUN_180035970((longlong *)(param_1 + 0xf8),
                               (_String_val<std::_Simple_types<char>_> *)local_98);
          std::shared_ptr<__ExceptionPtr>::operator=(this,local_550);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_98);
          FUN_180016480((longlong)local_550);
        }
        local_4a8 = FUN_18001b690(local_4b8,"GroupInfo");
        if ((local_4a8 != 0) && (lVar16 = FUN_180010aa0(local_4a8), lVar16 != 0)) {
          pcVar17 = (char *)FUN_180010aa0(local_4a8);
          FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                        (param_1 + 0x105a8),pcVar17);
          basic_string<>(local_58,"\v");
          local_458 = FUN_180002570(local_3e8,
                                    (_String_val<std::_Simple_types<char>_> *)(param_1 + 0x105a8),
                                    (_String_val<std::_Simple_types<char>_> *)local_58);
          local_448 = local_458;
          FUN_180035640((_Container_base0 *)(param_1 + 0x105c8),local_458);
          FUN_180004780(local_3e8);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_58);
        }
        FUN_180011470(local_3c8);
      }
    }
  }
  else {
    local_518 = 0xe0000204;
    cVar5 = HSlog_ShouldLog(4);
    if (cVar5 != '\0') {
      p_Var10 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
      uVar11 = FUN_180003ec0(p_Var10);
      local_568 = local_518;
      local_570 = 0xca6;
      local_578 = (code *)0x180059418;
      HSlog_LogPrint(4,&DAT_180059440,uVar11,*(undefined4 *)(param_1 + 0x48));
    }
    FUN_180011470(local_3c8);
  }
  return local_518;
}

