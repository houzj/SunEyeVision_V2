
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800de510(longlong param_1,int param_2,float param_3,undefined4 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  double dVar4;
  longlong lVar5;
  char cVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  double *pdVar9;
  longlong lVar10;
  bool bVar11;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_5c8 [32];
  double *local_5a8;
  double *local_5a0;
  undefined8 *local_598;
  double local_590;
  undefined4 local_588;
  undefined4 local_580;
  undefined8 local_578;
  undefined4 local_570;
  longlong local_568;
  undefined8 local_558;
  undefined1 local_550 [8];
  longlong *local_548;
  undefined1 local_540;
  undefined7 uStack_53f;
  undefined8 local_530;
  ulonglong local_528;
  void *local_520 [3];
  ulonglong local_508;
  undefined4 local_4f8;
  int local_4f4;
  float local_4f0;
  undefined4 local_4ec;
  undefined4 local_4e8;
  undefined4 local_4e4;
  char local_4e0 [120];
  char local_468 [1024];
  ulonglong local_68;
  
  local_558 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_5c8;
  memset(&local_4f4,0,0x8c);
  local_4f8 = *(undefined4 *)(param_1 + 0x50);
  local_4ec = *(undefined4 *)(param_1 + 0xe0);
  local_4f4 = param_2;
  local_4f0 = param_3;
  local_4e8 = param_4;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  local_4e4 = DAT_1802b29e0;
  if (*(int *)(param_1 + 0x50) != 100000) {
    local_4e4 = ((_IMAGE_RUNTIME_FUNCTION_ENTRY *)
                ((longlong)&_IMAGE_RUNTIME_FUNCTION_ENTRY_1802bd5bc +
                (longlong)*(int *)(param_1 + 0x50) * -4))->BeginAddress;
  }
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    local_598 = (undefined8 *)FUN_1800de910(extraout_XMM0_Da,local_520,param_2);
    local_568 = param_1 + 0xa8;
    if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
      local_568 = *(longlong *)local_568;
    }
    if (0xf < (ulonglong)local_598[3]) {
      local_598 = (undefined8 *)*local_598;
    }
    uVar7 = FUN_18001db50();
    local_570 = local_4e4;
    local_578 = *(undefined8 *)(param_1 + 0x198);
    local_580 = *(undefined4 *)(param_1 + 0xe0);
    local_5a0 = (double *)CONCAT44(local_5a0._4_4_,*(undefined4 *)(param_1 + 0x50));
    local_5a8 = (double *)CONCAT44(local_5a8._4_4_,0x24d);
    local_590 = (double)param_3;
    local_588 = param_4;
    FUN_180015b40(uVar7,2,
                  "[%s@%d] Report procedure status, id=%d, status=%s, time=%.3f, stopAction=%d, executeCount=%d, cache=%d, status=%d, triggerCmd=%s"
                  ,"CProcedure::ReportProcedureStatus");
    if (0xf < local_508) {
      operator_delete(local_520[0]);
    }
  }
  *(int *)(param_1 + 0x110) = param_2;
  pdVar9 = (double *)(param_1 + 0xa8);
  local_5a8 = pdVar9;
  if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
    local_5a8 = (double *)*pdVar9;
  }
  _snprintf_s(local_4e0,0x10,0xffffffffffffffff,"%s");
  if (param_2 == 2) {
    local_468[0] = '\0';
    memset(local_468 + 1,0,0x3ff);
    if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
      pdVar9 = (double *)*pdVar9;
    }
    local_5a8 = (double *)CONCAT44(local_5a8._4_4_,*(undefined4 *)(param_1 + 0xe0));
    local_5a0 = pdVar9;
    sprintf_s(local_468,0x3ff,"%d-0-1-%d-ABCDEFGHIJKLMNOP-\t%s");
    local_528 = 0xf;
    local_530 = 0;
    local_540 = 0;
    if (local_468[0] != '\0') {
      lVar10 = -1;
      do {
        lVar5 = lVar10 + 1;
        lVar10 = lVar10 + 1;
      } while (local_468[lVar5] != '\0');
    }
    FUN_180006300(&local_540,local_468);
    puVar8 = (undefined8 *)FUN_1800d3740(local_550);
    FUN_1800d3b10(*puVar8,*(undefined4 *)(param_1 + 0x50),*(undefined8 *)(param_1 + 0x198),
                  &local_540);
    if (local_548 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_548 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_548)(local_548);
        LOCK();
        piVar2 = (int *)((longlong)local_548 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_548 + 8))(local_548);
        }
      }
    }
    if (0xf < local_528) {
      operator_delete((void *)CONCAT71(uStack_53f,local_540));
    }
  }
  else {
    if (param_2 == 1) {
      dVar4 = (double)FUN_18008f940();
      pdVar9 = (double *)((dVar4 - *(double *)(param_1 + 0x178)) - (double)param_3);
      if ((_DAT_18023a718 < (double)pdVar9) && (cVar6 = FUN_18001dbc0(3), cVar6 != '\0')) {
        uVar7 = FUN_18001db50();
        local_5a8 = (double *)CONCAT44(local_5a8._4_4_,0x260);
        local_5a0 = pdVar9;
        FUN_180015b40(uVar7,3,"[%s@%d] Call back func use %lfms","CProcedure::ReportProcedureStatus"
                     );
      }
    }
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(6,&local_4f8,DAT_1802b2180);
    }
    if (param_2 == 3) {
      if ((DAT_1802b22c0 & 1) == 0) {
        DAT_1802b22c0 = DAT_1802b22c0 | 1;
        FUN_18003fe10();
        atexit(thunk_FUN_180040190);
      }
      LOCK();
      iVar3 = DAT_1802b26c8 + -1;
      UNLOCK();
      bVar11 = DAT_1802b26c8 == 1;
      DAT_1802b26c8 = iVar3;
      if (bVar11) {
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          uVar7 = FUN_18001db50();
          local_5a8 = (double *)CONCAT44(local_5a8._4_4_,0x2050);
          FUN_180015b40(uVar7,2,"[%s@%d] all procedure finish",
                        "CControlDelegate::DecrementProcedureCount");
        }
        if (PTR_FUN_1802a6258 != (undefined *)0x0) {
          (*(code *)PTR_FUN_1802a6258)(0x12,&DAT_18021cf35,DAT_1802b2180);
        }
      }
    }
  }
  FUN_18003bcf0(2,&local_4f8);
  return;
}

