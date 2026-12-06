
undefined8 FUN_180045610(ulonglong param_1,undefined4 param_2,int *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  ulonglong *puVar5;
  int *piVar6;
  ulonglong local_res8;
  int local_res20 [2];
  int local_38 [2];
  int local_30 [2];
  undefined8 local_28;
  longlong local_20;
  longlong *local_18;
  
  local_28 = 0xfffffffffffffffe;
  local_res8 = param_1;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_20,param_2);
  if (local_20 == 0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,
                    "[%s@%d] Set procedure running parameters, but did not find the procedure, id = %d"
                    ,"CControlDelegate::SetProcedureRunningParam",0x527,param_2);
    }
    uVar4 = 0xe0000316;
  }
  else {
    uVar4 = 0;
    if (param_3[2] == 0) {
      local_res20[0] = *param_3;
      local_res8 = local_res8 & 0xffffffff00000000;
      puVar5 = &local_res8;
      if (-1 < *param_3) {
        puVar5 = (ulonglong *)local_res20;
      }
      *(int *)(local_20 + 0x78) = (int)*puVar5;
      *(bool *)(local_20 + 0x114) = *(char *)((longlong)param_3 + 5) != '\0';
    }
    else {
      if ((param_3[2] & 1U) != 0) {
        local_30[0] = *param_3;
        local_38[0] = 0;
        piVar6 = local_38;
        if (-1 < *param_3) {
          piVar6 = local_30;
        }
        *(int *)(local_20 + 0x78) = *piVar6;
      }
      if ((*(byte *)(param_3 + 2) & 4) != 0) {
        *(bool *)(local_20 + 0x114) = *(char *)((longlong)param_3 + 5) != '\0';
      }
      if ((*(byte *)(param_3 + 2) & 8) == 0) goto LAB_180045739;
    }
    *(int *)(local_20 + 0x170) = param_3[3];
  }
LAB_180045739:
  plVar2 = local_18;
  if (local_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar6 = (int *)((longlong)plVar2 + 0xc);
      *piVar6 = *piVar6 + -1;
      UNLOCK();
      if (*piVar6 == 0) {
        (**(code **)(*local_18 + 8))();
      }
    }
  }
  return uVar4;
}

