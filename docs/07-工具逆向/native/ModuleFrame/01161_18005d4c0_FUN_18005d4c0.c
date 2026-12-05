
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18005d4c0(undefined8 param_1,undefined4 param_2,longlong param_3)

{
  longlong *plVar1;
  int iVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  int *_Dst;
  undefined8 *puVar8;
  int *piVar9;
  longlong lVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_5a8 [32];
  undefined8 *local_588;
  undefined8 *local_580;
  longlong local_578;
  longlong *local_570;
  longlong local_568;
  longlong *local_560;
  int *local_558;
  longlong local_548;
  longlong *local_540;
  longlong local_538;
  longlong *local_530;
  undefined8 local_528;
  undefined1 local_520;
  undefined7 uStack_51f;
  undefined8 local_510;
  ulonglong local_508;
  undefined1 local_500;
  undefined7 uStack_4ff;
  undefined8 local_4f0;
  ulonglong local_4e8;
  void *local_4e0 [3];
  ulonglong local_4c8;
  void *local_4c0 [3];
  ulonglong local_4a8;
  void *local_4a0 [3];
  ulonglong local_488;
  void *local_480 [3];
  ulonglong local_468;
  void *local_460 [3];
  ulonglong local_448;
  char local_438 [1024];
  ulonglong local_38;
  
  local_528 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_5a8;
  if (param_3 == 0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_588 = (undefined8 *)CONCAT44(local_588._4_4_,0x1550);
      FUN_180015b40(uVar7,4,"[%s@%d] Invalid param, data is null","CControlDelegate::ImportNodeData"
                   );
    }
    return -0x1fffffff;
  }
  lVar12 = 0;
  local_558 = (int *)0x0;
  local_438[0] = '\0';
  memset(local_438 + 1,0,0x3ff);
  _Dst = operator_new(0x61198);
  local_558 = _Dst;
  memset(_Dst,0,0x61198);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_538,param_2);
  plVar3 = local_530;
  if (local_538 == 0) {
    if (local_530 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_530 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_530)(local_530);
        LOCK();
        piVar9 = (int *)((longlong)plVar3 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*local_530 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_548,param_2);
    plVar3 = local_540;
    if (local_548 == 0) {
      if (local_540 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_540 + 1;
        lVar11 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar11 == 1) {
          (**(code **)*local_540)(local_540);
          LOCK();
          piVar9 = (int *)((longlong)plVar3 + 0xc);
          iVar6 = *piVar9;
          *piVar9 = *piVar9 + -1;
          UNLOCK();
          if (iVar6 == 1) {
            (**(code **)(*local_540 + 8))();
          }
        }
      }
      iVar6 = -0x1fffffff;
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        local_580 = (undefined8 *)CONCAT44(local_580._4_4_,param_2);
        local_588 = (undefined8 *)CONCAT44(local_588._4_4_,0x15a0);
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid node id %d","CControlDelegate::ImportNodeData");
      }
      goto LAB_18005dc2a;
    }
    if (local_540 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_540 + 1;
      lVar11 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar11 == 1) {
        (**(code **)*local_540)(local_540);
        LOCK();
        piVar9 = (int *)((longlong)plVar3 + 0xc);
        iVar6 = *piVar9;
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (iVar6 == 1) {
          (**(code **)(*local_540 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_578,param_2);
    if (local_578 == 0) {
      iVar6 = -0x1ffffcde;
    }
    else {
      local_588 = (undefined8 *)FUN_18001ec90(local_578,local_460);
      if (0xf < (ulonglong)local_588[3]) {
        local_588 = (undefined8 *)*local_588;
      }
      sprintf_s(local_438,0x400,"[Group(%d, %s)]: ");
      if (0xf < local_448) {
        operator_delete(local_460[0]);
      }
      local_508 = 0xf;
      local_510 = 0;
      local_520 = 0;
      lVar11 = lVar12;
      if (local_438[0] != '\0') {
        lVar10 = -1;
        do {
          lVar4 = lVar10 + 1;
          lVar11 = lVar10 + 1;
          lVar10 = lVar10 + 1;
        } while (local_438[lVar4] != '\0');
      }
      FUN_180006300(&local_520,local_438,lVar11);
      local_588 = (undefined8 *)&local_520;
      iVar6 = FUN_18005ed80();
      if (0xf < local_508) {
        operator_delete((void *)CONCAT71(uStack_51f,local_520));
      }
      if (iVar6 == 0) {
        puVar8 = (undefined8 *)FUN_18008fc30();
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        *(undefined8 **)(_Dst + 0x18436) = puVar8;
        iVar6 = FUN_1800a4040(local_578,_Dst);
        if ((iVar6 != 0) && (cVar5 = FUN_18001dbc0(4), cVar5 != '\0')) {
          local_580 = (undefined8 *)FUN_18008f870(local_4a0,iVar6);
          if (0xf < (ulonglong)local_580[3]) {
            local_580 = (undefined8 *)*local_580;
          }
          uVar7 = FUN_18001db50();
          local_588 = (undefined8 *)CONCAT44(local_588._4_4_,0x1599);
          FUN_180015b40(uVar7,4,"[%s@%d] Call #LoadModuleData# failed, error code=%s",
                        "CControlDelegate::ImportNodeData");
          if (0xf < local_488) {
            operator_delete(local_4a0[0]);
          }
        }
      }
    }
    plVar3 = local_570;
    if (local_570 == (longlong *)0x0) goto LAB_18005dc2a;
    LOCK();
    plVar1 = local_570 + 1;
    lVar11 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar11 != 1) goto LAB_18005dc2a;
    (**(code **)*local_570)(local_570);
    LOCK();
    piVar9 = (int *)((longlong)plVar3 + 0xc);
    iVar2 = *piVar9;
    *piVar9 = *piVar9 + -1;
    UNLOCK();
    local_560 = local_570;
  }
  else {
    if (local_530 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_530 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_530)(local_530);
        LOCK();
        piVar9 = (int *)((longlong)plVar3 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*local_530 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010aa90(&DAT_1802b2890,&local_568,param_2);
    if (local_568 == 0) {
      iVar6 = -0x1ffffcfe;
    }
    else {
      local_588 = (undefined8 *)FUN_18001ec50(local_568,local_4e0);
      if (0xf < (ulonglong)local_588[3]) {
        local_588 = (undefined8 *)*local_588;
      }
      sprintf_s(local_438,0x400,"[Module(%d, %s)]: ");
      if (0xf < local_4c8) {
        operator_delete(local_4e0[0]);
      }
      local_4e8 = 0xf;
      local_4f0 = 0;
      local_500 = 0;
      lVar11 = lVar12;
      if (local_438[0] != '\0') {
        lVar10 = -1;
        do {
          lVar4 = lVar10 + 1;
          lVar11 = lVar10 + 1;
          lVar10 = lVar10 + 1;
        } while (local_438[lVar4] != '\0');
      }
      FUN_180006300(&local_500,local_438,lVar11);
      local_588 = (undefined8 *)&local_500;
      iVar6 = FUN_18005ed80();
      if (0xf < local_4e8) {
        operator_delete((void *)CONCAT71(uStack_4ff,local_500));
      }
      if (iVar6 == 0) {
        puVar8 = (undefined8 *)FUN_18008fc30();
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        *(undefined8 **)(_Dst + 0x18436) = puVar8;
        plVar3 = *(longlong **)(local_568 + 0x128);
        if (plVar3 == (longlong *)0x0) {
          iVar6 = -0x1ffffce8;
        }
        else {
          local_558 = (int *)(local_568 + 0x140);
          LOCK();
          *local_558 = *local_558 + 1;
          UNLOCK();
          iVar6 = (**(code **)(*plVar3 + 0x30))(plVar3,_Dst);
          LOCK();
          *local_558 = *local_558 + -1;
          UNLOCK();
        }
        if (((iVar6 != 0) && (iVar6 != -0x1fffffe7)) && (cVar5 = FUN_18001dbc0(4), cVar5 != '\0')) {
          local_580 = (undefined8 *)FUN_18008f870(local_480,iVar6);
          if (0xf < (ulonglong)local_580[3]) {
            local_580 = (undefined8 *)*local_580;
          }
          uVar7 = FUN_18001db50();
          local_588 = (undefined8 *)CONCAT44(local_588._4_4_,0x1580);
          FUN_180015b40(uVar7,4,
                        "[%s@%d] Call #LoadModuleData#  interface in user module, but it returns error, code=%s"
                        ,"CControlDelegate::ImportNodeData");
          if (0xf < local_468) {
            operator_delete(local_480[0]);
          }
        }
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          local_580 = (undefined8 *)FUN_18008f870(local_4c0,iVar6);
          if (0xf < (ulonglong)local_580[3]) {
            local_580 = (undefined8 *)*local_580;
          }
          uVar7 = FUN_18001db50();
          local_588 = (undefined8 *)CONCAT44(local_588._4_4_,0x1579);
          FUN_180015b40(uVar7,4,"[%s@%d] ImportModuleDataFromMem failed, error code=%s",
                        "CControlDelegate::ImportNodeData");
          if (0xf < local_4a8) {
            operator_delete(local_4c0[0]);
          }
        }
      }
    }
    plVar3 = local_560;
    if (local_560 == (longlong *)0x0) goto LAB_18005dc2a;
    LOCK();
    plVar1 = local_560 + 1;
    lVar11 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar11 != 1) goto LAB_18005dc2a;
    (**(code **)*local_560)(local_560);
    LOCK();
    piVar9 = (int *)((longlong)plVar3 + 0xc);
    iVar2 = *piVar9;
    *piVar9 = *piVar9 + -1;
    UNLOCK();
  }
  if (iVar2 == 1) {
    (**(code **)(*local_560 + 8))();
  }
LAB_18005dc2a:
  if (_Dst != (int *)0x0) {
    if ((_Dst[0x16122] == 1) && (iVar2 = _Dst[0x16124], 0 < (longlong)iVar2)) {
      piVar9 = _Dst + 0x16168;
      do {
        if (0x7f < lVar12) break;
        operator_delete(*(void **)piVar9);
        lVar12 = lVar12 + 1;
        piVar9 = piVar9 + 0x46;
      } while (lVar12 < iVar2);
    }
    operator_delete(_Dst);
  }
  return iVar6;
}

