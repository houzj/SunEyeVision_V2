
undefined8 *
FUN_180091f80(longlong *param_1,undefined8 *param_2,longlong *param_3,ulonglong *param_4,
             undefined8 param_5)

{
  char cVar1;
  longlong *plVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  undefined1 local_20 [24];
  
  if (param_1[1] == 0) {
    FUN_180085b00(param_1,param_2,1,*param_1);
  }
  else {
    plVar2 = (longlong *)*param_1;
    if (param_3 == (longlong *)*plVar2) {
      if (*param_4 < (ulonglong)param_3[4]) {
        FUN_180085b00(param_1,param_2,1,param_3);
        return param_2;
      }
    }
    else if (param_3 == plVar2) {
      if (*(ulonglong *)(plVar2[2] + 0x20) < *param_4) {
        FUN_180085b00(param_1,param_2,0);
        return param_2;
      }
    }
    else {
      uVar3 = *param_4;
      if (uVar3 < (ulonglong)param_3[4]) {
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
        if ((ulonglong)plVar7[4] < uVar3) {
          if (*(char *)(plVar7[2] + 0x19) != '\0') {
            FUN_180085b00(param_1,param_2,0);
            return param_2;
          }
          FUN_180085b00(param_1,param_2,1,param_3);
          return param_2;
        }
      }
      if ((ulonglong)param_3[4] < uVar3) {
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
        if ((plVar7 == plVar2) || (uVar3 < (ulonglong)plVar7[4])) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_180085b00(param_1,param_2,0,param_3);
            return param_2;
          }
          FUN_180085b00(param_1,param_2,1);
          return param_2;
        }
      }
    }
    puVar6 = (undefined8 *)FUN_1800924c0(param_1,local_20,param_3,param_4,param_5);
    *param_2 = *puVar6;
  }
  return param_2;
}

