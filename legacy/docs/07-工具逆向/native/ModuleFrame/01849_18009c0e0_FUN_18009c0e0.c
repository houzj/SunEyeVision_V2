
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_18009c0e0(longlong param_1,int param_2,int param_3,int param_4,void *param_5,
                       undefined4 *param_6,undefined4 *param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  bool bVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 **ppuVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  ulonglong uVar15;
  longlong *plVar16;
  ulonglong uVar17;
  ulonglong uVar18;
  uint uVar19;
  longlong *plVar20;
  undefined8 *puVar21;
  int iVar22;
  undefined4 uVar23;
  int iVar24;
  longlong *plVar25;
  char *_DstBuf;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_168 [32];
  longlong local_148;
  int local_140;
  char *local_138;
  undefined8 *local_130;
  undefined8 *local_128;
  int local_118 [2];
  uint local_110;
  int local_10c;
  uint local_108;
  uint local_104;
  char *local_100;
  int local_f8;
  ulonglong local_f0;
  int *local_e8;
  undefined4 *local_e0;
  undefined4 *local_d8;
  undefined8 *local_d0;
  longlong local_c8;
  longlong *local_c0;
  undefined8 *local_b8;
  undefined8 *local_b0;
  void *local_a8;
  undefined8 local_a0;
  longlong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_a0 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  local_a8 = param_5;
  local_e0 = param_6;
  local_d8 = param_7;
  if (((param_5 == (void *)0x0) || (param_6 == (undefined4 *)0x0)) || (param_7 == (undefined4 *)0x0)
     ) {
    uVar12 = 0xe0000001;
  }
  else {
    local_118[0] = param_2;
    local_10c = param_3;
    local_f8 = param_4;
    local_c8 = param_1;
    local_98 = param_1;
    iVar7 = _Mtx_lock(param_1);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
    uVar15 = 0;
    uVar23 = 0;
    uVar17 = 0;
    local_110 = 0;
    memset(param_5,0,(longlong)param_4 * 0x358);
    puVar10 = *(undefined8 **)(param_1 + 8);
    cVar6 = *(char *)((longlong)puVar10[1] + 0x19);
    puVar11 = puVar10;
    puVar21 = (undefined8 *)puVar10[1];
    while (cVar6 == '\0') {
      if (*(int *)(puVar21 + 4) < local_118[0]) {
        puVar14 = (undefined8 *)puVar21[2];
        puVar21 = puVar11;
      }
      else {
        puVar14 = (undefined8 *)*puVar21;
      }
      puVar11 = puVar21;
      puVar21 = puVar14;
      cVar6 = *(char *)((longlong)puVar14 + 0x19);
    }
    if ((puVar11 == puVar10) || (local_118[0] < *(int *)(puVar11 + 4))) {
      local_b0 = puVar10;
      ppuVar8 = &local_b0;
    }
    else {
      local_d0 = puVar11;
      ppuVar8 = &local_d0;
    }
    uVar18 = uVar17;
    uVar12 = uVar15;
    if (*ppuVar8 == puVar10) {
      cVar6 = FUN_18001dbc0(2);
      uVar18 = uVar15;
      if (cVar6 != '\0') {
        uVar9 = FUN_18001db50();
        local_140 = local_118[0];
        local_148 = CONCAT44(local_148._4_4_,0xad);
        FUN_180015b40(uVar9,2,"[%s@%d] None binding record found for module %d",
                      "CGlobalVarBindingMgr::GetGlobalVarBindingList");
        uVar18 = uVar17;
      }
    }
    else {
      cVar6 = *(char *)((longlong)puVar10[1] + 0x19);
      puVar11 = puVar10;
      puVar14 = (undefined8 *)puVar10[1];
      while (cVar6 == '\0') {
        if (*(int *)(puVar14 + 4) < local_118[0]) {
          puVar13 = (undefined8 *)puVar14[2];
          puVar14 = puVar11;
        }
        else {
          puVar13 = (undefined8 *)*puVar14;
        }
        puVar11 = puVar14;
        puVar14 = puVar13;
        cVar6 = *(char *)((longlong)puVar13 + 0x19);
      }
      if ((puVar11 == puVar10) || (local_118[0] < *(int *)(puVar11 + 4))) {
        local_e8 = local_118;
        local_148 = FUN_18007eaf0(param_1 + 8,puVar21,&local_e8);
        FUN_18007eb70(param_1 + 8,&local_b8,puVar11,local_148 + 0x20);
        puVar11 = local_b8;
      }
      if (puVar11[6] == 0) {
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          uVar9 = FUN_18001db50();
          local_140 = local_118[0];
          local_148 = CONCAT44(local_148._4_4_,0xb4);
          FUN_180015b40(uVar9,2,"[%s@%d] Binding list is empty for module %d",
                        "CGlobalVarBindingMgr::GetGlobalVarBindingList");
          uVar12 = 0;
        }
      }
      else {
        local_104 = 0;
        plVar25 = (longlong *)puVar11[5];
        plVar16 = (longlong *)*plVar25;
        plVar3 = plVar16;
        uVar17 = uVar15;
        uVar19 = local_104;
        while (plVar3 != plVar25) {
          uVar19 = (int)uVar17 + *(int *)(plVar3[9] + 8);
          uVar17 = (ulonglong)uVar19;
          if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
            plVar20 = (longlong *)plVar3[2];
            if (*(char *)((longlong)plVar20 + 0x19) == '\0') {
              cVar6 = *(char *)(*plVar20 + 0x19);
              plVar3 = plVar20;
              plVar20 = (longlong *)*plVar20;
              while (cVar6 == '\0') {
                cVar6 = *(char *)(*plVar20 + 0x19);
                plVar3 = plVar20;
                plVar20 = (longlong *)*plVar20;
              }
            }
            else {
              cVar6 = *(char *)(plVar3[1] + 0x19);
              plVar1 = (longlong *)plVar3[1];
              plVar20 = plVar3;
              while ((plVar3 = plVar1, cVar6 == '\0' && (plVar20 == (longlong *)plVar3[2]))) {
                cVar6 = *(char *)(plVar3[1] + 0x19);
                plVar1 = (longlong *)plVar3[1];
                plVar20 = plVar3;
              }
            }
          }
        }
        local_104 = uVar19;
        local_c0 = plVar25;
        if (local_10c < (int)uVar19) {
          local_108 = 0;
          local_100 = (char *)((ulonglong)local_100 & 0xffffffff00000000);
          uVar23 = 0;
          if (plVar16 != plVar25) {
            local_f0 = 0;
            uVar17 = uVar15;
            uVar18 = uVar15;
            iVar7 = local_10c;
            iVar22 = local_118[0];
            do {
              plVar3 = *(longlong **)plVar16[9];
              plVar20 = (longlong *)*plVar3;
              if (plVar20 != plVar3) {
                _DstBuf = (char *)((longlong)param_5 + uVar17 * 0x358 + 8);
                iVar24 = (int)local_100;
                do {
                  if ((int)uVar15 < iVar7) {
                    local_108 = (int)uVar15 + 1;
                  }
                  else {
                    if (local_f8 <= (int)uVar18) break;
                    *(int *)(_DstBuf + -8) = iVar22;
                    *(int *)(_DstBuf + -4) = (int)plVar16[8];
                    sprintf_s(_DstBuf,0x80,"%s");
                    FUN_18007d820(extraout_XMM0_Da,plVar20[2],_DstBuf + 0x80);
                    iVar24 = iVar24 + 1;
                    local_f0 = local_f0 + 1;
                    local_100 = _DstBuf + 0x358;
                    local_110 = local_110 + 1;
                    if ((DAT_1802b2218 & 1) == 0) {
                      DAT_1802b2218 = DAT_1802b2218 | 1;
                      _DAT_1802b2230 = 1;
                      DAT_1802b2238 = 0;
                      DAT_1802b2240 = (longlong *)0x0;
                      uRam00000001802b2248 = 0;
                      DAT_1802b2250 = 0;
                      uRam00000001802b2258 = 0;
                      DAT_1802b2260 = 0;
                      uRam00000001802b2268 = 0;
                      _DAT_1802b2270 = 0;
                      atexit(thunk_FUN_18001da80);
                    }
                    plVar25 = DAT_1802b2240;
                    lVar5 = DAT_1802b2238;
                    if (DAT_1802b2240 != (longlong *)0x0) {
                      LOCK();
                      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                      UNLOCK();
                    }
                    if (lVar5 == 0) {
                      if (plVar25 != (longlong *)0x0) {
                        LOCK();
                        plVar1 = plVar25 + 1;
                        *(int *)plVar1 = (int)*plVar1 + -1;
                        UNLOCK();
                        if ((int)*plVar1 == 0) {
                          (**(code **)*plVar25)(plVar25);
                          LOCK();
                          piVar2 = (int *)((longlong)plVar25 + 0xc);
                          *piVar2 = *piVar2 + -1;
                          UNLOCK();
                          if (*piVar2 == 0) {
                            (**(code **)(*plVar25 + 8))(plVar25);
                          }
                        }
                      }
                      bVar4 = false;
                    }
                    else {
                      bVar4 = *(int *)(lVar5 + 0x40) < 3;
                      if (plVar25 != (longlong *)0x0) {
                        LOCK();
                        plVar1 = plVar25 + 1;
                        *(int *)plVar1 = (int)*plVar1 + -1;
                        UNLOCK();
                        if ((int)*plVar1 == 0) {
                          (**(code **)*plVar25)(plVar25);
                          LOCK();
                          piVar2 = (int *)((longlong)plVar25 + 0xc);
                          *piVar2 = *piVar2 + -1;
                          UNLOCK();
                          if (*piVar2 == 0) {
                            (**(code **)(*plVar25 + 8))(plVar25);
                          }
                        }
                      }
                    }
                    if (bVar4) {
                      puVar10 = (undefined8 *)FUN_180107500(local_70,_DstBuf + 0x80);
                      puVar11 = (undefined8 *)FUN_180107710(&local_90,(int)plVar16[8]);
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      if (0xf < (ulonglong)puVar11[3]) {
                        puVar11 = (undefined8 *)*puVar11;
                      }
                      if ((DAT_1802b2218 & 1) == 0) {
                        DAT_1802b2218 = DAT_1802b2218 | 1;
                        _DAT_1802b2230 = 1;
                        DAT_1802b2238 = 0;
                        DAT_1802b2240 = (longlong *)0x0;
                        uRam00000001802b2248 = 0;
                        DAT_1802b2250 = 0;
                        uRam00000001802b2258 = 0;
                        DAT_1802b2260 = 0;
                        uRam00000001802b2268 = 0;
                        _DAT_1802b2270 = 0;
                        atexit(thunk_FUN_18001da80);
                      }
                      local_148 = CONCAT44(local_148._4_4_,0xe1);
                      local_140 = iVar24;
                      local_138 = _DstBuf;
                      local_130 = puVar11;
                      local_128 = puVar10;
                      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [%d] var name=%s, type=%s,\n%s",
                                    "CGlobalVarBindingMgr::GetGlobalVarBindingList");
                      if (0xf < local_78) {
                        operator_delete((void *)CONCAT71(uStack_8f,local_90));
                      }
                      local_78 = 0xf;
                      local_80 = 0;
                      local_90 = 0;
                      if (0xf < local_58) {
                        operator_delete(local_70[0]);
                      }
                    }
                    uVar18 = (ulonglong)local_110;
                    _DstBuf = local_100;
                    iVar7 = local_10c;
                    iVar22 = local_118[0];
                  }
                  uVar15 = (ulonglong)local_108;
                  plVar20 = (longlong *)*plVar20;
                } while (plVar20 != plVar3);
                local_100 = (char *)CONCAT44(local_100._4_4_,iVar24);
                uVar17 = local_f0;
                plVar25 = local_c0;
                param_5 = local_a8;
              }
              uVar12 = 0;
              uVar23 = (undefined4)uVar18;
              if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
                plVar3 = (longlong *)plVar16[2];
                if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
                  cVar6 = *(char *)(*plVar3 + 0x19);
                  plVar16 = plVar3;
                  plVar3 = (longlong *)*plVar3;
                  while (cVar6 == '\0') {
                    cVar6 = *(char *)(*plVar3 + 0x19);
                    plVar16 = plVar3;
                    plVar3 = (longlong *)*plVar3;
                  }
                }
                else {
                  cVar6 = *(char *)(plVar16[1] + 0x19);
                  plVar20 = (longlong *)plVar16[1];
                  plVar3 = plVar16;
                  while ((plVar16 = plVar20, cVar6 == '\0' && (plVar3 == (longlong *)plVar16[2]))) {
                    cVar6 = *(char *)(plVar16[1] + 0x19);
                    plVar20 = (longlong *)plVar16[1];
                    plVar3 = plVar16;
                  }
                }
              }
            } while (plVar16 != plVar25);
          }
        }
        else {
          cVar6 = FUN_18001dbc0(4);
          if (cVar6 != '\0') {
            uVar9 = FUN_18001db50();
            local_138 = (char *)CONCAT44(local_138._4_4_,uVar19);
            local_140 = local_10c;
            local_148 = CONCAT44(local_148._4_4_,0xc0);
            FUN_180015b40(uVar9,4,
                          "[%s@%d] Request start index out of range, start index=%d, totalNum=%d",
                          "CGlobalVarBindingMgr::GetGlobalVarBindingList");
          }
          uVar12 = 0xe0000014;
          uVar23 = 0;
        }
        uVar18 = (ulonglong)local_104;
      }
    }
    *local_e0 = uVar23;
    *local_d8 = (int)uVar18;
    iVar7 = _Mtx_unlock(local_c8);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
  }
  return uVar12;
}

