
undefined4 FUN_180043f80(undefined8 param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong local_30;
  longlong *local_28;
  longlong local_20;
  longlong *local_18;
  
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010ab20(&DAT_1802b2890,&local_20,param_2);
  if (local_20 == 0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,
                    "[%s@%d] Try to run module self, but did not find the module, moduleId=%d",
                    "CControlDelegate::RunNodeSelf",0x438,param_2);
    }
    uVar6 = 0xe0000302;
    goto LAB_180044196;
  }
  iVar3 = *(int *)(local_20 + 0x28);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_30,iVar3);
  if (local_30 == 0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,
                    "[%s@%d] Try to run module self, but did not find the procedure, procedureId=%d"
                    ,"CControlDelegate::RunNodeSelf",0x440,iVar3);
    }
    uVar6 = 0xe0000316;
  }
  else if (*(int *)(local_20 + 0x30) == 3) {
    uVar6 = FUN_1800de110(local_30,param_2,1);
  }
  else {
    if (*(int *)(local_20 + 0x30) == 5) {
      if (iVar3 == 100000) {
        uVar6 = FUN_1800de350(local_30,param_2);
        goto LAB_180044167;
      }
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        FUN_180015b40(uVar7,4,
                      "[%s@%d] Only suport global group, current group id=%d, owner procedure id=%d"
                      ,"CControlDelegate::RunNodeSelf",0x451,param_2,iVar3);
      }
    }
    else {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar6 = *(undefined4 *)(local_20 + 0x30);
        uVar7 = FUN_18001db50();
        FUN_180015b40(uVar7,4,"[%s@%d] Unsupported node type %d to run",
                      "CControlDelegate::RunNodeSelf",0x457,uVar6);
      }
    }
    uVar6 = 0xe0000007;
  }
LAB_180044167:
  plVar4 = local_28;
  if (local_28 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_28 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_28)(local_28);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_28 + 8))();
      }
    }
  }
LAB_180044196:
  plVar4 = local_18;
  if (local_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_18 + 8))();
      }
    }
  }
  return uVar6;
}

