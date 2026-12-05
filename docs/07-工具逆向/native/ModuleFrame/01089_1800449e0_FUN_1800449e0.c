
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800449e0(longlong param_1,longlong *param_2,longlong *param_3,undefined8 *param_4)

{
  int *piVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined4 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  char cVar11;
  int iVar12;
  BOOL BVar13;
  undefined *puVar14;
  undefined8 **ppuVar15;
  longlong *plVar16;
  ulonglong uVar17;
  longlong *plVar18;
  undefined8 uVar19;
  undefined8 *puVar20;
  longlong *plVar21;
  char *pcVar22;
  undefined8 *puVar23;
  undefined1 auStack_9d8 [32];
  longlong *local_9b8;
  undefined8 *local_9b0;
  undefined4 local_9a8;
  undefined4 local_998;
  longlong *local_990;
  longlong *local_988;
  undefined8 *local_980;
  longlong *local_978;
  longlong local_970;
  longlong *local_968;
  longlong *local_960;
  longlong local_958;
  undefined8 *local_950;
  longlong *local_948;
  longlong local_940;
  longlong *local_938;
  longlong *local_930;
  longlong *local_928;
  undefined8 local_920;
  longlong local_918 [3];
  undefined8 local_900;
  undefined1 local_8f8 [8];
  undefined8 *local_8f0;
  undefined1 local_8e8 [8];
  undefined1 local_8e0 [32];
  undefined1 local_8c0 [8];
  undefined1 local_8b8 [40];
  longlong *local_890;
  undefined4 local_878;
  undefined1 local_874 [2076];
  ulonglong local_58;
  
  local_920 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_9d8;
  local_998 = -1;
  lVar2 = *param_3;
  local_980 = param_4;
  local_978 = param_2;
  local_960 = param_3;
  local_958 = param_1;
  local_930 = param_3;
  local_928 = param_2;
  local_8f0 = param_4;
  iVar12 = _Mtx_lock(lVar2);
  if (iVar12 != 0) {
    std::_Throw_C_error(iVar12);
  }
  plVar16 = (longlong *)*param_2;
  for (puVar3 = *(undefined8 **)*plVar16; puVar3 != (undefined8 *)*plVar16;
      puVar3 = (undefined8 *)*puVar3) {
    if (puVar3[4] == 0) {
      local_998 = *(int *)(puVar3 + 2);
      if (local_998 == -0x80000000) {
        iVar12 = _Mtx_unlock(lVar2);
        if (iVar12 != 0) {
          std::_Throw_C_error(iVar12);
        }
        plVar16 = (longlong *)param_2[1];
        if (plVar16 != (longlong *)0x0) {
          LOCK();
          plVar5 = plVar16 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plVar16)(plVar16);
            LOCK();
            piVar1 = (int *)((longlong)plVar16 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar16 + 8))(plVar16);
            }
          }
        }
        plVar16 = (longlong *)param_3[1];
        goto LAB_180045599;
      }
      break;
    }
  }
  uVar17 = (((((ulonglong)(byte)local_998 ^ 0xcbf29ce484222325) * 0x100000001b3 ^
             (ulonglong)local_998._1_1_) * 0x100000001b3 ^ (ulonglong)local_998._2_1_) *
            0x100000001b3 ^ (ulonglong)local_998._3_1_) * 0x100000001b3;
  uVar17 = plVar16[5] & (uVar17 ^ uVar17 >> 0x20);
  if ((ulonglong)plVar16[6] <= uVar17) {
    uVar17 = uVar17 + (-1 - ((ulonglong)plVar16[5] >> 1));
  }
  lVar4 = plVar16[2];
  local_968 = *(longlong **)(lVar4 + uVar17 * 0x10);
  plVar5 = (longlong *)*plVar16;
  plVar6 = *(longlong **)(lVar4 + uVar17 * 0x10);
  lVar4 = lVar4 + uVar17 * 0x10;
  while( true ) {
    local_938 = plVar5;
    if (plVar6 != plVar5) {
      local_938 = (longlong *)**(undefined8 **)(lVar4 + 8);
    }
    if (local_968 == local_938) goto LAB_180044bc1;
    plVar21 = local_968;
    if ((int)local_968[2] == local_998) break;
    local_968 = (longlong *)*local_968;
  }
  while( true ) {
    local_948 = plVar5;
    if (plVar6 != plVar5) {
      local_948 = (longlong *)**(undefined8 **)(lVar4 + 8);
    }
    if ((plVar21 == local_948) || (local_998 != (int)plVar21[2])) break;
    plVar21 = (longlong *)*plVar21;
  }
  if (local_968 == plVar21) {
LAB_180044bc1:
    plVar21 = plVar5;
    local_968 = plVar5;
  }
  plVar6 = local_968;
  if ((local_968 == (longlong *)*plVar5) && (plVar21 == plVar5)) {
    FUN_180070380(plVar16);
    local_970 = *plVar16;
    plVar16[3] = plVar16[2];
    local_9b8 = &local_970;
    FUN_1800705b0(plVar16 + 2,local_8f8,plVar16[2],0x10);
    plVar16[5] = 7;
    plVar16[6] = 8;
  }
  else {
    while (plVar6 != plVar21) {
      plVar5 = (longlong *)*plVar6;
      uVar17 = (((((ulonglong)*(byte *)(plVar6 + 2) ^ 0xcbf29ce484222325) * 0x100000001b3 ^
                 (ulonglong)*(byte *)((longlong)plVar6 + 0x11)) * 0x100000001b3 ^
                (ulonglong)*(byte *)((longlong)plVar6 + 0x12)) * 0x100000001b3 ^
               (ulonglong)*(byte *)((longlong)plVar6 + 0x13)) * 0x100000001b3;
      uVar17 = (uVar17 ^ uVar17 >> 0x20) & plVar16[5];
      if ((ulonglong)plVar16[6] <= uVar17) {
        uVar17 = uVar17 + (-1 - ((ulonglong)plVar16[5] >> 1));
      }
      plVar18 = (longlong *)(plVar16[2] + uVar17 * 0x10);
      if ((longlong *)plVar18[1] == plVar6) {
        if ((longlong *)*plVar18 == plVar6) {
          *plVar18 = *plVar16;
          *(longlong *)(uVar17 * 0x10 + 8 + plVar16[2]) = *plVar16;
        }
        else {
          plVar18[1] = plVar6[1];
        }
      }
      else if ((longlong *)*plVar18 == plVar6) {
        *plVar18 = *plVar6;
      }
      *(longlong *)plVar6[1] = *plVar6;
      *(longlong *)(*plVar6 + 8) = plVar6[1];
      plVar16[1] = plVar16[1] + -1;
      FUN_18006f0c0(plVar6 + 3,local_8e8,*(undefined8 *)plVar6[3],(undefined8 *)plVar6[3]);
      operator_delete((void *)plVar6[3]);
      operator_delete(plVar6);
      plVar6 = plVar5;
      param_4 = local_980;
    }
  }
  iVar12 = _Mtx_unlock(lVar2);
  if (iVar12 != 0) {
    std::_Throw_C_error(iVar12);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  iVar12 = local_998;
  FUN_18010ab20(&DAT_1802b2890,&local_990,local_998);
  plVar16 = local_990;
  if (local_990 == (longlong *)0x0) {
    cVar11 = FUN_18001dbc0(4);
    if (cVar11 == '\0') goto LAB_1800451d6;
    puVar14 = (undefined *)FUN_18001db50();
    local_9b0 = (undefined8 *)CONCAT44(local_9b0._4_4_,iVar12);
    local_9b8 = (longlong *)CONCAT44(local_9b8._4_4_,0x4e6);
    pcVar22 = "[%s@%d] Try to run module self, but did not find the module, moduleId=%d";
LAB_1800451c4:
    uVar19 = 4;
  }
  else {
    if ((int)local_990[6] != 3) {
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
      plVar16 = DAT_1802b2240;
      lVar2 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar2 == 0) goto LAB_1800450eb;
      iVar12 = *(int *)(lVar2 + 0x40);
      if (plVar16 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar16 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar16)(plVar16);
          LOCK();
          piVar1 = (int *)((longlong)plVar16 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar16 + 8))(plVar16);
          }
        }
      }
      if (4 < iVar12) goto LAB_1800451d6;
      lVar2 = local_990[6];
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
      local_9b0 = (undefined8 *)CONCAT44(local_9b0._4_4_,(int)lVar2);
      local_9b8 = (longlong *)CONCAT44(local_9b8._4_4_,0x4f3);
      pcVar22 = "[%s@%d] Unsupported node type %d to run";
      puVar14 = &DAT_1802b2230;
      goto LAB_1800451c4;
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
    plVar5 = DAT_1802b2240;
    lVar2 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
      plVar16 = local_990;
    }
    if (lVar2 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar5 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        plVar16 = local_990;
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar1 = (int *)((longlong)plVar5 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar16 = local_990;
          if (*piVar1 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
            plVar16 = local_990;
          }
        }
      }
    }
    else {
      iVar12 = *(int *)(lVar2 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar16 = plVar5 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar1 = (int *)((longlong)plVar5 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      plVar16 = local_990;
      if (iVar12 < 3) {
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
        local_9b0 = (undefined8 *)CONCAT44(local_9b0._4_4_,local_998);
        local_9b8 = (longlong *)CONCAT44(local_9b8._4_4_,0x4ec);
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Start RunModuleSelf ModuleID[%d]",
                      "CControlDelegate::BatchRunNodesSelfByOrder");
        plVar16 = local_990;
      }
    }
    if ((DAT_1802b40c0 & 1) == 0) {
      DAT_1802b40c0 = DAT_1802b40c0 | 1;
      atexit((_func_5014 *)&DAT_1802033b0);
    }
    FUN_1800b9c50();
    (**(code **)(*plVar16 + 8))(plVar16);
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
    plVar16 = DAT_1802b2240;
    lVar2 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar2 == 0) {
LAB_1800450eb:
      if (plVar16 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar16 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar16)(plVar16);
          LOCK();
          piVar1 = (int *)((longlong)plVar16 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar16 + 8))(plVar16);
          }
        }
      }
      goto LAB_1800451d6;
    }
    iVar12 = *(int *)(lVar2 + 0x40);
    if (plVar16 != (longlong *)0x0) {
      LOCK();
      plVar5 = plVar16 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
        (**(code **)*plVar16)(plVar16);
        LOCK();
        piVar1 = (int *)((longlong)plVar16 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar16 + 8))(plVar16);
        }
      }
    }
    if (2 < iVar12) goto LAB_1800451d6;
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
    local_9b0 = (undefined8 *)CONCAT44(local_9b0._4_4_,local_998);
    local_9b8 = (longlong *)CONCAT44(local_9b8._4_4_,0x4ef);
    pcVar22 = "[%s@%d] End RunModuleSelf ModuleID[%d]";
    uVar19 = 2;
    puVar14 = &DAT_1802b2230;
  }
  FUN_180015b40(puVar14,uVar19,pcVar22,"CControlDelegate::BatchRunNodesSelfByOrder");
LAB_1800451d6:
  plVar16 = local_988;
  if (local_988 != (longlong *)0x0) {
    LOCK();
    plVar5 = local_988 + 1;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)*plVar5 == 0) {
      (**(code **)*local_988)(local_988);
      LOCK();
      piVar1 = (int *)((longlong)plVar16 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_988 + 8))();
      }
    }
  }
  plVar5 = local_960;
  plVar16 = (longlong *)*local_960;
  local_968 = plVar16;
  iVar12 = _Mtx_lock(plVar16);
  if (iVar12 != 0) {
    std::_Throw_C_error(iVar12);
  }
  *(int *)*param_4 = *(int *)*param_4 + -1;
  cVar11 = FUN_18001dbc0(2);
  if (cVar11 != '\0') {
    puVar7 = (undefined4 *)*param_4;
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
    local_9a8 = *puVar7;
    local_9b0 = (undefined8 *)CONCAT44(local_9b0._4_4_,local_998);
    local_9b8 = (longlong *)CONCAT44(local_9b8._4_4_,0x4fb);
    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] ModuleID[%d] finished, nUnFinishedNum = [%d]",
                  "CControlDelegate::BatchRunNodesSelfByOrder");
  }
  plVar6 = local_978;
  puVar3 = *(undefined8 **)*local_978;
  for (puVar8 = (undefined8 *)*puVar3; puVar8 != puVar3; puVar8 = (undefined8 *)*puVar8) {
    puVar9 = (undefined8 *)puVar8[3];
    cVar11 = *(char *)((longlong)puVar9[1] + 0x19);
    puVar10 = puVar9;
    puVar23 = (undefined8 *)puVar9[1];
    while (cVar11 == '\0') {
      if (*(int *)((longlong)puVar23 + 0x1c) < local_998) {
        puVar20 = (undefined8 *)puVar23[2];
        puVar23 = puVar10;
      }
      else {
        puVar20 = (undefined8 *)*puVar23;
      }
      puVar10 = puVar23;
      puVar23 = puVar20;
      cVar11 = *(char *)((longlong)puVar20 + 0x19);
    }
    if ((puVar10 == puVar9) || (local_998 < *(int *)((longlong)puVar10 + 0x1c))) {
      local_950 = puVar9;
      ppuVar15 = &local_950;
    }
    else {
      local_980 = puVar10;
      ppuVar15 = &local_980;
    }
    if ((*ppuVar15 != puVar9) && (FUN_18006ded0(puVar8 + 3), puVar8[4] == 0)) {
      local_978 = (longlong *)local_8e0;
      local_940 = local_958;
      local_9b8 = plVar5;
      local_9b0 = param_4;
      uVar19 = FUN_180070a70(local_8c0);
      plVar16 = (longlong *)FUN_180070b40(local_8e0,uVar19);
      local_960 = plVar16;
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      local_978 = local_918;
      local_900 = 0;
      FUN_1800f3f70(local_918,plVar16);
      FUN_1800fbd60(&DAT_1802b3a10);
      if ((longlong *)plVar16[3] != (longlong *)0x0) {
        (**(code **)(*(longlong *)plVar16[3] + 0x20))();
        plVar16[3] = 0;
      }
      if ((longlong *)plVar16[3] != (longlong *)0x0) {
        (**(code **)(*(longlong *)plVar16[3] + 0x20))();
        plVar16[3] = 0;
      }
      plVar16 = local_890;
      if (local_890 != (longlong *)0x0) {
        LOCK();
        plVar21 = local_890 + 1;
        *(int *)plVar21 = (int)*plVar21 + -1;
        UNLOCK();
        if ((int)*plVar21 == 0) {
          (**(code **)*local_890)(local_890);
          LOCK();
          piVar1 = (int *)((longlong)plVar16 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar16 + 8))(plVar16);
          }
        }
      }
      FUN_180044970(local_8b8);
    }
    plVar16 = local_968;
  }
  if ((*(longlong *)(*plVar6 + 8) == 0) && (*(int *)*param_4 < 1)) {
    if ((*(int *)*param_4 != 0) && (cVar11 = FUN_18001dbc0(4), cVar11 != '\0')) {
      puVar7 = (undefined4 *)*param_4;
      uVar19 = FUN_18001db50();
      local_9b0 = (undefined8 *)CONCAT44(local_9b0._4_4_,*puVar7);
      local_9b8 = (longlong *)CONCAT44(local_9b8._4_4_,0x511);
      FUN_180015b40(uVar19,4,"[%s@%d] Excuted num is not equal input num, diff = %d",
                    "CControlDelegate::BatchRunNodesSelfByOrder");
    }
    local_878 = 0;
    memset(local_874,0,0x810);
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(0x10,&local_878,DAT_1802b2180);
    }
    *(undefined1 *)(local_958 + 0x23) = 0;
    BVar13 = SetEvent(*(HANDLE *)(local_958 + 0x558));
    if (BVar13 == 0) {
      GetLastError();
    }
    cVar11 = FUN_18001dbc0(2);
    if (cVar11 != '\0') {
      uVar19 = FUN_18001db50();
      local_9b8 = (longlong *)CONCAT44(local_9b8._4_4_,0x51b);
      FUN_180015b40(uVar19,2,"[%s@%d] BatchRunModuleSelf Finish",
                    "CControlDelegate::BatchRunNodesSelfByOrder");
    }
  }
  iVar12 = _Mtx_unlock(plVar16);
  if (iVar12 != 0) {
    std::_Throw_C_error(iVar12);
  }
  plVar16 = (longlong *)plVar6[1];
  if (plVar16 != (longlong *)0x0) {
    LOCK();
    plVar6 = plVar16 + 1;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)*plVar6 == 0) {
      (**(code **)*plVar16)(plVar16);
      LOCK();
      piVar1 = (int *)((longlong)plVar16 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar16 + 8))(plVar16);
      }
    }
  }
  plVar16 = (longlong *)plVar5[1];
LAB_180045599:
  if (plVar16 != (longlong *)0x0) {
    LOCK();
    plVar5 = plVar16 + 1;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)*plVar5 == 0) {
      (**(code **)*plVar16)(plVar16);
      LOCK();
      piVar1 = (int *)((longlong)plVar16 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar16 + 8))(plVar16);
      }
    }
  }
  plVar16 = (longlong *)param_4[1];
  if (plVar16 != (longlong *)0x0) {
    LOCK();
    plVar5 = plVar16 + 1;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)*plVar5 == 0) {
      (**(code **)*plVar16)(plVar16);
      LOCK();
      piVar1 = (int *)((longlong)plVar16 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar16 + 8))(plVar16);
      }
    }
  }
  return 0;
}

