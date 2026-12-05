
undefined8 *
FUN_18071d3b0(longlong *param_1,undefined8 *param_2,longlong *param_3,ulonglong *param_4,
             undefined8 param_5)

{
  char cVar1;
  longlong *plVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  undefined1 auStack_20 [24];
  
  if (param_1[1] == 0) {
    FUN_18071d0e0(param_1,param_2,1,*param_1,param_4,param_5,0xfffffffffffffffe);
  }
  else {
    plVar2 = (longlong *)*param_1;
    if (param_3 == (longlong *)*plVar2) {
      if (*param_4 < (ulonglong)param_3[4]) {
        FUN_18071d0e0(param_1,param_2,1,param_3,param_4,param_5,0xfffffffffffffffe);
        return param_2;
      }
    }
    else if (param_3 == plVar2) {
      if (*(ulonglong *)(plVar2[2] + 0x20) < *param_4) {
        FUN_18071d0e0(param_1,param_2,0,plVar2[2],param_4,param_5,0xfffffffffffffffe);
        return param_2;
      }
    }
    else {
      uVar3 = *param_4;
      uVar4 = param_3[4];
      if (uVar3 < uVar4) {
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar8 = (longlong *)*param_3;
          if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
            cVar1 = *(char *)(plVar8[2] + 0x19);
            plVar5 = (longlong *)plVar8[2];
            while (cVar1 == '\0') {
              cVar1 = *(char *)(plVar5[2] + 0x19);
              plVar8 = plVar5;
              plVar5 = (longlong *)plVar5[2];
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar5 = (longlong *)param_3[1];
            plVar8 = param_3;
            while ((plVar6 = plVar5, cVar1 == '\0' && (plVar8 == (longlong *)*plVar6))) {
              cVar1 = *(char *)(plVar6[1] + 0x19);
              plVar5 = (longlong *)plVar6[1];
              plVar8 = plVar6;
            }
            if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
              plVar8 = plVar6;
            }
          }
        }
        else {
          plVar8 = (longlong *)param_3[2];
        }
        if ((ulonglong)plVar8[4] < uVar3) {
          if (*(char *)(plVar8[2] + 0x19) != '\0') {
            FUN_18071d0e0(param_1,param_2,0,plVar8,param_4,param_5,0xfffffffffffffffe);
            return param_2;
          }
          FUN_18071d0e0(param_1,param_2,1,param_3,param_4,param_5,0xfffffffffffffffe);
          return param_2;
        }
        uVar4 = param_3[4];
      }
      if (uVar4 < uVar3) {
        plVar8 = param_3;
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar8 = (longlong *)param_3[2];
          if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar8 + 0x19);
            plVar5 = (longlong *)*plVar8;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar5 + 0x19);
              plVar8 = plVar5;
              plVar5 = (longlong *)*plVar5;
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar6 = (longlong *)param_3[1];
            plVar5 = param_3;
            while ((plVar8 = plVar6, cVar1 == '\0' && (plVar5 == (longlong *)plVar8[2]))) {
              cVar1 = *(char *)(plVar8[1] + 0x19);
              plVar6 = (longlong *)plVar8[1];
              plVar5 = plVar8;
            }
          }
        }
        if ((plVar8 == plVar2) || (uVar3 < (ulonglong)plVar8[4])) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_18071d0e0(param_1,param_2,0,param_3,param_4,param_5,0xfffffffffffffffe);
            return param_2;
          }
          FUN_18071d0e0(param_1,param_2,1,plVar8,param_4,param_5,0xfffffffffffffffe);
          return param_2;
        }
      }
    }
    puVar7 = (undefined8 *)FUN_18071d890(param_1,auStack_20,0,param_4,param_5);
    *param_2 = *puVar7;
  }
  return param_2;
}

