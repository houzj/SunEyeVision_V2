
undefined8 FUN_180124830(undefined8 param_1,int *param_2,undefined1 param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  longlong local_20;
  longlong *local_18;
  
  if (param_2 == (int *)0x0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18001db50();
      FUN_180015b40(uVar6,4,"[%s@%d] Param value is null","CUserModuleDelegate::EnableForceProcess",
                    0x7b1);
    }
    uVar6 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar3 = *param_2;
    if (iVar3 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar6 = FUN_18001db50();
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::EnableForceProcess",0x7b8);
      }
      uVar6 = 0xe0000006;
    }
    else {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_18010aa90(&DAT_1802b2890,&local_20,iVar3);
      if (local_20 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar6 = FUN_18001db50();
          FUN_180015b40(uVar6,4,"[%s@%d] Can not find any module from the module Id %d",
                        "CUserModuleDelegate::EnableForceProcess",0x7bf,iVar3);
        }
        uVar6 = 0xe0000302;
      }
      else {
        *(undefined1 *)(local_20 + 0x78) = param_3;
        uVar6 = 0;
      }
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
    }
  }
  return uVar6;
}

