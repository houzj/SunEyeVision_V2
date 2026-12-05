
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180010450(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  int iVar9;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_148 [32];
  undefined4 *local_128;
  longlong *local_120;
  undefined4 local_118;
  undefined8 *local_110;
  int local_108;
  undefined8 *local_100;
  int local_f8;
  undefined4 local_e8;
  int local_e4;
  undefined8 local_e0;
  undefined8 local_d8;
  undefined4 local_d0;
  undefined1 local_cc;
  undefined2 local_cb;
  undefined1 local_c9;
  undefined8 local_c8;
  undefined4 local_c0;
  undefined1 local_bc;
  undefined2 local_bb;
  undefined1 local_b9;
  undefined8 local_b8;
  void *local_b0 [3];
  ulonglong local_98;
  void *local_90 [3];
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_d8 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  iVar9 = 0;
  local_e8 = 0;
  local_e4 = 0;
  local_e0 = param_4;
  do {
    local_d0 = *(undefined4 *)(param_1 + 8);
    local_cc = 0;
    local_cb = 0;
    local_c9 = 0;
    local_bc = 0;
    local_bb = 0;
    local_b9 = 0;
    local_c8 = param_3;
    local_c0 = local_d0;
    local_b8 = local_e0;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar6 = FUN_180006450(param_2);
    local_120 = (longlong *)&local_e4;
    local_128 = &local_e8;
    iVar5 = FUN_18011e990(&DAT_1802b3b2c,&local_d0,uVar6,iVar9);
    if (iVar5 != 0) {
      if ((iVar5 == -0x1ffffcec) || (iVar5 == -0x1ffffce5)) {
        cVar4 = FUN_18001dbc0(1);
        if (cVar4 == '\0') {
          return iVar5;
        }
        puVar7 = (undefined8 *)FUN_18008f870(local_70,iVar5);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        plVar8 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar8 = (longlong *)*plVar8;
        }
        uVar6 = FUN_18001db50();
        local_118 = *(undefined4 *)(param_1 + 8);
        local_128 = (undefined4 *)CONCAT44(local_128._4_4_,0x24);
        local_120 = plVar8;
        local_110 = param_2;
        local_108 = iVar9;
        local_100 = puVar7;
        FUN_180015b40(uVar6,1,"[%s@%d] ##[%s %d]## GetInt(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessIntIO");
        local_b0[0] = local_70[0];
        local_98 = local_58;
      }
      else {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 == '\0') {
          return iVar5;
        }
        puVar7 = (undefined8 *)FUN_18008f870(local_90,iVar5);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        plVar8 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar8 = (longlong *)*plVar8;
        }
        uVar6 = FUN_18001db50();
        local_118 = *(undefined4 *)(param_1 + 8);
        local_128 = (undefined4 *)CONCAT44(local_128._4_4_,0x28);
        local_120 = plVar8;
        local_110 = param_2;
        local_108 = iVar9;
        local_100 = puVar7;
        FUN_180015b40(uVar6,4,"[%s@%d] ##[%s %d]## GetInt(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessIntIO");
        local_b0[0] = local_90[0];
        local_98 = local_78;
      }
joined_r0x000180010a7d:
      if (local_98 < 0x10) {
        return iVar5;
      }
      operator_delete(local_b0[0]);
      return iVar5;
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
    plVar8 = DAT_1802b2240;
    lVar3 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
    }
    else {
      iVar5 = *(int *)(lVar3 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
      if (iVar5 < 1) {
        plVar8 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar8 = (longlong *)*plVar8;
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
        local_110 = (undefined8 *)FUN_180006450(param_2);
        local_f8 = local_e4;
        local_100 = (undefined8 *)CONCAT44(local_100._4_4_,local_e8);
        local_118 = *(undefined4 *)(param_1 + 8);
        local_128 = (undefined4 *)CONCAT44(local_128._4_4_,0x2d);
        local_120 = plVar8;
        local_108 = iVar9;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## GetInt(%s, %d), value=%d, count=%d",
                      "CAbstractIOObject::ProcessIntIO");
      }
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar6 = FUN_180006450();
    local_128 = (undefined4 *)CONCAT44(local_128._4_4_,local_e8);
    iVar5 = FUN_180122b00(extraout_XMM0_Da,&local_c0,uVar6,iVar9);
    if (iVar5 != 0) {
      cVar4 = FUN_18001dbc0(1);
      if (cVar4 == '\0') {
        return iVar5;
      }
      puVar7 = (undefined8 *)FUN_18008f870(local_b0,iVar5);
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      plVar8 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar8 = (longlong *)*plVar8;
      }
      uVar6 = FUN_18001db50();
      local_118 = *(undefined4 *)(param_1 + 8);
      local_128 = (undefined4 *)CONCAT44(local_128._4_4_,0x32);
      local_120 = plVar8;
      local_110 = param_2;
      local_108 = iVar9;
      local_100 = puVar7;
      FUN_180015b40(uVar6,1,"[%s@%d] Error, ##[%s %d]## SetInt(%s, %d) failed, error code=%s",
                    "CAbstractIOObject::ProcessIntIO");
      goto joined_r0x000180010a7d;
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
    plVar8 = DAT_1802b2240;
    lVar3 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)();
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))();
          }
        }
      }
    }
    else {
      iVar5 = *(int *)(lVar3 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)();
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))();
          }
        }
      }
      if (iVar5 < 1) {
        plVar8 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar8 = (longlong *)*plVar8;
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
        local_110 = (undefined8 *)FUN_180006450(param_2);
        local_100 = (undefined8 *)CONCAT44(local_100._4_4_,local_e8);
        local_118 = *(undefined4 *)(param_1 + 8);
        local_128 = (undefined4 *)CONCAT44(local_128._4_4_,0x36);
        local_120 = plVar8;
        local_108 = iVar9;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## SetInt(%s, %d, %d)",
                      "CAbstractIOObject::ProcessIntIO");
      }
    }
    iVar9 = iVar9 + 1;
    if (local_e4 <= iVar9) {
      return 0;
    }
  } while( true );
}

