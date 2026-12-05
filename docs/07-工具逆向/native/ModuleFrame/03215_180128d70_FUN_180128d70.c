
int FUN_180128d70(undefined8 param_1,int *param_2,undefined4 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined4 uVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong local_20;
  longlong *local_18;
  
  if ((DAT_1802b3ac8 & 1) == 0) {
    DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
    FUN_1800b5450();
    atexit((_func_5014 *)&LAB_180202e80);
  }
  if ((param_2 == (int *)0x0) || (iVar3 = *param_2, iVar3 == -1)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Invalid module handle, can not find any module from it",
                    "CUserModuleDelegate::GetOwnerProcedureRunningPolicy",0xbaf);
    }
    iVar7 = -0x1ffffffa;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010aa90(&DAT_1802b2890,&local_20,iVar3);
    if (local_20 == 0) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18001db50();
        FUN_180015b40(uVar8,4,"[%s@%d] Can not find any module from the module Id %d",
                      "CUserModuleDelegate::GetOwnerProcedureRunningPolicy",0xbb6,iVar3);
      }
      iVar7 = -0x1ffffcfe;
    }
    else {
      uVar4 = *(undefined4 *)(local_20 + 0x28);
      if ((DAT_1802b3df8 & 1) == 0) {
        DAT_1802b3df8 = DAT_1802b3df8 | 1;
        FUN_1800eca40();
        atexit(FUN_180203140);
      }
      iVar7 = FUN_1800ed0c0(&DAT_1802b3e00,uVar4,param_3);
      if ((iVar7 == 0) && (cVar6 = FUN_18001dbc0(0), cVar6 != '\0')) {
        uVar8 = FUN_18001db50();
        FUN_180015b40(uVar8,0,"[%s@%d] Module[%d] owner procedure[%d] running policy mode: %d",
                      "CUserModuleDelegate::GetOwnerProcedureRunningPolicy",0xbbe,iVar3,uVar4,
                      *param_3);
      }
    }
    plVar5 = local_18;
    if (local_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_18)(local_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_18 + 8))();
        }
      }
    }
  }
  return iVar7;
}

