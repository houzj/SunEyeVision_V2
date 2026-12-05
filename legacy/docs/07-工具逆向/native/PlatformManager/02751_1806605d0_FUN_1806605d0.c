
undefined8 *
FUN_1806605d0(longlong *param_1,undefined8 *param_2,longlong *param_3,int *param_4,
             undefined8 param_5)

{
  char cVar1;
  int iVar2;
  int iVar3;
  longlong *plVar4;
  int iVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined1 auStack_20 [24];
  
  if (param_1[1] == 0) {
    FUN_180660e70(param_1,param_2,1,*param_1,param_4,param_5,0xfffffffffffffffe);
  }
  else {
    plVar4 = (longlong *)*param_1;
    if (param_3 == (longlong *)*plVar4) {
      if (*param_4 < (int)param_3[4]) {
        FUN_180660e70(param_1,param_2,1,param_3,param_4,param_5,0xfffffffffffffffe);
        return param_2;
      }
    }
    else if (param_3 == plVar4) {
      if (*(int *)(plVar4[2] + 0x20) < *param_4) {
        FUN_180660e70(param_1,param_2,0,plVar4[2],param_4,param_5,0xfffffffffffffffe);
        return param_2;
      }
    }
    else {
      iVar2 = *param_4;
      iVar3 = (int)param_3[4];
      iVar5 = iVar3 - iVar2;
      if (iVar2 < iVar3) {
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar9 = (longlong *)*param_3;
          if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
            cVar1 = *(char *)(plVar9[2] + 0x19);
            plVar6 = (longlong *)plVar9[2];
            while (cVar1 == '\0') {
              cVar1 = *(char *)(plVar6[2] + 0x19);
              plVar9 = plVar6;
              plVar6 = (longlong *)plVar6[2];
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar6 = (longlong *)param_3[1];
            plVar9 = param_3;
            while ((plVar7 = plVar6, cVar1 == '\0' && (plVar9 == (longlong *)*plVar7))) {
              cVar1 = *(char *)(plVar7[1] + 0x19);
              plVar6 = (longlong *)plVar7[1];
              plVar9 = plVar7;
            }
            if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
              plVar9 = plVar7;
            }
          }
        }
        else {
          plVar9 = (longlong *)param_3[2];
        }
        if ((int)plVar9[4] < iVar2) {
          if (*(char *)(plVar9[2] + 0x19) != '\0') {
            FUN_180660e70(param_1,param_2,0,plVar9,param_4,param_5,0xfffffffffffffffe);
            return param_2;
          }
          FUN_180660e70(param_1,param_2,1,param_3,param_4,param_5,0xfffffffffffffffe);
          return param_2;
        }
        iVar3 = (int)param_3[4];
        iVar5 = iVar3 - iVar2;
      }
      if (SBORROW4(iVar3,iVar2) != iVar5 < 0) {
        plVar9 = param_3;
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar9 = (longlong *)param_3[2];
          if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar9 + 0x19);
            plVar6 = (longlong *)*plVar9;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar6 + 0x19);
              plVar9 = plVar6;
              plVar6 = (longlong *)*plVar6;
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar7 = (longlong *)param_3[1];
            plVar6 = param_3;
            while ((plVar9 = plVar7, cVar1 == '\0' && (plVar6 == (longlong *)plVar9[2]))) {
              cVar1 = *(char *)(plVar9[1] + 0x19);
              plVar7 = (longlong *)plVar9[1];
              plVar6 = plVar9;
            }
          }
        }
        if ((plVar9 == plVar4) || (iVar2 < (int)plVar9[4])) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_180660e70(param_1,param_2,0,param_3,param_4,param_5,0xfffffffffffffffe);
            return param_2;
          }
          FUN_180660e70(param_1,param_2,1,plVar9,param_4,param_5,0xfffffffffffffffe);
          return param_2;
        }
      }
    }
    puVar8 = (undefined8 *)FUN_180661140(param_1,auStack_20,0,param_4,param_5);
    *param_2 = *puVar8;
  }
  return param_2;
}

