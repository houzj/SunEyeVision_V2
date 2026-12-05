
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180010ab0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  double dVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  int iVar10;
  undefined1 auStack_158 [32];
  float *local_138;
  longlong *local_130;
  undefined4 local_128;
  undefined8 *local_120;
  int local_118;
  undefined8 *local_110;
  int local_108;
  float local_f8;
  int local_f4;
  undefined8 local_f0;
  undefined8 local_e8;
  undefined4 local_e0;
  undefined1 local_dc;
  undefined2 local_db;
  undefined1 local_d9;
  undefined8 local_d8;
  undefined4 local_d0;
  undefined1 local_cc;
  undefined2 local_cb;
  undefined1 local_c9;
  undefined8 local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  ulonglong local_60;
  
  local_e8 = 0xfffffffffffffffe;
  local_60 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  iVar10 = 0;
  local_f8 = 0.0;
  local_f4 = 0;
  local_f0 = param_4;
  do {
    local_e0 = *(undefined4 *)(param_1 + 8);
    local_dc = 0;
    local_db = 0;
    local_d9 = 0;
    local_cc = 0;
    local_cb = 0;
    local_c9 = 0;
    local_d8 = param_3;
    local_d0 = local_e0;
    local_c8 = local_f0;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar7 = FUN_180006450(param_2);
    local_130 = (longlong *)&local_f4;
    local_138 = &local_f8;
    iVar6 = FUN_18011fa00(&DAT_1802b3b2c,&local_e0,uVar7,iVar10);
    if (iVar6 != 0) {
      if ((iVar6 == -0x1ffffcec) || (iVar6 == -0x1ffffce5)) {
        cVar5 = FUN_18001dbc0(1);
        if (cVar5 == '\0') {
          return iVar6;
        }
        puVar8 = (undefined8 *)FUN_18008f870(local_80,iVar6);
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        plVar9 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar7 = FUN_18001db50();
        local_128 = *(undefined4 *)(param_1 + 8);
        local_138 = (float *)CONCAT44(local_138._4_4_,0x4e);
        local_130 = plVar9;
        local_120 = param_2;
        local_118 = iVar10;
        local_110 = puVar8;
        FUN_180015b40(uVar7,1,"[%s@%d] ##[%s %d]## GetFloat(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessFloatIO");
        local_c0[0] = local_80[0];
        local_a8 = local_68;
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 == '\0') {
          return iVar6;
        }
        puVar8 = (undefined8 *)FUN_18008f870(local_a0,iVar6);
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        plVar9 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar7 = FUN_18001db50();
        local_128 = *(undefined4 *)(param_1 + 8);
        local_138 = (float *)CONCAT44(local_138._4_4_,0x52);
        local_130 = plVar9;
        local_120 = param_2;
        local_118 = iVar10;
        local_110 = puVar8;
        FUN_180015b40(uVar7,4,"[%s@%d] ##[%s %d]## GetFloat(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessFloatIO");
        local_c0[0] = local_a0[0];
        local_a8 = local_88;
      }
joined_r0x0001800110ff:
      if (local_a8 < 0x10) {
        return iVar6;
      }
      operator_delete(local_c0[0]);
      return iVar6;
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
        dVar3 = (double)local_f8;
        local_120 = (undefined8 *)FUN_180006450(param_2);
        local_108 = local_f4;
        local_128 = *(undefined4 *)(param_1 + 8);
        local_138 = (float *)CONCAT44(local_138._4_4_,0x57);
        local_130 = plVar9;
        local_118 = iVar10;
        local_110 = (undefined8 *)dVar3;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## GetFloat(%s, %d), value=%.3f, count=%d",
                      "CAbstractIOObject::ProcessFloatIO");
      }
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar7 = FUN_180006450();
    local_138 = (float *)CONCAT44(local_138._4_4_,local_f8);
    iVar6 = FUN_180122c10(local_f8,&local_d0,uVar7,iVar10);
    if (iVar6 != 0) {
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 == '\0') {
        return iVar6;
      }
      puVar8 = (undefined8 *)FUN_18008f870(local_c0,iVar6);
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      plVar9 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar9 = (longlong *)*plVar9;
      }
      uVar7 = FUN_18001db50();
      local_128 = *(undefined4 *)(param_1 + 8);
      local_138 = (float *)CONCAT44(local_138._4_4_,0x5c);
      local_130 = plVar9;
      local_120 = param_2;
      local_118 = iVar10;
      local_110 = puVar8;
      FUN_180015b40(uVar7,1,"[%s@%d] Error, ##[%s %d]## SetFloat(%s, %d) failed, error code=%s",
                    "CAbstractIOObject::ProcessFloatIO");
      goto joined_r0x0001800110ff;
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
      iVar6 = *(int *)(lVar4 + 0x40);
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
        dVar3 = (double)local_f8;
        local_120 = (undefined8 *)FUN_180006450(param_2);
        local_128 = *(undefined4 *)(param_1 + 8);
        local_138 = (float *)CONCAT44(local_138._4_4_,0x60);
        local_130 = plVar9;
        local_118 = iVar10;
        local_110 = (undefined8 *)dVar3;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## SetFloat(%s, %d, %.3f)",
                      "CAbstractIOObject::ProcessFloatIO");
      }
    }
    iVar10 = iVar10 + 1;
    if (local_f4 <= iVar10) {
      return 0;
    }
  } while( true );
}

