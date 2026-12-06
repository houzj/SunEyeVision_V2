
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180011f60(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  ulonglong *puVar8;
  longlong *plVar9;
  int iVar10;
  undefined1 auStack_268 [32];
  undefined8 *local_248;
  longlong *local_240;
  int *local_238;
  undefined8 *local_230;
  undefined8 local_228;
  undefined8 *local_220;
  int local_218;
  int local_208 [2];
  undefined8 local_200;
  undefined8 local_1f8;
  undefined8 local_1f0;
  undefined8 local_1e8;
  undefined4 local_1e0;
  undefined1 local_1dc;
  undefined2 local_1db;
  undefined1 local_1d9;
  undefined8 local_1d8;
  undefined4 local_1d0;
  undefined1 local_1cc;
  undefined2 local_1cb;
  undefined1 local_1c9;
  undefined8 local_1c8;
  void *local_1c0 [3];
  ulonglong local_1a8;
  void *local_1a0 [3];
  ulonglong local_188;
  void *local_180 [3];
  ulonglong local_168;
  undefined1 local_158 [256];
  ulonglong local_58;
  
  local_1e8 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_268;
  iVar10 = 0;
  local_1f8 = 0;
  local_200 = 0;
  local_208[0] = 0;
  local_1f0 = param_4;
  do {
    local_1e0 = *(undefined4 *)(param_1 + 8);
    local_1dc = 0;
    local_1db = 0;
    local_1d9 = 0;
    local_1cc = 0;
    local_1cb = 0;
    local_1c9 = 0;
    local_1d8 = param_3;
    local_1d0 = local_1e0;
    local_1c8 = local_1f0;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar6 = FUN_180006450(param_2);
    local_228 = 0x100;
    local_230 = (undefined8 *)local_158;
    local_238 = local_208;
    local_240 = &local_200;
    local_248 = &local_1f8;
    iVar5 = FUN_180121b30(&DAT_1802b3b2c,&local_1e0,uVar6,iVar10);
    if (iVar5 != 0) {
      if ((iVar5 == -0x1ffffcec) || (iVar5 == -0x1ffffce5)) {
        cVar4 = FUN_18001dbc0(1);
        if (cVar4 == '\0') {
          return iVar5;
        }
        puVar7 = (undefined8 *)FUN_18008f870(local_1a0,iVar5);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        plVar9 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar6 = FUN_18001db50();
        local_228 = CONCAT44(local_228._4_4_,iVar10);
        local_238 = (int *)CONCAT44(local_238._4_4_,*(undefined4 *)(param_1 + 8));
        local_248 = (undefined8 *)CONCAT44(local_248._4_4_,0xf0);
        local_240 = plVar9;
        local_230 = param_2;
        local_220 = puVar7;
        FUN_180015b40(uVar6,1,"[%s@%d] ##[%s %d]## GetPointset(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessImageIO");
        local_180[0] = local_1a0[0];
        local_168 = local_188;
      }
      else {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 == '\0') {
          return iVar5;
        }
        puVar7 = (undefined8 *)FUN_18008f870(local_1c0,iVar5);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        plVar9 = (longlong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar6 = FUN_18001db50();
        local_228 = CONCAT44(local_228._4_4_,iVar10);
        local_238 = (int *)CONCAT44(local_238._4_4_,*(undefined4 *)(param_1 + 8));
        local_248 = (undefined8 *)CONCAT44(local_248._4_4_,0xf4);
        local_240 = plVar9;
        local_230 = param_2;
        local_220 = puVar7;
        FUN_180015b40(uVar6,4,"[%s@%d] ##[%s %d]## GetPointset(%s, %d) failed, error code=%s",
                      "CAbstractIOObject::ProcessImageIO");
        local_180[0] = local_1c0[0];
        local_168 = local_1a8;
      }
joined_r0x0001800125cd:
      if (local_168 < 0x10) {
        return iVar5;
      }
      operator_delete(local_180[0]);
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
    plVar9 = DAT_1802b2240;
    lVar3 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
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
      iVar5 = *(int *)(lVar3 + 0x40);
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
      if (iVar5 < 1) {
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
        local_230 = (undefined8 *)FUN_180006450(param_2);
        local_218 = local_208[0];
        local_220 = (undefined8 *)local_200;
        local_228 = CONCAT44(local_228._4_4_,iVar10);
        local_238 = (int *)CONCAT44(local_238._4_4_,*(undefined4 *)(param_1 + 8));
        local_248 = (undefined8 *)CONCAT44(local_248._4_4_,0xf9);
        local_240 = plVar9;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## GetImage(%s, %d), len=%d, count=%d",
                      "CAbstractIOObject::ProcessImageIO");
      }
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar6 = FUN_180006450(param_2);
    local_238 = (int *)local_158;
    local_240 = (longlong *)((ulonglong)local_240 & 0xffffffffffffff00);
    local_248 = (undefined8 *)local_200;
    iVar5 = FUN_180122e50(&local_1d0,uVar6,iVar10,local_1f8);
    if (iVar5 != 0) {
      cVar4 = FUN_18001dbc0(1);
      if (cVar4 == '\0') {
        return iVar5;
      }
      puVar7 = (undefined8 *)FUN_18008f870(local_180,iVar5);
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      plVar9 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar9 = (longlong *)*plVar9;
      }
      uVar6 = FUN_18001db50();
      local_228 = CONCAT44(local_228._4_4_,iVar10);
      local_238 = (int *)CONCAT44(local_238._4_4_,*(undefined4 *)(param_1 + 8));
      local_248 = (undefined8 *)CONCAT44(local_248._4_4_,0xfe);
      local_240 = plVar9;
      local_230 = param_2;
      local_220 = puVar7;
      FUN_180015b40(uVar6,1,"[%s@%d] Error, ##[%s %d]## SetImage(%s, %d) failed, error code=%s",
                    "CAbstractIOObject::ProcessImageIO");
      goto joined_r0x0001800125cd;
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
    lVar3 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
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
      iVar5 = *(int *)(lVar3 + 0x40);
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
      if (iVar5 < 1) {
        puVar8 = (ulonglong *)(param_1 + 0x10);
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          puVar8 = (ulonglong *)*puVar8;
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
        local_230 = (undefined8 *)FUN_180006450(param_2);
        local_220 = (undefined8 *)local_200;
        local_228 = CONCAT44(local_228._4_4_,iVar10);
        local_238 = (int *)CONCAT44(local_238._4_4_,*(undefined4 *)(param_1 + 8));
        local_248 = (undefined8 *)CONCAT44(local_248._4_4_,0x102);
        local_240 = (longlong *)puVar8;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[%s %d]## SetImage(%s, %d, %d)",
                      "CAbstractIOObject::ProcessImageIO");
      }
    }
    iVar10 = iVar10 + 1;
    if (local_208[0] <= iVar10) {
      return 0;
    }
  } while( true );
}

