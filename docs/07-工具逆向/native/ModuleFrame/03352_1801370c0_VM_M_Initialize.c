
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_Initialize(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  char cVar4;
  code *pcVar5;
  char cVar6;
  errno_t eVar7;
  uint uVar8;
  int iVar9;
  longlong lVar10;
  undefined8 uVar11;
  undefined2 *puVar12;
  longlong lVar13;
  wchar_t *pwVar14;
  undefined8 *puVar15;
  char *pcVar16;
  ulonglong uVar17;
  undefined1 auStack_1c8 [32];
  undefined4 local_1a8;
  char *local_1a0;
  int local_198;
  int local_190;
  int local_188;
  undefined2 local_178 [8];
  undefined8 local_168;
  undefined8 local_160;
  undefined2 local_158 [8];
  undefined8 local_148;
  undefined8 local_140;
  undefined1 local_138 [8];
  longlong *local_130;
  undefined1 local_128 [32];
  wchar_t local_108;
  undefined6 uStack_106;
  ulonglong local_f8;
  ulonglong local_f0;
  undefined2 local_e8;
  undefined6 uStack_e6;
  ulonglong local_d8;
  ulonglong local_d0;
  void *local_c8 [3];
  ulonglong local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x1370c0  144  VM_M_Initialize */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  if (param_1 == 0) {
    return 0xe0000001;
  }
  DAT_1802a66c4 = (int)*(char *)(param_1 + 0x400);
  lVar13 = 0;
  if (*(char *)(param_1 + 0x401) == '\0') {
    DAT_1802a66bc = (DAT_1802a66c4 == 1) + 1;
  }
  else {
    DAT_1802a66bc = (int)*(char *)(param_1 + 0x401);
  }
  DAT_1802b22a0 = (int)*(char *)(param_1 + 0x403);
  if ((byte)(*(char *)(param_1 + 0x411) - 1U) < 0x27) {
    DAT_1802a6680 = (int)*(char *)(param_1 + 0x411);
  }
  if (*(int *)(param_1 + 0x414) - 1U < 99999) {
    DAT_1802a6684 = *(int *)(param_1 + 0x414);
  }
  lVar10 = -1;
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_1 + 0x200 + lVar10) != '\0');
  if (lVar10 != 0) {
    FUN_1800daac0(&local_e8,param_1 + 0x200,
                  CONCAT31(*(char *)(param_1 + 0x400) >> 7,DAT_1802a66c4 == 1));
    uVar17 = (ulonglong)((int)local_d8 + -1);
    if (local_d8 <= uVar17) {
      std::_Xout_of_range("invalid string position");
      pcVar5 = (code *)swi(3);
      uVar11 = (*pcVar5)();
      return uVar11;
    }
    puVar12 = &local_e8;
    if (7 < local_d0) {
      puVar12 = (undefined2 *)CONCAT62(uStack_e6,local_e8);
    }
    if (puVar12[uVar17] == 0x5c) {
LAB_180137213:
      puVar12 = (undefined2 *)FUN_18003ee80(&local_e8,local_c8,0);
      if (&local_e8 != puVar12) {
        if (7 < local_d0) {
          operator_delete((void *)CONCAT62(uStack_e6,local_e8));
        }
        local_d0 = 7;
        local_d8 = 0;
        local_e8 = 0;
        FUN_18003ee10(&local_e8,puVar12);
      }
      if (7 < local_b0) {
        operator_delete(local_c8[0]);
      }
    }
    else {
      if (local_d8 <= uVar17) {
        std::_Xout_of_range("invalid string position");
        pcVar5 = (code *)swi(3);
        uVar11 = (*pcVar5)();
        return uVar11;
      }
      puVar12 = &local_e8;
      if (7 < local_d0) {
        puVar12 = (undefined2 *)CONCAT62(uStack_e6,local_e8);
      }
      if (puVar12[uVar17] == 0x2f) goto LAB_180137213;
    }
    puVar12 = (undefined2 *)FUN_18008f660();
    if (puVar12 != &local_e8) {
      FUN_18003efa0(puVar12,&local_e8,0,0xffffffffffffffff);
    }
    if (7 < local_d0) {
      operator_delete((void *)CONCAT62(uStack_e6,local_e8));
    }
  }
  FUN_1801435c0(*(char *)(param_1 + 0x410) != '\0');
  if ((DAT_1802b3d08 & 1) == 0) {
    DAT_1802b3d08 = DAT_1802b3d08 | 1;
    FUN_1800a9c80();
    atexit((_func_5014 *)&LAB_180203070);
  }
  FUN_1800aa4a0(&DAT_1802b3d10,*(char *)(param_1 + 0x410) != '\0');
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    uVar11 = FUN_18001db50();
    local_1a0 = "win64 v4.4.0 build Jul  7 2025, 18:57:48";
    local_1a8 = 0x40;
    FUN_180015b40(uVar11,2,"[%s@%d] [Init][Begin]SDK Version: %s","VM_M_Initialize");
  }
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    pcVar16 = "Sync";
    if (*(char *)(param_1 + 0x410) != '\0') {
      pcVar16 = "Async";
    }
    uVar11 = FUN_18001db50();
    local_190 = DAT_1802a6684;
    local_198 = DAT_1802a6680;
    local_1a8 = 0x42;
    local_1a0 = pcVar16;
    FUN_180015b40(uVar11,2,
                  "[%s@%d] [Init] Log Mode %s. Default history result count[%d], History result count when loop[%d]"
                  ,"VM_M_Initialize");
  }
  pcVar16 = *(char **)(param_1 + 0x408);
  if (pcVar16 != (char *)0x0) {
    uVar11 = FUN_18008fc30();
    if (*pcVar16 != '\0') {
      lVar13 = -1;
      do {
        lVar13 = lVar13 + 1;
      } while (pcVar16[lVar13] != '\0');
    }
    FUN_180006300(uVar11,pcVar16,lVar13);
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      pcVar16 = (char *)FUN_18008fc30();
      if (0xf < *(ulonglong *)(pcVar16 + 0x18)) {
        pcVar16 = *(char **)pcVar16;
      }
      uVar11 = FUN_18001db50();
      local_1a8 = 0x47;
      local_1a0 = pcVar16;
      FUN_180015b40(uVar11,2,"[%s@%d] [Init]LoadModuleData path[%s]","VM_M_Initialize");
    }
  }
  lVar13 = -1;
  do {
    lVar13 = lVar13 + 1;
  } while (*(char *)(param_1 + lVar13) != '\0');
  if (lVar13 == 0) goto LAB_1801375e2;
  FUN_1800daac0(&local_108,param_1,DAT_1802a66c4 == 1);
  pwVar14 = &local_108;
  if (7 < local_f0) {
    pwVar14 = (wchar_t *)CONCAT62(uStack_106,local_108);
  }
  eVar7 = _waccess_s(pwVar14,0);
  if (eVar7 != 0) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      local_140 = 7;
      local_148 = 0;
      local_158[0] = 0;
      FUN_18003efa0(local_158,&local_108,0,0xffffffffffffffff);
      pcVar16 = (char *)FUN_1800dabb0(local_a8,local_158,1);
      if (0xf < *(ulonglong *)(pcVar16 + 0x18)) {
        pcVar16 = *(char **)pcVar16;
      }
      uVar11 = FUN_18001db50();
      local_1a8 = 0x5a;
      local_1a0 = pcVar16;
      FUN_180015b40(uVar11,4,"[%s@%d] [Init]Can\'t access the module path: %s","VM_M_Initialize");
      if (0xf < local_90) {
        operator_delete(local_a8[0]);
      }
    }
    if (7 < local_f0) {
      operator_delete((void *)CONCAT62(uStack_106,local_108));
    }
    return 0xe0000001;
  }
  uVar17 = local_f8 - 1;
  if (local_f8 <= uVar17) {
    std::_Xout_of_range("invalid string position");
    pcVar5 = (code *)swi(3);
    uVar11 = (*pcVar5)();
    return uVar11;
  }
  pwVar14 = &local_108;
  if (7 < local_f0) {
    pwVar14 = (wchar_t *)CONCAT62(uStack_106,local_108);
  }
  if (pwVar14[uVar17] == L'\\') {
LAB_1801374b9:
    pwVar14 = (wchar_t *)FUN_18003ee80(&local_108,local_48,0);
    if (&local_108 != pwVar14) {
      if (7 < local_f0) {
        operator_delete((void *)CONCAT62(uStack_106,local_108));
      }
      local_f0 = 7;
      local_f8 = 0;
      local_108 = L'\0';
      FUN_18003ee10(&local_108,pwVar14);
    }
    if (7 < local_30) {
      operator_delete(local_48[0]);
    }
  }
  else {
    if (local_f8 <= uVar17) {
      std::_Xout_of_range("invalid string position");
      pcVar5 = (code *)swi(3);
      uVar11 = (*pcVar5)();
      return uVar11;
    }
    pwVar14 = &local_108;
    if (7 < local_f0) {
      pwVar14 = (wchar_t *)CONCAT62(uStack_106,local_108);
    }
    if (pwVar14[uVar17] == L'/') goto LAB_1801374b9;
  }
  pwVar14 = (wchar_t *)FUN_18008f5e0();
  if (pwVar14 != &local_108) {
    FUN_18003efa0(pwVar14,&local_108,0,0xffffffffffffffff);
  }
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    local_160 = 7;
    local_168 = 0;
    local_178[0] = 0;
    FUN_18003efa0(local_178,&local_108,0,0xffffffffffffffff);
    pcVar16 = (char *)FUN_1800dabb0(local_68,local_178,1);
    if (0xf < *(ulonglong *)(pcVar16 + 0x18)) {
      pcVar16 = *(char **)pcVar16;
    }
    uVar11 = FUN_18001db50();
    local_1a8 = 0x56;
    local_1a0 = pcVar16;
    FUN_180015b40(uVar11,2,"[%s@%d] [Init]Set the module path: %s","VM_M_Initialize");
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  if (7 < local_f0) {
    operator_delete((void *)CONCAT62(uStack_106,local_108));
  }
LAB_1801375e2:
  if ((DAT_1802b3e48 & 1) == 0) {
    DAT_1802b3e48 = DAT_1802b3e48 | 1;
    FUN_1800dade0();
    atexit((_func_5014 *)&LAB_1802031e0);
  }
  uVar11 = FUN_18008f5e0();
  FUN_1800db450(&DAT_1802b3e50,*(char *)(param_1 + 0x402) != '\0',uVar11);
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    uVar11 = FUN_18001db50();
    local_1a8 = 0x62;
    FUN_180015b40(uVar11,2,"[%s@%d] [Init] CallbackMgr","VM_M_Initialize");
  }
  FUN_1801e5520(&DAT_1802b2178,0);
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    uVar11 = FUN_18001db50();
    local_1a8 = 0x15;
    FUN_180015b40(uVar11,2,"[%s@%d] ReleaseMemoryRes start ","CShareMemoryResMgr::ReleaseMemoryRes")
    ;
  }
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    uVar11 = FUN_18001db50();
    local_1a8 = 0x6a;
    FUN_180015b40(uVar11,2,"[%s@%d] [Init] TopoDataMgr","VM_M_Initialize");
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  cVar6 = FUN_180108980(&DAT_1802b2890);
  if (cVar6 == '\0') {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 == '\0') {
      return 0xe0000002;
    }
    uVar11 = FUN_18001db50();
    local_1a8 = 0x6d;
    pcVar16 = "[%s@%d] [Init]Initialize topology data center failed";
  }
  else {
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      uVar11 = FUN_18001db50();
      local_1a8 = 0x70;
      FUN_180015b40(uVar11,2,"[%s@%d] [Init] ThreadPool","VM_M_Initialize");
    }
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    uVar8 = Concurrency::details::_GetConcurrency();
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      uVar11 = FUN_18001db50();
      local_1a0 = (char *)CONCAT44(local_1a0._4_4_,uVar8);
      local_1a8 = 0x1a;
      FUN_180015b40(uVar11,2,"[%s@%d] Processor num is %d","CVmThreadPool::Init");
    }
    if ((int)uVar8 < 4) {
      uVar8 = 4;
    }
    cVar6 = FUN_1800fb9f0(&DAT_1802b3998,0x10,0);
    if ((cVar6 == '\0') || (cVar6 = FUN_1800fb9f0(&DAT_1802b3a10,uVar8,1), cVar6 == '\0')) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 == '\0') {
        return 0xe0000002;
      }
      uVar11 = FUN_18001db50();
      local_1a8 = 0x73;
      pcVar16 = "[%s@%d] [Init]Initialize thread pool failed";
    }
    else {
      cVar6 = FUN_18001dbc0(2);
      if (cVar6 != '\0') {
        uVar11 = FUN_18001db50();
        local_1a8 = 0x77;
        FUN_180015b40(uVar11,2,"[%s@%d] [Init] ModuleRstCache","VM_M_Initialize");
      }
      uVar11 = FUN_18008e7e0(0);
      cVar6 = FUN_1800c95a0(uVar11);
      if (cVar6 == '\0') {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 == '\0') {
          return 0xe0000002;
        }
        uVar11 = FUN_18001db50();
        local_1a8 = 0x7a;
        pcVar16 = "[%s@%d] [Init]Initialize module result cache failed";
      }
      else {
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          uVar11 = FUN_18001db50();
          local_1a8 = 0x7e;
          FUN_180015b40(uVar11,2,"[%s@%d] [Init] ModuleGlobalVarCache","VM_M_Initialize");
        }
        uVar11 = FUN_18008ea30();
        cVar6 = FUN_1800c95a0(uVar11);
        if (cVar6 == '\0') {
          cVar6 = FUN_18001dbc0(4);
          if (cVar6 == '\0') {
            return 0xe0000002;
          }
          uVar11 = FUN_18001db50();
          local_1a8 = 0x81;
          pcVar16 = "[%s@%d] [Init]Initialize global module result cache failed";
        }
        else {
          cVar6 = FUN_18001dbc0(2);
          if (cVar6 != '\0') {
            uVar11 = FUN_18001db50();
            local_1a8 = 0x85;
            FUN_180015b40(uVar11,2,"[%s@%d] [Init] UserInputCache","VM_M_Initialize");
          }
          uVar11 = FUN_18008ea80();
          cVar6 = FUN_1800c95a0(uVar11);
          if (cVar6 == '\0') {
            cVar6 = FUN_18001dbc0(4);
            if (cVar6 == '\0') {
              return 0xe0000002;
            }
            uVar11 = FUN_18001db50();
            local_1a8 = 0x88;
            pcVar16 = "[%s@%d] [Init]Initialize module input cache failed";
          }
          else {
            cVar6 = FUN_18001dbc0(2);
            if (cVar6 != '\0') {
              uVar11 = FUN_18001db50();
              local_1a8 = 0x8c;
              FUN_180015b40(uVar11,2,"[%s@%d] [Init] ModuleLoader","VM_M_Initialize");
            }
            FUN_18008e770();
            cVar6 = FUN_18001dbc0(2);
            if (cVar6 != '\0') {
              uVar11 = FUN_18001db50();
              local_1a8 = 0x93;
              FUN_180015b40(uVar11,2,"[%s@%d] [Init] SubscribeMappingMgr","VM_M_Initialize");
            }
            FUN_18008eac0();
            cVar6 = FUN_18001dbc0(2);
            if (cVar6 != '\0') {
              uVar11 = FUN_18001db50();
              local_1a8 = 0x9a;
              FUN_180015b40(uVar11,2,"[%s@%d] [Init] ModuleStatusRecord","VM_M_Initialize");
            }
            FUN_18008eb40();
            cVar6 = FUN_18001dbc0(2);
            if (cVar6 != '\0') {
              uVar11 = FUN_18001db50();
              local_1a8 = 0xa1;
              FUN_180015b40(uVar11,2,"[%s@%d] [Init] MemPoolForProcess","VM_M_Initialize");
            }
            uVar11 = FUN_18008ed80();
            cVar6 = FUN_1800af8b0(uVar11);
            if (cVar6 == '\0') {
              cVar6 = FUN_18001dbc0(4);
              if (cVar6 == '\0') {
                return 0xe0000002;
              }
              uVar11 = FUN_18001db50();
              local_1a8 = 0xa4;
              pcVar16 = "[%s@%d] [Init]Initialize process memory pool failed";
            }
            else {
              cVar6 = FUN_18001dbc0(2);
              if (cVar6 != '\0') {
                uVar11 = FUN_18001db50();
                local_1a8 = 0xa8;
                FUN_180015b40(uVar11,2,"[%s@%d] [Init] FrameRuntimeInfo","VM_M_Initialize");
              }
              FUN_18008ee40();
              cVar6 = FUN_18001dbc0(2);
              if (cVar6 != '\0') {
                uVar11 = FUN_18001db50();
                local_1a8 = 0xaf;
                FUN_180015b40(uVar11,2,"[%s@%d] [Init] ProcedureLinkage","VM_M_Initialize");
              }
              FUN_18008eec0();
              cVar6 = FUN_18001dbc0(2);
              if (cVar6 != '\0') {
                uVar11 = FUN_18001db50();
                local_1a8 = 0xb6;
                FUN_180015b40(uVar11,2,"[%s@%d] [Init] ReentrantObjMgr","VM_M_Initialize");
              }
              FUN_18008ef00();
              cVar6 = FUN_18001dbc0(2);
              if (cVar6 != '\0') {
                uVar11 = FUN_18001db50();
                local_1a8 = 0xbd;
                FUN_180015b40(uVar11,2,"[%s@%d] [Init] DelayQueue","VM_M_Initialize");
              }
              uVar11 = FUN_18008f120();
              cVar6 = FUN_18007fde0(uVar11);
              if (cVar6 == '\0') {
                cVar6 = FUN_18001dbc0(4);
                if (cVar6 == '\0') {
                  return 0xe0000002;
                }
                uVar11 = FUN_18001db50();
                local_1a8 = 0xc0;
                pcVar16 = "[%s@%d] [Init]Initialize delay queue failed";
              }
              else {
                uVar11 = FUN_18008f160();
                if ((DAT_1802b2888 & 1) == 0) {
                  DAT_1802b2888 = DAT_1802b2888 | 1;
                  FUN_180108350();
                  atexit(thunk_FUN_180108610);
                }
                FUN_180113260(&DAT_1802b2890,uVar11);
                puVar15 = (undefined8 *)FUN_1800d3740(local_138);
                FUN_1800d3d60(*puVar15);
                if (local_130 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = local_130 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
                    (**(code **)*local_130)(local_130);
                    LOCK();
                    piVar2 = (int *)((longlong)local_130 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*local_130 + 8))(local_130);
                    }
                  }
                }
                cVar6 = FUN_18001dbc0(2);
                if (cVar6 != '\0') {
                  uVar11 = FUN_18001db50();
                  local_1a8 = 200;
                  FUN_180015b40(uVar11,2,"[%s@%d] [Init] Singleton","VM_M_Initialize");
                }
                FUN_18008e370();
                cVar6 = FUN_18001dbc0(2);
                if (cVar6 != '\0') {
                  uVar11 = FUN_18001db50();
                  local_1a8 = 0xcb;
                  FUN_180015b40(uVar11,2,"[%s@%d] [Init] GlobalVarRWLock","VM_M_Initialize");
                }
                iVar9 = FUN_1801e5520(&DAT_1802b2208,0);
                if (iVar9 == 0) {
                  cVar6 = FUN_18001dbc0(2);
                  if (cVar6 != '\0') {
                    uVar11 = FUN_18008f6e0(local_128);
                    pcVar16 = (char *)FUN_1800dabb0(local_88,uVar11,1);
                    if (0xf < *(ulonglong *)(pcVar16 + 0x18)) {
                      pcVar16 = *(char **)pcVar16;
                    }
                    cVar6 = *(char *)(param_1 + 0x402);
                    cVar3 = *(char *)(param_1 + 0x401);
                    cVar4 = *(char *)(param_1 + 0x400);
                    uVar11 = FUN_18001db50();
                    local_1a8 = 0xd3;
                    local_1a0 = pcVar16;
                    local_198 = (int)cVar4;
                    local_190 = (int)cVar3;
                    local_188 = (int)cVar6;
                    FUN_180015b40(uVar11,2,
                                  "[%s@%d] [Init]Module path: %s, char set=%d, version=%d, preload=%d"
                                  ,"VM_M_Initialize");
                    if (0xf < local_70) {
                      operator_delete(local_88[0]);
                    }
                  }
                  cVar6 = FUN_18001dbc0(2);
                  if (cVar6 != '\0') {
                    uVar11 = FUN_18001db50();
                    local_1a0 = (char *)CONCAT44(local_1a0._4_4_,DAT_1802a66bc);
                    local_1a8 = 0xd4;
                    FUN_180015b40(uVar11,2,"[%s@%d] [Init][End]Initialize finished, VmVersion=%d",
                                  "VM_M_Initialize");
                  }
                  return 0;
                }
                cVar6 = FUN_18001dbc0(4);
                if (cVar6 == '\0') {
                  return 0xe0000002;
                }
                uVar11 = FUN_18001db50();
                local_1a8 = 0xce;
                pcVar16 = "[%s@%d] [Init]Initialize global var rwlock failed";
              }
            }
          }
        }
      }
    }
  }
  FUN_180015b40(uVar11,4,pcVar16,"VM_M_Initialize");
  return 0xe0000002;
}

