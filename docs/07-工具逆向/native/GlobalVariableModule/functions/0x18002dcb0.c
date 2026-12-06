// rea decompile_all
// name: FUN_18002dcb0
// address: 0x18002dcb0
// body: available
// range: 0x18002dcb0-0x18002eb0d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002dcb0(longlong param_1,undefined8 *param_2,byte *param_3,undefined1 *param_4,
                 uint param_5,uint *param_6,undefined4 param_7)

{
  byte bVar1;
  bool bVar2;
  char cVar3;
  uint uVar4;
  longlong lVar5;
  void *pvVar6;
  longlong *plVar7;
  undefined8 uVar8;
  _String_val<std::_Simple_types<char>_> *p_Var9;
  byte *pbVar10;
  char *pcVar11;
  undefined1 *puVar12;
  uint *puVar13;
  undefined1 auStackY_2d8 [32];
  int local_298;
  int local_290;
  uint local_28c;
  uint local_288;
  uint local_284;
  uint local_280;
  uint local_27c;
  int local_278;
  ulonglong local_270;
  int local_268;
  undefined4 local_264;
  int local_260;
  int local_25c;
  int local_258;
  int local_254;
  undefined4 local_250;
  int local_24c;
  int local_248;
  int local_244;
  int local_240;
  int local_23c;
  int local_238;
  undefined4 local_234;
  int local_230;
  int local_22c;
  longlong local_228;
  int local_220;
  longlong local_218;
  int local_210;
  undefined1 *local_208;
  _Container_base0 *local_200;
  void *local_1f8;
  _String_val<std::_Simple_types<char>_> *local_1f0;
  void *local_1e8;
  _Container_base0 *local_1e0;
  _Container_base0 local_1d8 [24];
  _Container_base0 local_1c0 [24];
  _Container_base0 local_1a8 [24];
  rsize_t local_190;
  rsize_t local_188;
  longlong local_180;
  longlong local_178;
  longlong local_170;
  rsize_t local_168;
  longlong local_160;
  longlong local_158;
  undefined8 local_150;
  undefined8 local_148;
  undefined8 local_140;
  undefined8 local_138;
  undefined8 local_130;
  void *local_128;
  uint local_120 [50];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_58 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_148 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_2d8;
  lVar5 = FUN_180009510(param_2);
  basic_string<>(local_38,(char *)(lVar5 + 0x129));
  local_290 = 6;
  lVar5 = FUN_180009510(param_2);
  basic_string<>(local_58,(char *)(lVar5 + 0x29));
  local_298 = 0;
  bVar2 = false;
  lVar5 = FUN_180009510(param_2);
  if (*(char *)(lVar5 + 0x448) != '\0') {
    local_270 = 0;
    while (lVar5 = FUN_180009510(param_2), local_270 < *(uint *)(lVar5 + 0x450)) {
      lVar5 = FUN_180009510(param_2);
      pbVar10 = param_3;
      do {
        bVar1 = *pbVar10;
        if (bVar1 != pbVar10[(*(longlong *)(lVar5 + 0x470) + local_270 * 0x130) - (longlong)param_3]
           ) {
          uVar4 = -(uint)(bVar1 < pbVar10[(*(longlong *)(lVar5 + 0x470) + local_270 * 0x130) -
                                          (longlong)param_3]) | 1;
          goto LAB_18002ddda;
        }
        pbVar10 = pbVar10 + 1;
      } while (bVar1 != 0);
      uVar4 = 0;
LAB_18002ddda:
      if (uVar4 == 0) {
        lVar5 = FUN_180009510(param_2);
        local_290 = *(int *)(*(longlong *)(lVar5 + 0x470) + 0x100 + local_270 * 0x130);
        FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_58,
                      (char *)param_3);
        bVar2 = true;
        break;
      }
      local_270 = local_270 + 1;
    }
    if (!bVar2) {
      local_23c = -0x1fffffe8;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_58);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
      FUN_180016480((longlong)param_2);
      return local_23c;
    }
  }
  if ((bVar2) || (lVar5 = FUN_180009510(param_2), *(char *)(lVar5 + 0x448) == '\0')) {
    lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
    pbVar10 = &DAT_180057bd4;
    do {
      bVar1 = *pbVar10;
      if (bVar1 != pbVar10[lVar5 + -0x180057bd4]) {
        uVar4 = -(uint)(bVar1 < pbVar10[lVar5 + -0x180057bd4]) | 1;
        goto LAB_18002dec4;
      }
      pbVar10 = pbVar10 + 1;
    } while (bVar1 != 0);
    uVar4 = 0;
LAB_18002dec4:
    if ((uVar4 == 0) || (local_290 == 0)) {
      vector<>((undefined8 *)local_1c0);
      lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_58);
      local_230 = FUN_18002eb10(param_1,lVar5,local_1c0);
      if (local_230 != 0) {
        FUN_1800351b0(local_1c0);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_58)
        ;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38)
        ;
        FUN_180016480((longlong)param_2);
        return local_230;
      }
      lVar5 = FUN_180035220((longlong *)local_1c0);
      local_27c = (uint)(lVar5 << 2);
      *param_6 = local_27c;
      if ((int)param_5 < (int)local_27c) {
        local_25c = -0x1fffffee;
        FUN_1800351b0(local_1c0);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_58)
        ;
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38)
        ;
        FUN_180016480((longlong)param_2);
        return local_25c;
      }
      local_188 = (rsize_t)(int)local_27c;
      pvVar6 = (void *)FUN_180007090((undefined8 *)local_1c0);
      memcpy_s(param_4,(longlong)(int)local_27c,pvVar6,local_188);
      FUN_1800351b0(local_1c0);
      local_298 = 0;
    }
    else {
      lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
      pcVar11 = "float";
      do {
        bVar1 = *pcVar11;
        if (bVar1 != pcVar11[lVar5 + -0x1800590dc]) {
          uVar4 = -(uint)(bVar1 < (byte)pcVar11[lVar5 + -0x1800590dc]) | 1;
          goto LAB_18002e057;
        }
        pcVar11 = pcVar11 + 1;
      } while (bVar1 != 0);
      uVar4 = 0;
LAB_18002e057:
      if ((uVar4 == 0) || (local_290 == 1)) {
        vector<>((undefined8 *)local_1a8);
        lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_58);
        local_210 = FUN_18002ec20(param_1,lVar5,local_1a8);
        if (local_210 != 0) {
          FUN_1800351b0(local_1a8);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_58);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_38);
          FUN_180016480((longlong)param_2);
          return local_210;
        }
        lVar5 = FUN_180035220((longlong *)local_1a8);
        local_284 = (uint)(lVar5 << 2);
        *param_6 = local_284;
        if ((int)param_5 < (int)local_284) {
          local_254 = -0x1fffffee;
          FUN_1800351b0(local_1a8);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_58);
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_38);
          FUN_180016480((longlong)param_2);
          return local_254;
        }
        local_168 = (rsize_t)(int)local_284;
        pvVar6 = (void *)FUN_180007090((undefined8 *)local_1a8);
        memcpy_s(param_4,(longlong)(int)local_284,pvVar6,local_168);
        FUN_1800351b0(local_1a8);
        local_298 = 0;
      }
      else {
        lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
        pbVar10 = &DAT_1800590e4;
        do {
          bVar1 = *pbVar10;
          if (bVar1 != pbVar10[lVar5 + -0x1800590e4]) {
            uVar4 = -(uint)(bVar1 < pbVar10[lVar5 + -0x1800590e4]) | 1;
            goto LAB_18002e1f0;
          }
          pbVar10 = pbVar10 + 1;
        } while (bVar1 != 0);
        uVar4 = 0;
LAB_18002e1f0:
        if ((uVar4 == 0) || (local_290 == 3)) {
          local_1e8 = (void *)0x0;
          local_288 = 0;
          local_234 = 0;
          lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_58);
          local_24c = FUN_18002f430(param_1,lVar5,&local_1e8,&local_288,&local_234);
          if (local_24c != 0) {
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_58);
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_38);
            FUN_180016480((longlong)param_2);
            return local_24c;
          }
          *param_6 = local_288;
          if ((int)param_5 < (int)local_288) {
            local_220 = -0x1fffffee;
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_58);
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_38);
            FUN_180016480((longlong)param_2);
            return local_220;
          }
          memcpy_s(param_4,(longlong)(int)local_288,local_1e8,(longlong)(int)local_288);
          local_298 = 0;
        }
        else {
          lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
          pcVar11 = "string";
          do {
            bVar1 = *pcVar11;
            if (bVar1 != pcVar11[lVar5 + -0x180057cdc]) {
              uVar4 = -(uint)(bVar1 < (byte)pcVar11[lVar5 + -0x180057cdc]) | 1;
              goto LAB_18002e355;
            }
            pcVar11 = pcVar11 + 1;
          } while (bVar1 != 0);
          uVar4 = 0;
LAB_18002e355:
          if ((uVar4 == 0) || (local_290 == 2)) {
            vector<>((undefined8 *)local_1d8);
            lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_58);
            local_244 = FUN_18002ed30(param_1,lVar5,local_1d8);
            if (local_244 != 0) {
              FUN_180004780(local_1d8);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_58);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_38);
              FUN_180016480((longlong)param_2);
              return local_244;
            }
            local_280 = 0;
            local_200 = local_1d8;
            plVar7 = FUN_180035700((longlong)local_200,&local_138);
            local_158 = *plVar7;
            plVar7 = FUN_180016770((undefined8 *)local_200,&local_130);
            local_228 = *plVar7;
            while (bVar2 = FID_conflict_operator__(&local_228,&local_158), bVar2) {
              local_180 = FUN_180007090(&local_228);
              local_178 = (longlong)(int)local_280;
              uVar8 = FUN_180003ee0(local_180);
              local_280 = (int)local_178 + (int)uVar8;
              FUN_180037fa0(&local_228);
            }
            *param_6 = local_280;
            if ((int)param_5 < (int)local_280) {
              local_22c = -0x1fffffee;
              FUN_180004780(local_1d8);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_58);
              ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_38);
              FUN_180016480((longlong)param_2);
              return local_22c;
            }
            local_160 = (longlong)(int)param_5;
            puVar12 = param_4;
            for (lVar5 = local_160; lVar5 != 0; lVar5 = lVar5 + -1) {
              *puVar12 = 0;
              puVar12 = puVar12 + 1;
            }
            local_268 = 0;
            local_1e0 = local_1d8;
            local_208 = param_4;
            plVar7 = FUN_180035700((longlong)local_1e0,&local_150);
            local_170 = *plVar7;
            plVar7 = FUN_180016770((undefined8 *)local_1e0,&local_140);
            local_218 = *plVar7;
            while (bVar2 = FID_conflict_operator__(&local_218,&local_170), bVar2) {
              local_1f0 = (_String_val<std::_Simple_types<char>_> *)FUN_180007090(&local_218);
              uVar8 = FUN_180003ee0((longlong)local_1f0);
              local_278 = (int)uVar8;
              local_208 = local_208 + local_268;
              local_190 = (rsize_t)local_278;
              pvVar6 = (void *)FUN_180003ec0(local_1f0);
              memcpy_s(local_208,(longlong)local_278,pvVar6,local_190);
              local_268 = local_278;
              FUN_180037fa0(&local_218);
            }
            FUN_180004780(local_1d8);
            local_298 = 0;
          }
          else {
            lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
            pcVar11 = "image";
            do {
              bVar1 = *pcVar11;
              if (bVar1 != pcVar11[lVar5 + -0x1800590ec]) {
                uVar4 = -(uint)(bVar1 < (byte)pcVar11[lVar5 + -0x1800590ec]) | 1;
                goto LAB_18002e6a7;
              }
              pcVar11 = pcVar11 + 1;
            } while (bVar1 != 0);
            uVar4 = 0;
LAB_18002e6a7:
            if ((uVar4 == 0) || (local_290 == 4)) {
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                p_Var9 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
                uVar8 = FUN_180003ec0(p_Var9);
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] get image start",uVar8,
                               *(undefined4 *)(param_1 + 0x48));
              }
              local_128 = (void *)0x0;
              puVar13 = local_120;
              for (lVar5 = 200; lVar5 != 0; lVar5 = lVar5 + -1) {
                *(undefined1 *)puVar13 = 0;
                puVar13 = (uint *)((longlong)puVar13 + 1);
              }
              local_264 = 0;
              lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_58);
              local_260 = FUN_18002f4b0(param_1,lVar5,&local_128,&local_264,param_7);
              if (local_260 != 0) {
                ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_58);
                ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_38);
                FUN_180016480((longlong)param_2);
                return local_260;
              }
              *param_6 = local_120[0];
              if (param_5 < local_120[0]) {
                cVar3 = HSlog_ShouldLog(4);
                if (cVar3 != '\0') {
                  p_Var9 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
                  uVar8 = FUN_180003ec0(p_Var9);
                  HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] get image end",uVar8,
                                 *(undefined4 *)(param_1 + 0x48));
                }
                local_258 = -0x1fffffee;
                ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_58);
                ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                                local_38);
                FUN_180016480((longlong)param_2);
                return local_258;
              }
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                p_Var9 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
                uVar8 = FUN_180003ec0(p_Var9);
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] get image sharename:[%s]",uVar8,
                               *(undefined4 *)(param_1 + 0x48));
              }
              memcpy_s(param_4,(ulonglong)local_120[0],local_128,(ulonglong)local_120[0]);
              cVar3 = HSlog_ShouldLog(4);
              local_298 = 0;
              if (cVar3 != '\0') {
                p_Var9 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
                uVar8 = FUN_180003ec0(p_Var9);
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] get image end",uVar8,
                               *(undefined4 *)(param_1 + 0x48));
              }
            }
            else {
              lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_38);
              pcVar11 = "pointset";
              do {
                bVar1 = *pcVar11;
                if (bVar1 != pcVar11[lVar5 + -0x180059250]) {
                  uVar4 = -(uint)(bVar1 < (byte)pcVar11[lVar5 + -0x180059250]) | 1;
                  goto LAB_18002e977;
                }
                pcVar11 = pcVar11 + 1;
              } while (bVar1 != 0);
              uVar4 = 0;
LAB_18002e977:
              if ((uVar4 == 0) || (local_290 == 5)) {
                local_1f8 = (void *)0x0;
                local_28c = 0;
                local_250 = 0;
                lVar5 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_58);
                local_248 = FUN_18002f530(param_1,lVar5,&local_1f8,&local_28c,&local_250,param_7);
                if (local_248 != 0) {
                  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *
                                  )local_58);
                  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *
                                  )local_38);
                  FUN_180016480((longlong)param_2);
                  return local_248;
                }
                *param_6 = local_28c;
                if ((int)param_5 < (int)local_28c) {
                  local_240 = -0x1fffffee;
                  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *
                                  )local_58);
                  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *
                                  )local_38);
                  FUN_180016480((longlong)param_2);
                  return local_240;
                }
                memcpy_s(param_4,(longlong)(int)local_28c,local_1f8,(longlong)(int)local_28c);
                local_298 = 0;
              }
            }
          }
        }
      }
    }
  }
  else {
    local_298 = -0x1fffffe8;
  }
  local_238 = local_298;
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_58);
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
  FUN_180016480((longlong)param_2);
  return local_238;
}

