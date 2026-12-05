
undefined8 *
FUN_1800d7b40(longlong *param_1,undefined8 *param_2,longlong *param_3,int *param_4,
             undefined8 param_5)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  undefined1 local_20 [24];
  
  if (param_1[1] == 0) {
    FUN_180073d40(param_1,param_2,1,*param_1);
  }
  else {
    plVar3 = (longlong *)*param_1;
    if (param_3 == (longlong *)*plVar3) {
      if ((*param_4 < (int)param_3[4]) ||
         ((*param_4 <= (int)param_3[4] && (*(ulonglong *)(param_4 + 2) < (ulonglong)param_3[5])))) {
        FUN_180073d40(param_1,param_2,1,param_3);
        return param_2;
      }
    }
    else if (param_3 == plVar3) {
      iVar2 = *(int *)(plVar3[2] + 0x20);
      if ((iVar2 < *param_4) ||
         ((iVar2 <= *param_4 && (*(ulonglong *)(plVar3[2] + 0x28) < *(ulonglong *)(param_4 + 2)))))
      {
        FUN_180073d40(param_1,param_2,0);
        return param_2;
      }
    }
    else {
      iVar2 = *param_4;
      if ((iVar2 < (int)param_3[4]) ||
         ((iVar2 <= (int)param_3[4] && (*(ulonglong *)(param_4 + 2) < (ulonglong)param_3[5])))) {
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar7 = (longlong *)*param_3;
          if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
            cVar1 = *(char *)(plVar7[2] + 0x19);
            plVar4 = (longlong *)plVar7[2];
            while (cVar1 == '\0') {
              cVar1 = *(char *)(plVar4[2] + 0x19);
              plVar7 = plVar4;
              plVar4 = (longlong *)plVar4[2];
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar4 = (longlong *)param_3[1];
            plVar7 = param_3;
            while ((plVar5 = plVar4, cVar1 == '\0' && (plVar7 == (longlong *)*plVar5))) {
              cVar1 = *(char *)(plVar5[1] + 0x19);
              plVar4 = (longlong *)plVar5[1];
              plVar7 = plVar5;
            }
            if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
              plVar7 = plVar5;
            }
          }
        }
        else {
          plVar7 = (longlong *)param_3[2];
        }
        if (((int)plVar7[4] < iVar2) ||
           (((int)plVar7[4] <= iVar2 && ((ulonglong)plVar7[5] < *(ulonglong *)(param_4 + 2))))) {
          if (*(char *)(plVar7[2] + 0x19) != '\0') {
            FUN_180073d40(param_1,param_2,0);
            return param_2;
          }
          FUN_180073d40(param_1,param_2,1,param_3);
          return param_2;
        }
      }
      if (((int)param_3[4] < iVar2) ||
         (((int)param_3[4] <= iVar2 && ((ulonglong)param_3[5] < *(ulonglong *)(param_4 + 2))))) {
        plVar7 = param_3;
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar7 = (longlong *)param_3[2];
          if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar7 + 0x19);
            plVar4 = (longlong *)*plVar7;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar4 + 0x19);
              plVar7 = plVar4;
              plVar4 = (longlong *)*plVar4;
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar5 = (longlong *)param_3[1];
            plVar4 = param_3;
            while ((plVar7 = plVar5, cVar1 == '\0' && (plVar4 == (longlong *)plVar7[2]))) {
              cVar1 = *(char *)(plVar7[1] + 0x19);
              plVar5 = (longlong *)plVar7[1];
              plVar4 = plVar7;
            }
          }
        }
        if (((plVar7 == plVar3) || (iVar2 < (int)plVar7[4])) ||
           ((iVar2 <= (int)plVar7[4] && (*(ulonglong *)(param_4 + 2) < (ulonglong)plVar7[5])))) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_180073d40(param_1,param_2,0,param_3);
            return param_2;
          }
          FUN_180073d40(param_1,param_2,1);
          return param_2;
        }
      }
    }
    puVar6 = (undefined8 *)FUN_1800d8e20(param_1,local_20,param_3,param_4,param_5);
    *param_2 = *puVar6;
  }
  return param_2;
}

