
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800604f0(undefined8 param_1,undefined8 *param_2,longlong param_3,undefined1 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  ulonglong uVar5;
  longlong lVar6;
  ulonglong uVar7;
  char cVar8;
  int iVar9;
  u_long uVar10;
  uint uVar11;
  uint uVar12;
  void *pvVar13;
  undefined8 uVar14;
  undefined8 *_Buf1;
  undefined1 *puVar15;
  undefined8 *puVar16;
  u_long *puVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  ulonglong uVar20;
  int iVar21;
  undefined1 auStack_138 [32];
  undefined1 *local_118;
  undefined8 *local_110;
  undefined8 *local_108;
  int local_f8;
  undefined1 local_f4;
  undefined4 local_f0;
  int local_ec;
  u_long *local_e8;
  longlong *plStack_e0;
  undefined1 *local_d8;
  longlong *local_d0;
  u_long *local_c8;
  longlong *plStack_c0;
  u_long *local_b8;
  longlong *local_b0;
  int local_a8;
  longlong local_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  ulonglong local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  uVar12 = 0;
  local_f8 = 0;
  local_d8 = param_4;
  local_d0 = (longlong *)param_3;
  local_90 = param_2;
  if ((DAT_1802b3ec0 & 1) == 0) {
    DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
    FUN_18009b460();
    atexit((_func_5014 *)&LAB_1802031f0);
  }
  iVar9 = FUN_18009c760(&DAT_1802b3ed0,param_4);
  iVar21 = iVar9;
  if (DAT_1802b22a0 == 1) {
    iVar21 = iVar9 + 4;
  }
  local_e8 = (u_long *)0x0;
  plStack_e0 = (longlong *)0x0;
  local_ec = iVar21;
  if (iVar9 < 1) {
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
      iVar9 = *(int *)(lVar6 + 0x40);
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
      if (iVar9 < 3) {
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
        local_110 = (undefined8 *)FUN_180006450(param_2);
        local_118 = (undefined1 *)CONCAT44(local_118._4_4_,0x179a);
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Global var binding data is empty",
                      "CControlDelegate::SaveGlobalVarBindingToMem");
      }
    }
  }
  else {
    pvVar13 = operator_new((longlong)iVar21);
    local_c8 = (u_long *)0x0;
    plStack_c0 = (longlong *)0x0;
    FUN_180071f20(&local_c8,pvVar13,local_f4);
    plVar1 = plStack_c0;
    puVar17 = local_c8;
    plStack_e0 = plStack_c0;
    local_e8 = local_c8;
    memset(local_c8,0,(longlong)iVar21);
    if (DAT_1802b22a0 == 1) {
      uVar10 = htonl(iVar21 - 4);
      *puVar17 = uVar10;
      puVar17 = puVar17 + 1;
    }
    local_f0 = 0;
    if ((DAT_1802b3ec0 & 1) == 0) {
      DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
      FUN_18009b460();
      atexit((_func_5014 *)&LAB_1802031f0);
    }
    local_118 = local_d8;
    iVar9 = FUN_18009c8c0(&DAT_1802b3ed0,puVar17,iVar9,&local_f0);
    local_f8 = iVar9;
    if (iVar9 != 0) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        local_108 = (undefined8 *)FUN_18008f870(local_60,iVar9);
        if (0xf < (ulonglong)local_108[3]) {
          local_108 = (undefined8 *)*local_108;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        uVar14 = FUN_18001db50();
        local_118 = (undefined1 *)CONCAT44(local_118._4_4_,0x1794);
        local_110 = param_2;
        FUN_180015b40(uVar14,4,"[%s@%d] %s Write binding info to mem failed, error code=%s",
                      "CControlDelegate::SaveGlobalVarBindingToMem");
        if (0xf < local_48) {
          operator_delete(local_60[0]);
        }
      }
      plVar3 = plStack_c0;
      if (plVar1 == (longlong *)0x0) {
        return local_f8;
      }
      LOCK();
      plVar1 = plVar1 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return local_f8;
      }
      (**(code **)*plStack_c0)(plStack_c0);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return local_f8;
      }
      (**(code **)(*plStack_c0 + 8))();
      return local_f8;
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
        iVar9 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar9 == 1) {
          (**(code **)(*plVar1 + 8))(plVar1);
        }
      }
    }
  }
  else {
    iVar9 = *(int *)(lVar6 + 0x40);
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
    if (iVar9 < 3) {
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
      local_110 = (undefined8 *)FUN_180006450(param_2);
      local_108 = (undefined8 *)CONCAT44(local_108._4_4_,iVar21);
      local_118 = (undefined1 *)CONCAT44(local_118._4_4_,0x179f);
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Global var binding data len=%d",
                    "CControlDelegate::SaveGlobalVarBindingToMem");
    }
  }
  plVar1 = local_d0;
  local_a0 = (longlong)local_d0 + 0x18;
  iVar9 = _Mtx_lock();
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  FUN_180006300(&local_80,"GlobalVarBinding",0x10);
  uVar7 = local_70;
  if (plStack_e0 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_e0 + 1) = (int)plStack_e0[1] + 1;
    UNLOCK();
  }
  local_b0 = plStack_e0;
  local_b8 = local_e8;
  local_d0 = (longlong *)((longlong)plVar1 + 8);
  puVar16 = (undefined8 *)*local_d0;
  puVar18 = puVar16;
  puVar19 = (undefined8 *)puVar16[1];
  local_a8 = iVar21;
  while (*(char *)((longlong)puVar19 + 0x19) == '\0') {
    _Buf1 = puVar19 + 4;
    puVar15 = &local_80;
    if (0xf < local_68) {
      puVar15 = (undefined1 *)CONCAT71(uStack_7f,local_80);
    }
    uVar5 = puVar19[6];
    if (0xf < (ulonglong)puVar19[7]) {
      _Buf1 = (undefined8 *)*_Buf1;
    }
    uVar20 = uVar7;
    if (uVar5 < uVar7) {
      uVar20 = uVar5;
    }
    uVar11 = uVar12;
    if (uVar20 != 0) {
      uVar11 = memcmp(_Buf1,puVar15,uVar20);
    }
    if (uVar11 == 0) {
      if (uVar7 <= uVar5) {
        uVar11 = (uint)(uVar5 != uVar7);
        goto LAB_180060b00;
      }
LAB_180060b0c:
      puVar19 = (undefined8 *)puVar19[2];
    }
    else {
LAB_180060b00:
      if ((int)uVar11 < 0) goto LAB_180060b0c;
      puVar18 = puVar19;
      puVar19 = (undefined8 *)*puVar19;
    }
  }
  if (puVar18 != puVar16) {
    puVar16 = puVar18 + 4;
    uVar5 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    puVar15 = &local_80;
    if (0xf < local_68) {
      puVar15 = (undefined1 *)CONCAT71(uStack_7f,local_80);
    }
    uVar20 = uVar5;
    if (uVar7 < uVar5) {
      uVar20 = uVar7;
    }
    if (uVar20 != 0) {
      uVar12 = memcmp(puVar15,puVar16,uVar20);
    }
    if (uVar12 == 0) {
      if (uVar7 < uVar5) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar7 != uVar5);
      }
    }
    if (-1 < (int)uVar12) goto LAB_180060bb1;
  }
  plVar1 = local_d0;
  local_d8 = &local_80;
  local_118 = (undefined1 *)FUN_180071f90(local_d0);
  FUN_180072000(plVar1,&local_98,puVar18,local_118 + 0x20);
  puVar18 = local_98;
LAB_180060bb1:
  FUN_18001d870(puVar18 + 8,&local_b8);
  plVar1 = local_b0;
  *(int *)(puVar18 + 10) = local_a8;
  if (local_b0 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_b0 + 1;
    lVar6 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar6 == 1) {
      (**(code **)*local_b0)(local_b0);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      iVar21 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar21 == 1) {
        (**(code **)(*local_b0 + 8))();
      }
    }
  }
  if (0xf < local_68) {
    operator_delete((void *)CONCAT71(uStack_7f,local_80));
  }
  iVar21 = _Mtx_unlock(local_a0);
  if (iVar21 != 0) {
    std::_Throw_C_error(iVar21);
  }
  plVar1 = plStack_e0;
  if (plStack_e0 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_e0 + 1;
    lVar6 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar6 == 1) {
      (**(code **)*plStack_e0)(plStack_e0);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      iVar21 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar21 == 1) {
        (**(code **)(*plStack_e0 + 8))();
      }
    }
  }
  return local_f8;
}

