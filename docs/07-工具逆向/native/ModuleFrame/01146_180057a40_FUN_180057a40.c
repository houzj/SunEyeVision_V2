
int FUN_180057a40(undefined8 param_1,undefined4 param_2,int *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  int *piVar6;
  int iVar7;
  longlong local_30;
  longlong *local_28;
  
  if (param_3 == (int *)0x0) {
    iVar4 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_30,param_2);
    if (local_30 == 0) {
      iVar4 = -0x1ffffcde;
    }
    else {
      iVar4 = 0;
      iVar7 = 0;
      if (0 < *param_3) {
        while (iVar7 < 0x100) {
          piVar6 = param_3 + (longlong)iVar7 * 0x161 + 1;
          cVar3 = FUN_18001dbc0(2);
          if (cVar3 != '\0') {
            uVar5 = FUN_18001db50();
            FUN_180015b40(uVar5,2,"[%s@%d] Set %s = %s","CControlDelegate::FilterSetGroupParam",
                          0x116f,piVar6,piVar6 + 0x41);
          }
          iVar4 = FUN_1800a33d0(local_30,piVar6,piVar6 + 0x41,0x400);
          if (iVar4 != 0) {
            cVar3 = FUN_18001dbc0(4);
            if (cVar3 != '\0') {
              uVar5 = FUN_18001db50();
              FUN_180015b40(uVar5,4,"[%s@%d] Error occurred, just break, paramName=%s",
                            "CControlDelegate::FilterSetGroupParam",0x1174,piVar6);
            }
            break;
          }
          iVar7 = iVar7 + 1;
          if (*param_3 <= iVar7) break;
        }
      }
    }
    plVar2 = local_28;
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar6 = (int *)((longlong)plVar2 + 0xc);
        *piVar6 = *piVar6 + -1;
        UNLOCK();
        if (*piVar6 == 0) {
          (**(code **)(*local_28 + 8))();
        }
      }
    }
  }
  return iVar4;
}

