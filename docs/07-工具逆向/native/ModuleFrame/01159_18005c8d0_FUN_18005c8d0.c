
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018005cab3) */
/* WARNING: Removing unreachable block (ram,0x00018005cabe) */
/* WARNING: Removing unreachable block (ram,0x00018005cad1) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18005c8d0(undefined8 param_1,longlong *param_2,undefined8 param_3,HANDLE param_4,
                 HANDLE param_5,int *param_6,int param_7,int *param_8,undefined4 param_9)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  BOOL BVar8;
  void *_Dst;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined4 uVar11;
  longlong lVar12;
  longlong lVar13;
  longlong lVar14;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_598 [32];
  longlong *local_578;
  char *local_570;
  undefined8 *local_568;
  longlong *local_558;
  undefined8 local_550;
  undefined4 local_548;
  HANDLE local_540;
  longlong lStack_538;
  int *local_530;
  int *local_528;
  HANDLE local_520;
  HANDLE local_518;
  void *local_510;
  undefined8 local_508;
  undefined8 local_500;
  longlong *local_4f8;
  undefined8 local_4f0;
  longlong local_4e8 [2];
  undefined8 local_4d8;
  ulonglong local_4d0;
  void *local_4c8 [3];
  ulonglong local_4b0;
  void *local_4a8 [3];
  ulonglong local_490;
  void *local_488 [3];
  ulonglong local_470;
  void *local_468 [3];
  ulonglong local_450;
  char local_448 [1024];
  ulonglong local_48;
  
  local_4f0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_598;
  local_518 = param_5;
  local_528 = param_6;
  local_530 = param_8;
  local_548 = param_9;
  local_448[0] = '\0';
  local_558 = param_2;
  local_550 = param_1;
  local_540 = param_4;
  local_520 = param_4;
  local_508 = param_1;
  local_500 = param_3;
  local_4f8 = param_2;
  memset(local_448 + 1,0,0x3ff);
  local_578 = (longlong *)FUN_18001ec90(*param_2,local_4c8);
  if (0xf < (ulonglong)local_578[3]) {
    local_578 = (longlong *)*local_578;
  }
  sprintf_s(local_448,0x400,"[Group(%d, %s)]: ");
  if (0xf < local_4b0) {
    operator_delete(local_4c8[0]);
  }
  lVar12 = 0;
  *param_8 = 0;
  local_510 = (void *)0x0;
  if (((param_4 == (HANDLE)0x0) || (param_5 == (HANDLE)0x0)) || (param_6 == (int *)0x0)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18001db50();
      local_570 = local_448;
      local_578 = (longlong *)CONCAT44(local_578._4_4_,0x14cc);
      FUN_180015b40(uVar9,4,"[%s@%d] %s Invalid parameters","CControlDelegate::LoadGroupData");
    }
    *param_8 = -0x1fffffff;
  }
  else {
    _Dst = operator_new(0x61198);
    local_510 = _Dst;
    memset(_Dst,0,0x61198);
    local_4d0 = 0xf;
    local_4d8 = 0;
    local_4e8[0]._0_1_ = 0;
    lVar14 = lVar12;
    if (local_448[0] != '\0') {
      lVar13 = -1;
      do {
        lVar5 = lVar13 + 1;
        lVar14 = lVar13 + 1;
        lVar13 = lVar13 + 1;
      } while (local_448[lVar5] != '\0');
    }
    FUN_180006300(local_4e8,local_448,lVar14);
    lStack_538 = param_2[1];
    local_540 = (HANDLE)*param_2;
    if (lStack_538 != 0) {
      LOCK();
      *(int *)(lStack_538 + 8) = *(int *)(lStack_538 + 8) + 1;
      UNLOCK();
    }
    uVar11 = local_548;
    local_570 = (char *)FUN_1800615c0(local_550);
    local_568 = (undefined8 *)CONCAT44(local_568._4_4_,uVar11);
    local_578 = local_4e8;
    iVar7 = FUN_18005cf40(extraout_XMM0_Da,&local_540,local_500,_Dst);
    *param_8 = iVar7;
    if (0xf < local_4d0) {
      operator_delete((void *)CONCAT71(local_4e8[0]._1_7_,(undefined1)local_4e8[0]));
    }
    if (*param_8 == 0) {
      if ((DAT_1802b4580 & 1) == 0) {
        DAT_1802b4580 = DAT_1802b4580 | 1;
        DAT_1802b45a0 = 0xf;
        _DAT_1802b4598 = 0;
        DAT_1802b4588._0_1_ = 0;
        FUN_180006300(&DAT_1802b4588,&DAT_18021cf35,0);
        atexit(FUN_180203600);
      }
      puVar10 = &DAT_1802b4588;
      if (0xf < DAT_1802b45a0) {
        puVar10 = (undefined8 *)CONCAT71(DAT_1802b4588._1_7_,(undefined1)DAT_1802b4588);
      }
      *(undefined8 **)((longlong)_Dst + 0x610d8) = puVar10;
      iVar7 = FUN_1800a4040(*local_558,_Dst);
      *param_8 = iVar7;
      if ((iVar7 != 0) && (cVar6 = FUN_18001dbc0(4), cVar6 != '\0')) {
        puVar10 = (undefined8 *)FUN_18008f870(local_468,*param_8);
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        uVar9 = FUN_18001db50();
        local_570 = local_448;
        local_578 = (longlong *)CONCAT44(local_578._4_4_,0x14e9);
        local_568 = puVar10;
        FUN_180015b40(uVar9,4,"[%s@%d] %s Call #LoadModuleData# failed, error code=%s",
                      "CControlDelegate::LoadGroupData");
        if (0xf < local_450) {
          operator_delete(local_468[0]);
        }
      }
    }
    else {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18001db50();
        local_570 = local_448;
        local_578 = (longlong *)CONCAT44(local_578._4_4_,0x14e1);
        FUN_180015b40(uVar9,4,"[%s@%d] %s Prepare module data failed",
                      "CControlDelegate::LoadGroupData");
      }
    }
    if (_Dst != (void *)0x0) {
      if ((*(int *)((longlong)_Dst + 0x58488) == 1) &&
         (iVar7 = *(int *)((longlong)_Dst + 0x58490), 0 < (longlong)iVar7)) {
        puVar10 = (undefined8 *)((longlong)_Dst + 0x585a0);
        do {
          if (0x7f < lVar12) break;
          operator_delete((void *)*puVar10);
          lVar12 = lVar12 + 1;
          puVar10 = puVar10 + 0x23;
        } while (lVar12 < iVar7);
      }
      operator_delete(_Dst);
    }
    if (*param_8 == 0) goto LAB_18005cd98;
  }
  BVar8 = SetEvent(local_518);
  if (BVar8 == 0) {
    GetLastError();
  }
LAB_18005cd98:
  LOCK();
  iVar7 = *local_528;
  *local_528 = *local_528 + 1;
  UNLOCK();
  if ((iVar7 + 1 == param_7) && (BVar8 = SetEvent(local_520), BVar8 == 0)) {
    GetLastError();
  }
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    puVar10 = (undefined8 *)FUN_18008f870(local_4a8,*param_8);
    if (0xf < (ulonglong)puVar10[3]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = 0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    local_570 = local_448;
    local_578 = (longlong *)CONCAT44(local_578._4_4_,0x1509);
    local_568 = puVar10;
    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Load module data finished, error code=%s",
                  "CControlDelegate::LoadGroupData");
    if (0xf < local_490) {
      operator_delete(local_4a8[0]);
    }
  }
  uVar9 = FUN_1800dab80(local_488,&DAT_1802228f8);
  plVar4 = local_558;
  FUN_18004ed40(local_550,uVar9,*(undefined4 *)(*local_558 + 0x2c),*param_8);
  if (0xf < local_470) {
    operator_delete(local_488[0]);
  }
  iVar7 = *param_8;
  plVar4 = (longlong *)plVar4[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar4 + 1;
    lVar12 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar12 == 1) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      iVar3 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar3 == 1) {
        (**(code **)(*plVar4 + 8))(plVar4);
      }
    }
  }
  return iVar7;
}

