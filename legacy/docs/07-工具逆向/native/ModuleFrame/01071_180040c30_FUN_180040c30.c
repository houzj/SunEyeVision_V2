
undefined8 FUN_180040c30(undefined8 param_1,undefined4 param_2,undefined1 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  longlong local_20;
  longlong *local_18;
  
  if (param_3 == (undefined1 *)0x0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18001db50();
      FUN_180015b40(uVar5,4,"[%s@%d] param value is null","CControlDelegate::GetModuleState",0x122);
    }
    uVar5 = 0xe0000001;
  }
  else {
    memset(param_3,0,0x100);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010ab20(&DAT_1802b2890,&local_20,param_2);
    if (local_20 == 0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Did not find the module node, moduleId=%d",
                      "CControlDelegate::GetModuleState",299,param_2);
      }
      uVar5 = 0xe0000302;
    }
    else {
      *param_3 = *(undefined1 *)(local_20 + 0x82);
      param_3[1] = *(undefined1 *)(local_20 + 0x80);
      uVar5 = 0;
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
  }
  return uVar5;
}

