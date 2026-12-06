
undefined8 *
FUN_18003c8b0(longlong *param_1,undefined8 *param_2,longlong *param_3,int *param_4,
             undefined8 param_5)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined1 local_20 [24];
  
  if (DAT_1802b21a8 == 0) {
    FUN_18003cb50(param_1,param_2,1,DAT_1802b21a0);
  }
  else {
    if (param_3 == (longlong *)*DAT_1802b21a0) {
      if (*param_4 < (int)param_3[4]) {
        FUN_18003cb50(param_1,param_2,1,param_3);
        return param_2;
      }
    }
    else if (param_3 == DAT_1802b21a0) {
      if (*(int *)(DAT_1802b21a0[2] + 0x20) < *param_4) {
        FUN_18003cb50(param_1,param_2,0);
        return param_2;
      }
    }
    else {
      iVar2 = *param_4;
      if (iVar2 < (int)param_3[4]) {
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar6 = (longlong *)*param_3;
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar1 = *(char *)(plVar6[2] + 0x19);
            plVar3 = (longlong *)plVar6[2];
            while (cVar1 == '\0') {
              cVar1 = *(char *)(plVar3[2] + 0x19);
              plVar6 = plVar3;
              plVar3 = (longlong *)plVar3[2];
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar3 = (longlong *)param_3[1];
            plVar6 = param_3;
            while ((param_1 = plVar3, cVar1 == '\0' && (plVar6 == (longlong *)*param_1))) {
              cVar1 = *(char *)(param_1[1] + 0x19);
              plVar3 = (longlong *)param_1[1];
              plVar6 = param_1;
            }
            if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
              plVar6 = param_1;
            }
          }
        }
        else {
          plVar6 = (longlong *)param_3[2];
        }
        if ((int)plVar6[4] < iVar2) {
          if (*(char *)(plVar6[2] + 0x19) != '\0') {
            FUN_18003cb50(param_1,param_2,0);
            return param_2;
          }
          FUN_18003cb50(param_1,param_2,1,param_3);
          return param_2;
        }
      }
      if ((int)param_3[4] < iVar2) {
        plVar6 = param_3;
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar6 = (longlong *)param_3[2];
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar6 + 0x19);
            plVar3 = (longlong *)*plVar6;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar3 + 0x19);
              plVar6 = plVar3;
              plVar3 = (longlong *)*plVar3;
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar4 = (longlong *)param_3[1];
            plVar3 = param_3;
            while ((plVar6 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar6[2]))) {
              cVar1 = *(char *)(plVar6[1] + 0x19);
              plVar4 = (longlong *)plVar6[1];
              plVar3 = plVar6;
            }
          }
        }
        if ((plVar6 == DAT_1802b21a0) || (iVar2 < (int)plVar6[4])) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_18003cb50(param_1,param_2,0,param_3);
            return param_2;
          }
          FUN_18003cb50(param_1,param_2,1);
          return param_2;
        }
      }
    }
    puVar5 = (undefined8 *)FUN_18003ce20(param_1,local_20,param_3,param_4,param_5);
    *param_2 = *puVar5;
  }
  return param_2;
}

