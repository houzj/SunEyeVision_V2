
undefined4
FUN_180098a70(undefined8 param_1,undefined4 param_2,undefined8 *param_3,int param_4,
             undefined8 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong local_30;
  longlong *local_28;
  
  if (((param_4 == 0) && (iVar5 = FUN_18009a900(), iVar5 != 0)) &&
     (cVar4 = FUN_18001dbc0(4), cVar4 != '\0')) {
    puVar8 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar8 = (undefined8 *)*param_3;
    }
    uVar7 = FUN_18001db50();
    FUN_180015b40(uVar7,4,"[%s@%d] ##[Global %d]## float field name[%s] clear fail, return %x",
                  "CGlobalVarBindingHandler::SetGlobalVarDouble",0x494,param_2,puVar8,iVar5);
  }
  FUN_1801e5810(&DAT_1802b2208);
  if ((DAT_1802b3b48 & 1) == 0) {
    DAT_1802b3b48 = DAT_1802b3b48 | 1;
    FUN_1800c92a0(&DAT_1802b3b50);
    atexit((_func_5014 *)&LAB_180202f20);
  }
  FUN_1800cb190(&DAT_1802b3b50,&local_30,param_2);
  plVar3 = local_28;
  if (local_30 == 0) {
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_28 + 8))();
        }
      }
    }
    uVar6 = 0xe0000003;
  }
  else {
    uVar6 = FUN_1800f4ca0(local_30,param_3,param_4,param_5);
    plVar3 = local_28;
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_28 + 8))();
        }
      }
    }
  }
  FUN_1801e5770(&DAT_1802b2208);
  return uVar6;
}

