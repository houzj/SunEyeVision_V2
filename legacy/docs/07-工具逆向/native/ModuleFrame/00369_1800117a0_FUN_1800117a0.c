
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800117a0(longlong param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 *_Dst;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  int iVar10;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_158 [32];
  undefined8 *local_138;
  longlong *local_130;
  int *local_128;
  longlong *local_120;
  int local_118;
  undefined8 *local_110;
  int local_108;
  int local_f8;
  int local_f4;
  int local_f0;
  int local_ec;
  undefined8 *local_e8;
  undefined8 local_e0;
  undefined8 local_d8;
  undefined8 local_d0;
  undefined4 local_c8;
  undefined1 local_c4;
  undefined2 local_c3;
  undefined1 local_c1;
  undefined8 local_c0;
  undefined4 local_b8;
  undefined1 local_b4;
  undefined2 local_b3;
  undefined1 local_b1;
  undefined8 local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_d0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  _Dst = (undefined8 *)0x0;
  local_ec = 0x400;
  local_e8 = (undefined8 *)0x0;
  local_f0 = 0;
  local_f8 = 0;
  local_f4 = 0;
  puVar8 = _Dst;
  local_e0 = param_4;
  local_d8 = param_3;
  while( true ) {
    iVar6 = local_ec;
    local_c8 = *(undefined4 *)(param_1 + 8);
    local_c4 = 0;
    local_c3 = 0;
    local_c1 = 0;
    local_b4 = 0;
    local_b3 = 0;
    local_b1 = 0;
    local_c0 = local_d8;
    local_b8 = local_c8;
    local_b0 = local_e0;
    if (_Dst == (undefined8 *)0x0) {
      _Dst = operator_new((longlong)local_ec);
      local_e8 = _Dst;
    }
    memset(_Dst,0,(longlong)iVar6);
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar7 = FUN_180006450(param_2);
    local_120 = (longlong *)&local_f8;
    local_128 = &local_f0;
    local_130 = (longlong *)CONCAT44(local_130._4_4_,iVar6);
    iVar10 = (int)puVar8;
    local_138 = _Dst;
    iVar6 = FUN_18011d850(&DAT_1802b3b2c,&local_c8,uVar7,puVar8);
    if (iVar6 == -0x1fffffee) {
      local_f4 = iVar6;
      if (_Dst != (undefined8 *)0x0) {
        operator_delete__(_Dst);
        local_e8 = (undefined8 *)0x0;
      }
      iVar6 = local_f0;
      local_ec = local_f0;
      _Dst = operator_new((longlong)local_f0);
      local_e8 = _Dst;
      if ((DAT_1802b3b28 & 1) == 0) {
        DAT_1802b3b28 = DAT_1802b3b28 | 1;
        atexit((_func_5014 *)&DAT_180202e90);
      }
      uVar7 = FUN_180006450(param_2);
      local_120 = (longlong *)&local_f8;
      local_128 = &local_f0;
      local_130 = (longlong *)CONCAT44(local_130._4_4_,iVar6);
      local_138 = _Dst;
      iVar6 = FUN_18011d850(&DAT_1802b3b2c,&local_c8,uVar7,puVar8);
    }
    local_f4 = iVar6;
    if (iVar6 != 0) break;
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
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar9 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar4 + 0x40);
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar9 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
      if (iVar6 < 1) {
        plVar9 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar9 = (longlong *)*plVar9;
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
        local_120 = (longlong *)FUN_180006450(param_2);
        local_108 = local_f8;
        local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
        local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0xc2);
        local_130 = plVar9;
        local_118 = iVar10;
        local_110 = _Dst;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## GetString(%s, %d), value=%s, count=%d",
                      "CAbstractIOObject::ProcessStringIO");
      }
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar7 = FUN_180006450();
    local_138 = _Dst;
    iVar6 = FUN_180122880(extraout_XMM0_Da,&local_b8,uVar7,puVar8);
    local_f4 = iVar6;
    if (iVar6 != 0) {
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 != '\0') {
        puVar8 = (undefined8 *)FUN_18008f870(local_68,iVar6);
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (longlong *)*param_2;
        }
        plVar9 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar7 = FUN_18001db50();
        local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
        local_138 = (undefined8 *)CONCAT44(local_138._4_4_,199);
        local_130 = plVar9;
        local_120 = param_2;
        local_118 = iVar10;
        local_110 = puVar8;
        FUN_180015b40(uVar7,1,"[%s@%d] Error, ##[%s %d]## SetString(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessStringIO");
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
      goto LAB_180011f28;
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
    plVar9 = DAT_1802b2240;
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar9 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar9)();
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar9 + 8))();
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar4 + 0x40);
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar9 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar9)();
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar9 + 8))();
          }
        }
      }
      if (iVar3 < 1) {
        plVar9 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar9 = (longlong *)*plVar9;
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
        local_120 = (longlong *)FUN_180006450(param_2);
        local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
        local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0xcb);
        local_130 = plVar9;
        local_118 = iVar10;
        local_110 = _Dst;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## SetString(%s, %d, %s)",
                      "CAbstractIOObject::ProcessStringIO");
      }
    }
    puVar8 = (undefined8 *)(ulonglong)(iVar10 + 1U);
    if (local_f8 <= (int)(iVar10 + 1U)) goto LAB_180011f28;
  }
  if ((iVar6 == -0x1ffffcec) || (iVar6 == -0x1ffffce5)) {
    cVar5 = FUN_18001dbc0(1);
    if (cVar5 == '\0') goto LAB_180011f28;
    puVar8 = (undefined8 *)FUN_18008f870(local_a8,iVar6);
    if (0xf < (ulonglong)puVar8[3]) {
      puVar8 = (undefined8 *)*puVar8;
    }
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (longlong *)*param_2;
    }
    plVar9 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar7 = FUN_18001db50();
    local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
    local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0xb9);
    local_130 = plVar9;
    local_120 = param_2;
    local_118 = iVar10;
    local_110 = puVar8;
    FUN_180015b40(uVar7,1,"[%s@%d] ##[%s %d]## GetString(%s, %d) failed, error code=%s",
                  "CAbstractIOObject::ProcessStringIO");
  }
  else {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 == '\0') goto LAB_180011f28;
    puVar8 = (undefined8 *)FUN_18008f870(local_88,iVar6);
    if (0xf < (ulonglong)puVar8[3]) {
      puVar8 = (undefined8 *)*puVar8;
    }
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (longlong *)*param_2;
    }
    plVar9 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar7 = FUN_18001db50();
    local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
    local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0xbd);
    local_130 = plVar9;
    local_120 = param_2;
    local_118 = iVar10;
    local_110 = puVar8;
    FUN_180015b40(uVar7,4,"[%s@%d] ##[%s %d]## GetString(%s, %d) failed, error code=%s",
                  "CAbstractIOObject::ProcessStringIO");
    local_a8[0] = local_88[0];
    local_90 = local_70;
  }
  if (0xf < local_90) {
    operator_delete(local_a8[0]);
  }
LAB_180011f28:
  if (_Dst != (undefined8 *)0x0) {
    operator_delete__(_Dst);
  }
  return iVar6;
}

