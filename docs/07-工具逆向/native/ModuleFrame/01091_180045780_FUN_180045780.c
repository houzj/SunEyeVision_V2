
undefined4 FUN_180045780(undefined8 param_1,undefined4 param_2,undefined4 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong local_20;
  longlong *local_18;
  
  uVar7 = 0xfffffffffffffffe;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_20,param_2);
  if (local_20 == 0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18001db50();
      FUN_180015b40(uVar5,4,
                    "[%s@%d] Get procedure running parameters, but did not find the procedure, id = %d"
                    ,"CControlDelegate::GetProcedureRunningParam",0x54a,param_2,uVar7);
    }
    uVar6 = 0xe0000316;
  }
  else {
    uVar6 = 0;
    param_3[2] = 0;
    *param_3 = *(undefined4 *)(local_20 + 0x78);
    *(bool *)(param_3 + 1) = *(char *)(local_20 + 0x7c) != '\0';
    *(bool *)((longlong)param_3 + 5) = *(char *)(local_20 + 0x114) != '\0';
    param_3[3] = *(undefined4 *)(local_20 + 0x170);
  }
  plVar3 = local_18;
  if (local_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_18 + 8))();
      }
    }
  }
  return uVar6;
}

