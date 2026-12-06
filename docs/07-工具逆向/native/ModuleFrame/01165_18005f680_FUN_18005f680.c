
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18005f680(undefined8 param_1,undefined8 *param_2,longlong param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  ulonglong uVar5;
  longlong lVar6;
  ulonglong uVar7;
  char cVar8;
  u_long uVar9;
  uint uVar10;
  uint uVar11;
  void *pvVar12;
  undefined8 uVar13;
  undefined8 *_Buf1;
  undefined1 *puVar14;
  undefined8 *puVar15;
  int iVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  u_long *puVar19;
  ulonglong uVar20;
  int iVar21;
  undefined1 auStack_128 [32];
  longlong local_108;
  undefined8 *local_100;
  undefined8 *local_f8;
  undefined4 local_e8;
  undefined1 local_e4;
  int local_e0;
  int local_dc;
  u_long *local_d8;
  longlong *plStack_d0;
  longlong local_c8;
  u_long *local_c0;
  longlong *plStack_b8;
  u_long *local_b0;
  longlong *local_a8;
  int local_a0;
  longlong local_98;
  undefined1 *local_90;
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
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  uVar11 = 0;
  local_e0 = 0;
  local_c8 = param_3;
  local_88 = param_2;
  if ((DAT_1802b3df8 & 1) == 0) {
    DAT_1802b3df8 = DAT_1802b3df8 | 1;
    FUN_1800eca40();
    atexit(FUN_180203140);
  }
  if (DAT_1802a66bc < 5) {
    iVar16 = 0x8f10;
  }
  else {
    iVar16 = 0x10;
    puVar15 = (undefined8 *)*DAT_1802b3e18;
    while (puVar15 != DAT_1802b3e18) {
      iVar16 = iVar16 + 0x468;
      if (*(char *)((longlong)puVar15 + 0x19) == '\0') {
        puVar18 = (undefined8 *)puVar15[2];
        if (*(char *)((longlong)puVar18 + 0x19) == '\0') {
          cVar8 = *(char *)((longlong)*puVar18 + 0x19);
          puVar15 = puVar18;
          puVar18 = (undefined8 *)*puVar18;
          while (cVar8 == '\0') {
            cVar8 = *(char *)((longlong)*puVar18 + 0x19);
            puVar15 = puVar18;
            puVar18 = (undefined8 *)*puVar18;
          }
        }
        else {
          cVar8 = *(char *)((longlong)puVar15[1] + 0x19);
          puVar17 = (undefined8 *)puVar15[1];
          puVar18 = puVar15;
          while ((puVar15 = puVar17, cVar8 == '\0' && (puVar18 == (undefined8 *)puVar15[2]))) {
            cVar8 = *(char *)((longlong)puVar15[1] + 0x19);
            puVar17 = (undefined8 *)puVar15[1];
            puVar18 = puVar15;
          }
        }
      }
    }
  }
  local_d8 = (u_long *)0x0;
  plStack_d0 = (longlong *)0x0;
  iVar21 = iVar16;
  if (iVar16 < 1) {
    local_dc = iVar16;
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
    plVar1 = DAT_1802b2240;
    lVar6 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar6 == 0) {
      if (plVar1 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar1 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plVar1)(plVar1);
          LOCK();
          piVar2 = (int *)((longlong)plVar1 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar1 + 8))(plVar1);
          }
        }
      }
    }
    else {
      iVar16 = *(int *)(lVar6 + 0x40);
      if (plVar1 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar1 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plVar1)(plVar1);
          LOCK();
          piVar2 = (int *)((longlong)plVar1 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar1 + 8))(plVar1);
          }
        }
      }
      if (iVar16 < 3) {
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
        local_100 = (undefined8 *)FUN_180006450(param_2);
        local_108 = CONCAT44(local_108._4_4_,0x1734);
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Runing policy data is empty",
                      "CControlDelegate::SaveRunningPolicyToMem");
      }
    }
  }
  else {
    if (DAT_1802b22a0 == 1) {
      iVar21 = iVar16 + 4;
    }
    local_dc = iVar21;
    pvVar12 = operator_new((longlong)iVar21);
    local_c0 = (u_long *)0x0;
    plStack_b8 = (longlong *)0x0;
    FUN_180071f20(&local_c0,pvVar12,local_e4);
    plVar1 = plStack_b8;
    puVar19 = local_c0;
    plStack_d0 = plStack_b8;
    local_d8 = local_c0;
    memset(local_c0,0,(longlong)iVar21);
    if (DAT_1802b22a0 == 1) {
      uVar9 = htonl(iVar21 - 4);
      *puVar19 = uVar9;
      puVar19 = puVar19 + 1;
    }
    local_e8 = 0;
    if ((DAT_1802b3df8 & 1) == 0) {
      DAT_1802b3df8 = DAT_1802b3df8 | 1;
      FUN_1800eca40();
      atexit(FUN_180203140);
    }
    iVar16 = FUN_1800ed3b0(&DAT_1802b3e00,puVar19,iVar16,&local_e8);
    param_3 = local_c8;
    local_e0 = iVar16;
    if (iVar16 != 0) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        local_f8 = (undefined8 *)FUN_18008f870(local_50,iVar16);
        if (0xf < (ulonglong)local_f8[3]) {
          local_f8 = (undefined8 *)*local_f8;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        uVar13 = FUN_18001db50();
        local_108 = CONCAT44(local_108._4_4_,0x172e);
        local_100 = param_2;
        FUN_180015b40(uVar13,4,"[%s@%d] %s Write policy info to mem failed, error code=%s",
                      "CControlDelegate::SaveRunningPolicyToMem");
        if (0xf < local_38) {
          operator_delete(local_50[0]);
        }
      }
      plVar3 = plStack_b8;
      if (plVar1 == (longlong *)0x0) {
        return local_e0;
      }
      LOCK();
      plVar1 = plVar1 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return local_e0;
      }
      (**(code **)*plStack_b8)(plStack_b8);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return local_e0;
      }
      (**(code **)(*plStack_b8 + 8))();
      return local_e0;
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
  plVar1 = DAT_1802b2240;
  lVar6 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar6 == 0) {
    if (plVar1 != (longlong *)0x0) {
      LOCK();
      plVar3 = plVar1 + 1;
      lVar6 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar6 == 1) {
        (**(code **)*plVar1)(plVar1);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        iVar16 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar16 == 1) {
          (**(code **)(*plVar1 + 8))(plVar1);
        }
      }
    }
  }
  else {
    iVar16 = *(int *)(lVar6 + 0x40);
    if (plVar1 != (longlong *)0x0) {
      LOCK();
      plVar3 = plVar1 + 1;
      lVar6 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar6 == 1) {
        (**(code **)*plVar1)(plVar1);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        iVar4 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*plVar1 + 8))(plVar1);
        }
      }
    }
    if (iVar16 < 3) {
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
      local_100 = (undefined8 *)FUN_180006450(param_2);
      local_f8 = (undefined8 *)CONCAT44(local_f8._4_4_,iVar21);
      local_108 = CONCAT44(local_108._4_4_,0x1739);
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Running policy data len=%d",
                    "CControlDelegate::SaveRunningPolicyToMem");
    }
  }
  local_98 = param_3 + 0x18;
  iVar16 = _Mtx_lock();
  if (iVar16 != 0) {
    std::_Throw_C_error(iVar16);
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  FUN_180006300(&local_70,"RunningPolicy",0xd);
  uVar7 = local_60;
  if (plStack_d0 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_d0 + 1) = (int)plStack_d0[1] + 1;
    UNLOCK();
  }
  local_a8 = plStack_d0;
  local_b0 = local_d8;
  puVar15 = *(undefined8 **)(param_3 + 8);
  puVar17 = puVar15;
  puVar18 = (undefined8 *)puVar15[1];
  local_a0 = iVar21;
  while (*(char *)((longlong)puVar18 + 0x19) == '\0') {
    _Buf1 = puVar18 + 4;
    puVar14 = &local_70;
    if (0xf < local_58) {
      puVar14 = (undefined1 *)CONCAT71(uStack_6f,local_70);
    }
    uVar5 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      _Buf1 = (undefined8 *)*_Buf1;
    }
    uVar20 = uVar7;
    if (uVar5 < uVar7) {
      uVar20 = uVar5;
    }
    uVar10 = uVar11;
    if (uVar20 != 0) {
      uVar10 = memcmp(_Buf1,puVar14,uVar20);
    }
    if (uVar10 == 0) {
      if (uVar7 <= uVar5) {
        uVar10 = (uint)(uVar5 != uVar7);
        goto LAB_18005fce7;
      }
LAB_18005fcf3:
      puVar18 = (undefined8 *)puVar18[2];
    }
    else {
LAB_18005fce7:
      if ((int)uVar10 < 0) goto LAB_18005fcf3;
      puVar17 = puVar18;
      puVar18 = (undefined8 *)*puVar18;
    }
  }
  if (puVar17 != puVar15) {
    puVar15 = puVar17 + 4;
    uVar5 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    puVar14 = &local_70;
    if (0xf < local_58) {
      puVar14 = (undefined1 *)CONCAT71(uStack_6f,local_70);
    }
    uVar20 = uVar5;
    if (uVar7 < uVar5) {
      uVar20 = uVar7;
    }
    if (uVar20 != 0) {
      uVar11 = memcmp(puVar14,puVar15,uVar20);
    }
    if (uVar11 == 0) {
      if (uVar7 < uVar5) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar7 != uVar5);
      }
    }
    if (-1 < (int)uVar11) goto LAB_18005fda0;
  }
  lVar6 = local_c8;
  local_90 = &local_70;
  local_108 = FUN_180071f90(local_c8 + 8);
  FUN_180072000(lVar6 + 8,&local_80,puVar17,local_108 + 0x20);
  puVar17 = local_80;
LAB_18005fda0:
  FUN_18001d870(puVar17 + 8,&local_b0);
  plVar1 = local_a8;
  *(int *)(puVar17 + 10) = local_a0;
  if (local_a8 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_a8 + 1;
    lVar6 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar6 == 1) {
      (**(code **)*local_a8)(local_a8);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      iVar16 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar16 == 1) {
        (**(code **)(*local_a8 + 8))();
      }
    }
  }
  if (0xf < local_58) {
    operator_delete((void *)CONCAT71(uStack_6f,local_70));
  }
  iVar16 = _Mtx_unlock(local_98);
  if (iVar16 != 0) {
    std::_Throw_C_error(iVar16);
  }
  plVar1 = plStack_d0;
  if (plStack_d0 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_d0 + 1;
    lVar6 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar6 == 1) {
      (**(code **)*plStack_d0)(plStack_d0);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      iVar16 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar16 == 1) {
        (**(code **)(*plStack_d0 + 8))();
      }
    }
  }
  return local_e0;
}

