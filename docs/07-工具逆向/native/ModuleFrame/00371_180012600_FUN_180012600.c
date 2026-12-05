
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180012600(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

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
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_158 [32];
  undefined8 *local_138;
  longlong *local_130;
  int *local_128;
  undefined8 *local_120;
  int local_118;
  undefined8 *local_110;
  int local_108;
  undefined4 local_f8;
  int local_f4;
  undefined8 local_f0;
  undefined8 local_e8;
  undefined8 local_e0;
  undefined4 local_d8;
  undefined1 local_d4;
  undefined2 local_d3;
  undefined1 local_d1;
  undefined8 local_d0;
  undefined4 local_c8;
  undefined1 local_c4;
  undefined2 local_c3;
  undefined1 local_c1;
  undefined8 local_c0;
  void *local_b8 [3];
  ulonglong local_a0;
  void *local_98 [3];
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_58;
  
  local_e0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  iVar9 = 0;
  local_f0 = 0;
  local_f8 = 0;
  local_f4 = 0;
  local_e8 = param_4;
  do {
    local_d8 = *(undefined4 *)(param_1 + 8);
    local_d4 = 0;
    local_d3 = 0;
    local_d1 = 0;
    local_c4 = 0;
    local_c3 = 0;
    local_c1 = 0;
    local_d0 = param_3;
    local_c8 = local_d8;
    local_c0 = local_e8;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar6 = FUN_180006450(param_2);
    local_128 = &local_f4;
    local_130 = (longlong *)&local_f8;
    local_138 = &local_f0;
    iVar5 = FUN_180121fb0(extraout_XMM0_Da,&local_d8,uVar6,iVar9);
    if (iVar5 != 0) {
      if ((iVar5 == -0x1ffffcec) || (iVar5 == -0x1ffffce5)) {
        cVar4 = FUN_18001dbc0(1);
        if (cVar4 == '\0') {
          return iVar5;
        }
        puVar7 = (undefined8 *)FUN_18008f870(local_78,iVar5);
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
        local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
        local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0x11b);
        local_130 = plVar8;
        local_120 = param_2;
        local_118 = iVar9;
        local_110 = puVar7;
        FUN_180015b40(uVar6,1,"[%s@%d] ##[%s %d]## GetPointset(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessPointsetIO");
        local_b8[0] = local_78[0];
        local_a0 = local_60;
      }
      else {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 == '\0') {
          return iVar5;
        }
        puVar7 = (undefined8 *)FUN_18008f870(local_98,iVar5);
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
        local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
        local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0x11f);
        local_130 = plVar8;
        local_120 = param_2;
        local_118 = iVar9;
        local_110 = puVar7;
        FUN_180015b40(uVar6,4,"[%s@%d] ##[%s %d]## GetPointset(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessPointsetIO");
        local_b8[0] = local_98[0];
        local_a0 = local_80;
      }
joined_r0x000180012c35:
      if (local_a0 < 0x10) {
        return iVar5;
      }
      operator_delete(local_b8[0]);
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
        local_120 = (undefined8 *)FUN_180006450(param_2);
        local_108 = local_f4;
        local_110 = (undefined8 *)CONCAT44(local_110._4_4_,local_f8);
        local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
        local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0x124);
        local_130 = plVar8;
        local_118 = iVar9;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## GetPointset(%s, %d), len=%d, count=%d",
                      "CAbstractIOObject::ProcessPointsetIO");
      }
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar6 = FUN_180006450();
    local_130 = (longlong *)CONCAT44(local_130._4_4_,local_f8);
    local_138 = (undefined8 *)local_f0;
    iVar5 = FUN_180123030(extraout_XMM0_Da_00,&local_c8,uVar6,iVar9);
    if (iVar5 != 0) {
      cVar4 = FUN_18001dbc0(1);
      if (cVar4 == '\0') {
        return iVar5;
      }
      puVar7 = (undefined8 *)FUN_18008f870(local_b8,iVar5);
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
      local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
      local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0x129);
      local_130 = plVar8;
      local_120 = param_2;
      local_118 = iVar9;
      local_110 = puVar7;
      FUN_180015b40(uVar6,1,"[%s@%d] Error, ##[%s %d]## SetPointset(%s, %d) failed, error code=%s",
                    "CAbstractIOObject::ProcessPointsetIO");
      goto joined_r0x000180012c35;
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
        local_120 = (undefined8 *)FUN_180006450(param_2);
        local_110 = (undefined8 *)CONCAT44(local_110._4_4_,local_f8);
        local_128 = (int *)CONCAT44(local_128._4_4_,*(undefined4 *)(param_1 + 8));
        local_138 = (undefined8 *)CONCAT44(local_138._4_4_,0x12d);
        local_130 = plVar8;
        local_118 = iVar9;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## SetPointset(%s, %d, %d)",
                      "CAbstractIOObject::ProcessPointsetIO");
      }
    }
    iVar9 = iVar9 + 1;
    if (local_f4 <= iVar9) {
      return 0;
    }
  } while( true );
}

