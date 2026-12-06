
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180096060(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
                 undefined1 param_5)

{
  longlong *plVar1;
  int *piVar2;
  bool bVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  int iVar11;
  undefined1 auStack_158 [32];
  undefined8 local_138;
  undefined8 *local_130;
  undefined8 *local_128;
  int *local_120;
  undefined8 *local_118;
  int local_110;
  int local_108 [2];
  undefined8 local_100;
  undefined8 local_f8;
  undefined8 local_f0;
  undefined8 local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  undefined1 local_98 [64];
  ulonglong local_58;
  
  local_e8 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  iVar11 = 0;
  local_108[0] = 0;
  bVar3 = false;
  local_f0 = param_1;
  while( true ) {
    uVar10 = local_f0;
    local_f8 = 0;
    local_100 = 0;
    local_118 = (undefined8 *)local_98;
    local_120 = local_108;
    local_128 = &local_100;
    local_130 = &local_f8;
    local_138 = param_4;
    iVar7 = FUN_180097e30();
    if (iVar7 != 0) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 == '\0') {
        return iVar7;
      }
      puVar8 = (undefined8 *)FUN_18008f870(local_c0,iVar7);
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar10 = FUN_18001db50();
      local_120 = (int *)CONCAT44(local_120._4_4_,iVar11);
      local_130 = (undefined8 *)CONCAT44(local_130._4_4_,param_2);
      local_138 = CONCAT44(local_138._4_4_,0x211);
      local_128 = param_3;
      local_118 = puVar8;
      FUN_180015b40(uVar10,4,"[%s@%d] ##[Global %d]## GetImage(%s, %d) failed, error code=%s",
                    "CGlobalVarBindingHandler::ProcessImageBinding");
      if (local_a8 < 0x10) {
        return iVar7;
      }
      operator_delete(local_c0[0]);
      return iVar7;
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
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar7 < 1) {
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
        local_128 = (undefined8 *)FUN_180006450(param_3);
        local_110 = local_108[0];
        local_118 = (undefined8 *)local_98;
        local_120 = (int *)CONCAT44(local_120._4_4_,iVar11);
        local_130 = (undefined8 *)CONCAT44(local_130._4_4_,param_2);
        local_138 = CONCAT44(local_138._4_4_,0x215);
        FUN_180015b40(&DAT_1802b2230,0,
                      "[%s@%d] ##[Global %d]## GetImage(%s, %d), value=%s, count=%d",
                      "CGlobalVarBindingHandler::ProcessImageBinding");
      }
    }
    if (!bVar3) {
      iVar7 = FUN_18009a900();
      if ((iVar7 != 0) && (cVar6 = FUN_18001dbc0(4), cVar6 != '\0')) {
        puVar8 = (undefined8 *)FUN_180006450(param_3);
        uVar9 = FUN_18001db50();
        local_120 = (int *)CONCAT44(local_120._4_4_,iVar7);
        local_130 = (undefined8 *)CONCAT44(local_130._4_4_,param_2);
        local_138 = CONCAT44(local_138._4_4_,0x21d);
        local_128 = puVar8;
        FUN_180015b40(uVar9,4,"[%s@%d] ##[Global %d]## image field name[%s] clear fail, return %x",
                      "CGlobalVarBindingHandler::ProcessImageBinding");
      }
      bVar3 = true;
    }
    local_110 = CONCAT31(local_110._1_3_,param_5);
    local_118 = (undefined8 *)local_98;
    local_130 = (undefined8 *)local_100;
    local_138 = local_f8;
    iVar7 = FUN_180098c00(uVar10,param_2,param_3,iVar11);
    if (iVar7 != 0) break;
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
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar7 < 1) {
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
        local_128 = (undefined8 *)FUN_180006450(param_3);
        local_118 = (undefined8 *)local_98;
        local_120 = (int *)CONCAT44(local_120._4_4_,iVar11);
        local_130 = (undefined8 *)CONCAT44(local_130._4_4_,param_2);
        local_138 = CONCAT44(local_138._4_4_,0x229);
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Global %d]## SetGlobalVarImage(%s, %d, %s)",
                      "CGlobalVarBindingHandler::ProcessImageBinding");
      }
    }
    iVar11 = iVar11 + 1;
    if (local_108[0] <= iVar11) {
      return 0;
    }
  }
  cVar6 = FUN_18001dbc0(4);
  if (cVar6 == '\0') {
    return iVar7;
  }
  puVar8 = (undefined8 *)FUN_18008f870(local_e0,iVar7);
  if (0xf < (ulonglong)puVar8[3]) {
    puVar8 = (undefined8 *)*puVar8;
  }
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  uVar10 = FUN_18001db50();
  local_120 = (int *)CONCAT44(local_120._4_4_,iVar11);
  local_130 = (undefined8 *)CONCAT44(local_130._4_4_,param_2);
  local_138 = CONCAT44(local_138._4_4_,0x225);
  local_128 = param_3;
  local_118 = puVar8;
  FUN_180015b40(uVar10,4,"[%s@%d] ##[Global %d]## SetImage(%s, %d) failed, error code=%s",
                "CGlobalVarBindingHandler::ProcessImageBinding");
  if (local_c8 < 0x10) {
    return iVar7;
  }
  operator_delete(local_e0[0]);
  return iVar7;
}

