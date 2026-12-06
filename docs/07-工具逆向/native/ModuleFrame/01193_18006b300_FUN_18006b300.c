
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18006b300(undefined8 param_1,undefined8 *param_2,undefined8 *param_3,undefined1 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  ulonglong uVar3;
  undefined1 *puVar4;
  longlong lVar5;
  longlong *plVar6;
  ulonglong uVar7;
  char cVar8;
  int iVar9;
  u_long uVar10;
  int iVar11;
  uint uVar12;
  void *pvVar13;
  void *pvVar14;
  undefined8 uVar15;
  undefined8 *puVar16;
  undefined1 *puVar17;
  undefined8 *puVar18;
  u_long *puVar19;
  undefined8 *puVar20;
  size_t _Size;
  ulonglong uVar21;
  int iVar22;
  undefined1 auStack_148 [32];
  undefined1 *local_128;
  undefined8 *local_120;
  undefined8 *local_118;
  undefined1 local_108;
  int local_104;
  u_long *local_100;
  longlong *plStack_f8;
  void *local_f0;
  longlong *plStack_e8;
  undefined8 *local_e0;
  undefined1 *local_d8;
  u_long *local_d0;
  longlong *local_c8;
  int local_c0;
  undefined8 *local_b8;
  u_long *local_b0;
  longlong *plStack_a8;
  longlong *local_a0;
  undefined8 *local_98;
  undefined8 local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  ulonglong local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  local_e0 = param_3;
  local_d8 = param_4;
  pvVar13 = operator_new(0x80000);
  local_f0 = (void *)0x0;
  plStack_e8 = (longlong *)0x0;
  FUN_180071f20(&local_f0,pvVar13,local_108);
  iVar22 = 0;
  local_104 = 0;
  local_100 = (u_long *)0x0;
  plStack_f8 = (longlong *)0x0;
  if ((DAT_1802b40c4 & 1) == 0) {
    DAT_1802b40c4 = DAT_1802b40c4 | 1;
    FUN_1800bd270();
    atexit((_func_5014 *)&LAB_1802033c0);
  }
  pvVar13 = local_f0;
  local_128 = param_4;
  iVar9 = FUN_1800bf5c0(&DAT_1802b40d0,local_f0,0x80000,&local_104);
  iVar11 = local_104;
  if ((iVar9 == 0) || (iVar9 == -0x1fffffee)) {
    _Size = (size_t)local_104;
    iVar22 = local_104;
    if (DAT_1802b22a0 == 1) {
      iVar22 = local_104 + 4;
    }
    pvVar14 = operator_new((longlong)iVar22);
    local_b0 = (u_long *)0x0;
    plStack_a8 = (longlong *)0x0;
    FUN_180071f20(&local_b0,pvVar14,local_108);
    puVar19 = local_b0;
    plStack_f8 = plStack_a8;
    local_100 = local_b0;
    if (DAT_1802b22a0 == 1) {
      uVar10 = htonl(iVar22 - 4);
      *puVar19 = uVar10;
      puVar19 = puVar19 + 1;
    }
    if (iVar9 != 0) {
      if (iVar9 == -0x1fffffee) {
        if ((DAT_1802b40c4 & 1) == 0) {
          DAT_1802b40c4 = DAT_1802b40c4 | 1;
          FUN_1800bd270();
          atexit((_func_5014 *)&LAB_1802033c0);
        }
        local_128 = local_d8;
        iVar9 = FUN_1800bf5c0(&DAT_1802b40d0,puVar19,iVar11,&local_104);
      }
      goto LAB_18006b4a6;
    }
    memcpy(puVar19,pvVar13,_Size);
  }
  else {
LAB_18006b4a6:
    if (iVar9 != 0) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        local_118 = (undefined8 *)FUN_18008f870(local_68,iVar9);
        if (0xf < (ulonglong)local_118[3]) {
          local_118 = (undefined8 *)*local_118;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        uVar15 = FUN_18001db50();
        local_128 = (undefined1 *)CONCAT44(local_128._4_4_,0x1e83);
        local_120 = param_2;
        FUN_180015b40(uVar15,4,"[%s@%d] %s Export module param binding data failed, error code=%s",
                      "CControlDelegate::SaveModuleParamBindingDataToMem");
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
      goto LAB_18006b8a6;
    }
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
  plVar6 = DAT_1802b2240;
  lVar5 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar5 == 0) {
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
  }
  else {
    iVar11 = *(int *)(lVar5 + 0x40);
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    if (iVar11 < 3) {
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
      local_120 = (undefined8 *)FUN_180006450(param_2);
      local_118 = (undefined8 *)CONCAT44(local_118._4_4_,iVar22);
      local_128 = (undefined1 *)CONCAT44(local_128._4_4_,0x1e7f);
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Module param binding data len=%d",
                    "CControlDelegate::SaveModuleParamBindingDataToMem");
    }
  }
  puVar20 = local_e0;
  local_b8 = local_e0 + 3;
  iVar11 = _Mtx_lock();
  if (iVar11 != 0) {
    std::_Throw_C_error(iVar11);
  }
  local_70 = 0xf;
  local_78 = 0;
  local_88 = 0;
  FUN_180006300(&local_88,"ModuleParamBinding",0x12);
  uVar7 = local_78;
  if (plStack_f8 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_f8 + 1) = (int)plStack_f8[1] + 1;
    UNLOCK();
  }
  local_a0 = puVar20 + 1;
  local_e0 = (undefined8 *)*local_a0;
  puVar4 = (undefined1 *)CONCAT71(uStack_87,local_88);
  cVar8 = *(char *)((longlong)local_e0[1] + 0x19);
  puVar20 = local_e0;
  puVar18 = (undefined8 *)local_e0[1];
  local_c0 = iVar22;
  local_c8 = plStack_f8;
  local_d0 = local_100;
  while (cVar8 == '\0') {
    puVar16 = puVar18 + 4;
    puVar17 = &local_88;
    if (0xf < local_70) {
      puVar17 = puVar4;
    }
    uVar3 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    uVar21 = uVar7;
    if (uVar3 < uVar7) {
      uVar21 = uVar3;
    }
    if (uVar21 == 0) {
      uVar12 = 0;
    }
    else {
      uVar12 = memcmp(puVar16,puVar17,uVar21);
    }
    if (uVar12 == 0) {
      if (uVar3 < uVar7) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar3 != uVar7);
      }
    }
    if ((int)uVar12 < 0) {
      puVar16 = (undefined8 *)puVar18[2];
      puVar18 = puVar20;
    }
    else {
      puVar16 = (undefined8 *)*puVar18;
    }
    puVar4 = (undefined1 *)CONCAT71(uStack_87,local_88);
    puVar20 = puVar18;
    puVar18 = puVar16;
    cVar8 = *(char *)((longlong)puVar16 + 0x19);
  }
  if (puVar20 == local_e0) {
LAB_18006b78e:
    local_d8 = &local_88;
    local_128 = (undefined1 *)FUN_180071f90(local_a0);
    FUN_180072000(local_a0,&local_98,puVar20,local_128 + 0x20);
    puVar20 = local_98;
  }
  else {
    puVar18 = puVar20 + 4;
    uVar3 = puVar20[6];
    if (0xf < (ulonglong)puVar20[7]) {
      puVar18 = (undefined8 *)*puVar18;
    }
    puVar17 = &local_88;
    if (0xf < local_70) {
      puVar17 = puVar4;
    }
    uVar21 = uVar3;
    if (uVar7 < uVar3) {
      uVar21 = uVar7;
    }
    if (uVar21 == 0) {
      uVar12 = 0;
    }
    else {
      uVar12 = memcmp(puVar17,puVar18,uVar21);
    }
    if (uVar12 == 0) {
      if (uVar7 < uVar3) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar7 != uVar3);
      }
    }
    if ((int)uVar12 < 0) goto LAB_18006b78e;
  }
  FUN_18001d870(puVar20 + 8,&local_d0);
  plVar6 = local_c8;
  *(int *)(puVar20 + 10) = local_c0;
  if (local_c8 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_c8 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_c8)(local_c8);
      LOCK();
      piVar2 = (int *)((longlong)plVar6 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_c8 + 8))();
      }
    }
  }
  if (0xf < local_70) {
    operator_delete((void *)CONCAT71(uStack_87,local_88));
  }
  iVar22 = _Mtx_unlock(local_b8);
  if (iVar22 != 0) {
    std::_Throw_C_error(iVar22);
  }
LAB_18006b8a6:
  plVar6 = plStack_f8;
  if (plStack_f8 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_f8 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_f8)(plStack_f8);
      LOCK();
      piVar2 = (int *)((longlong)plVar6 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_f8 + 8))();
      }
    }
  }
  plVar6 = plStack_e8;
  if (plStack_e8 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_e8 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_e8)(plStack_e8);
      LOCK();
      piVar2 = (int *)((longlong)plVar6 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_e8 + 8))();
      }
    }
  }
  return iVar9;
}

