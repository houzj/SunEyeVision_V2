
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18006b930(longlong *param_1,undefined8 param_2,undefined8 *param_3)

{
  int *piVar1;
  int iVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong *plVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong *plVar9;
  char cVar10;
  uint uVar11;
  int iVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined1 *puVar17;
  undefined8 *puVar18;
  ulonglong uVar19;
  undefined1 *puVar20;
  int iVar21;
  undefined8 **ppuVar22;
  undefined8 uVar23;
  undefined1 auStack_f8 [32];
  longlong local_d8;
  undefined8 local_d0;
  undefined8 *local_c8;
  undefined8 local_b8;
  undefined8 *local_a8;
  undefined8 local_a0;
  longlong *local_98;
  undefined8 *local_90;
  undefined8 *local_88;
  undefined8 *local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  ulonglong local_60;
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  local_b8 = param_2;
  local_98 = param_1;
  local_90 = param_3;
  FUN_180006300(&local_70,"ModuleParamBinding",0x12);
  uVar8 = local_58;
  uVar7 = local_60;
  puVar15 = (undefined8 *)param_3[1];
  puVar20 = (undefined1 *)CONCAT71(uStack_6f,local_70);
  cVar10 = *(char *)((longlong)puVar15[1] + 0x19);
  puVar4 = puVar15;
  puVar18 = (undefined8 *)puVar15[1];
  while (cVar10 == '\0') {
    puVar16 = puVar18 + 4;
    puVar17 = &local_70;
    if (0xf < uVar8) {
      puVar17 = puVar20;
    }
    uVar3 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    uVar19 = uVar7;
    if (uVar3 < uVar7) {
      uVar19 = uVar3;
    }
    if (uVar19 == 0) {
      uVar11 = 0;
    }
    else {
      uVar11 = memcmp(puVar16,puVar17,uVar19);
      puVar20 = (undefined1 *)CONCAT71(uStack_6f,local_70);
    }
    if (uVar11 == 0) {
      if (uVar3 < uVar7) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar3 != uVar7);
      }
    }
    if ((int)uVar11 < 0) {
      puVar16 = (undefined8 *)puVar18[2];
      puVar18 = puVar4;
    }
    else {
      puVar16 = (undefined8 *)*puVar18;
    }
    puVar4 = puVar18;
    puVar18 = puVar16;
    param_3 = local_90;
    cVar10 = *(char *)((longlong)puVar16 + 0x19);
  }
  if (puVar4 == puVar15) {
LAB_18006baa7:
    local_80 = puVar15;
    ppuVar22 = &local_80;
  }
  else {
    puVar18 = puVar4 + 4;
    uVar3 = puVar4[6];
    if (0xf < (ulonglong)puVar4[7]) {
      puVar18 = (undefined8 *)*puVar18;
    }
    puVar17 = &local_70;
    if (0xf < uVar8) {
      puVar17 = puVar20;
    }
    uVar19 = uVar3;
    if (uVar7 < uVar3) {
      uVar19 = uVar7;
    }
    if (uVar19 == 0) {
      uVar11 = 0;
    }
    else {
      uVar11 = memcmp(puVar17,puVar18,uVar19);
      puVar20 = (undefined1 *)CONCAT71(uStack_6f,local_70);
    }
    if (uVar11 == 0) {
      if (uVar7 < uVar3) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar7 != uVar3);
      }
    }
    if ((int)uVar11 < 0) goto LAB_18006baa7;
    local_90 = puVar4;
    ppuVar22 = &local_90;
  }
  puVar15 = *ppuVar22;
  if (0xf < uVar8) {
    operator_delete(puVar20);
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  if (puVar15 == (undefined8 *)param_3[1]) {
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
    plVar9 = DAT_1802b2240;
    lVar5 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    iVar21 = 0;
    if (lVar5 == 0) {
      uVar23 = local_b8;
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar9 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          uVar23 = local_b8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
            uVar23 = local_b8;
          }
        }
      }
    }
    else {
      iVar12 = *(int *)(lVar5 + 0x40);
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar9 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
      uVar23 = local_b8;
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
        uVar23 = local_b8;
        local_d0 = FUN_180006450(local_b8);
        local_d8 = CONCAT44(local_d8._4_4_,0x1eb1);
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Module param binding data is empty",
                      "CControlDelegate::LoadModuleParamBindingDataFromMem");
      }
    }
    goto LAB_18006c06a;
  }
  iVar21 = *(int *)(puVar15 + 10);
  if (iVar21 < 1) {
    cVar10 = FUN_18001dbc0(2);
    uVar23 = local_b8;
    if (cVar10 != '\0') {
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
      uVar23 = local_b8;
      local_d0 = FUN_180006450(local_b8);
      local_d8 = CONCAT44(local_d8._4_4_,0x1eac);
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Module param binding data len is 0",
                    "CControlDelegate::LoadModuleParamBindingDataFromMem");
    }
    goto LAB_18006c06a;
  }
  local_a8 = (undefined8 *)0x0;
  local_a0 = 0;
  local_a8 = (undefined8 *)FUN_180070510();
  puVar4 = (undefined8 *)local_98[0x7a];
  puVar18 = (undefined8 *)*puVar4;
  plVar9 = local_98;
  while (puVar18 != puVar4) {
    local_98 = puVar18 + 5;
    puVar16 = local_a8;
    if (*(char *)((longlong)local_a8[1] + 0x19) == '\0') {
      puVar13 = (undefined8 *)local_a8[1];
      do {
        if (*(int *)((longlong)puVar13 + 0x1c) < (int)*local_98) {
          puVar14 = (undefined8 *)puVar13[2];
        }
        else {
          puVar14 = (undefined8 *)*puVar13;
          puVar16 = puVar13;
        }
        puVar13 = puVar14;
      } while (*(char *)((longlong)puVar14 + 0x19) == '\0');
    }
    if ((puVar16 == local_a8) || ((int)*local_98 < *(int *)((longlong)puVar16 + 0x1c))) {
      local_d8 = FUN_1800728c0(&local_a8,local_98,&local_98);
      FUN_180072900(&local_a8,&local_88,puVar16,local_d8 + 0x1c);
      puVar16 = local_88;
      plVar9 = local_98;
    }
    local_98 = plVar9;
    *(undefined4 *)(puVar16 + 4) = *(undefined4 *)(puVar18 + 4);
    plVar9 = local_98;
    if (*(char *)((longlong)puVar18 + 0x19) == '\0') {
      puVar16 = (undefined8 *)puVar18[2];
      if (*(char *)((longlong)puVar16 + 0x19) == '\0') {
        cVar10 = *(char *)((longlong)*puVar16 + 0x19);
        puVar18 = puVar16;
        puVar16 = (undefined8 *)*puVar16;
        while (cVar10 == '\0') {
          cVar10 = *(char *)((longlong)*puVar16 + 0x19);
          puVar18 = puVar16;
          puVar16 = (undefined8 *)*puVar16;
        }
      }
      else {
        cVar10 = *(char *)((longlong)puVar18[1] + 0x19);
        puVar13 = (undefined8 *)puVar18[1];
        puVar16 = puVar18;
        while ((puVar18 = puVar13, cVar10 == '\0' && (puVar16 == (undefined8 *)puVar18[2]))) {
          cVar10 = *(char *)((longlong)puVar18[1] + 0x19);
          puVar13 = (undefined8 *)puVar18[1];
          puVar16 = puVar18;
        }
      }
    }
  }
  lVar5 = puVar15[8];
  local_98 = plVar9;
  if ((DAT_1802b40c4 & 1) == 0) {
    DAT_1802b40c4 = DAT_1802b40c4 | 1;
    FUN_1800bd270();
    atexit((_func_5014 *)&LAB_1802033c0);
  }
  if (lVar5 == 0) {
    iVar12 = -0x1fffffff;
LAB_18006bc3f:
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
    plVar9 = DAT_1802b2240;
    lVar5 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      uVar23 = local_b8;
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar9 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          uVar23 = local_b8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
            uVar23 = local_b8;
          }
        }
      }
    }
    else {
      iVar2 = *(int *)(lVar5 + 0x40);
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar9 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
      uVar23 = local_b8;
      if (iVar2 < 5) {
        puVar15 = (undefined8 *)FUN_18008f870(local_50,iVar12);
        if (0xf < (ulonglong)puVar15[3]) {
          puVar15 = (undefined8 *)*puVar15;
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
        uVar23 = local_b8;
        local_d0 = FUN_180006450(local_b8);
        local_d8 = CONCAT44(local_d8._4_4_,0x1ea7);
        local_c8 = puVar15;
        FUN_180015b40(&DAT_1802b2230,4,
                      "[%s@%d] %s Read module param binding data failed, error code=%s",
                      "CControlDelegate::LoadModuleParamBindingDataFromMem");
        if (0xf < local_38) {
          operator_delete(local_50[0]);
        }
      }
    }
  }
  else {
    iVar12 = FUN_1800bfb90(&DAT_1802b40d0,lVar5,*(undefined4 *)(puVar15 + 10),&local_a8);
    uVar23 = local_b8;
    if (iVar12 != 0) goto LAB_18006bc3f;
  }
  cVar10 = *(char *)((longlong)local_a8[1] + 0x19);
  plVar9 = (longlong *)local_a8[1];
  while (cVar10 == '\0') {
    FUN_18003c700(&local_a8,plVar9[2]);
    plVar6 = (longlong *)*plVar9;
    operator_delete(plVar9);
    plVar9 = plVar6;
    cVar10 = *(char *)((longlong)plVar6 + 0x19);
  }
  local_a8[1] = local_a8;
  *local_a8 = local_a8;
  local_a8[2] = local_a8;
  local_a0 = 0;
  operator_delete(local_a8);
  if (iVar12 != 0) {
    return iVar12;
  }
LAB_18006c06a:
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
  plVar9 = DAT_1802b2240;
  lVar5 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar5 == 0) {
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar6 = plVar9 + 1;
      lVar5 = *plVar6;
      *(int *)plVar6 = (int)*plVar6 + -1;
      UNLOCK();
      if ((int)lVar5 == 1) {
        (**(code **)*plVar9)(plVar9);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        iVar21 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar21 == 1) {
          (**(code **)(*plVar9 + 8))(plVar9);
        }
      }
    }
  }
  else {
    iVar12 = *(int *)(lVar5 + 0x40);
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar6 = plVar9 + 1;
      lVar5 = *plVar6;
      *(int *)plVar6 = (int)*plVar6 + -1;
      UNLOCK();
      if ((int)lVar5 == 1) {
        (**(code **)*plVar9)(plVar9);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        iVar2 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar2 == 1) {
          (**(code **)(*plVar9 + 8))(plVar9);
        }
      }
    }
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
      local_d0 = FUN_180006450(uVar23);
      local_c8 = (undefined8 *)CONCAT44(local_c8._4_4_,iVar21);
      local_d8 = CONCAT44(local_d8._4_4_,0x1eb6);
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Module param binding data len=%d",
                    "CControlDelegate::LoadModuleParamBindingDataFromMem");
    }
  }
  return 0;
}

