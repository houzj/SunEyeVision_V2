
undefined8 *
FUN_1806c5550(longlong *param_1,undefined8 *param_2,longlong *param_3,undefined8 param_4,
             undefined8 param_5)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined1 auStack_30 [24];
  
  uVar7 = 0xfffffffffffffffe;
  if (param_1[1] == 0) {
    FUN_1806c4470(param_1,param_2,1,*param_1,param_4,param_5,0xfffffffffffffffe);
  }
  else {
    plVar6 = (longlong *)*param_1;
    if (param_3 == (longlong *)*plVar6) {
      iVar4 = FUN_1805b2b90(param_4,param_3 + 4);
      if (iVar4 < 0) {
        FUN_1806c4470(param_1,param_2,1,param_3,param_4,param_5,uVar7);
        return param_2;
      }
    }
    else if (param_3 == plVar6) {
      iVar4 = FUN_1805b2b90(plVar6[2] + 0x20,param_4);
      if (iVar4 < 0) {
        FUN_1806c4470(param_1,param_2,0,*(undefined8 *)(*param_1 + 0x10),param_4,param_5);
        return param_2;
      }
    }
    else {
      iVar4 = FUN_1805b2b90(param_4,param_3 + 4);
      if (iVar4 < 0) {
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar6 = (longlong *)*param_3;
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar1 = *(char *)(plVar6[2] + 0x19);
            plVar2 = (longlong *)plVar6[2];
            while (cVar1 == '\0') {
              cVar1 = *(char *)(plVar2[2] + 0x19);
              plVar6 = plVar2;
              plVar2 = (longlong *)plVar2[2];
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar2 = (longlong *)param_3[1];
            plVar6 = param_3;
            while ((plVar3 = plVar2, cVar1 == '\0' && (plVar6 == (longlong *)*plVar3))) {
              cVar1 = *(char *)(plVar3[1] + 0x19);
              plVar2 = (longlong *)plVar3[1];
              plVar6 = plVar3;
            }
            if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
              plVar6 = plVar3;
            }
          }
        }
        else {
          plVar6 = (longlong *)param_3[2];
        }
        iVar4 = FUN_1805b2b90(plVar6 + 4,param_4);
        if (iVar4 < 0) {
          if (*(char *)(plVar6[2] + 0x19) != '\0') {
            FUN_1806c4470(param_1,param_2,0,plVar6,param_4,param_5);
            return param_2;
          }
          FUN_1806c4470(param_1,param_2,1,param_3,param_4,param_5);
          return param_2;
        }
      }
      iVar4 = FUN_1805b2b90(param_3 + 4,param_4);
      if (iVar4 < 0) {
        plVar6 = param_3;
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar6 = (longlong *)param_3[2];
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar6 + 0x19);
            plVar2 = (longlong *)*plVar6;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar2 + 0x19);
              plVar6 = plVar2;
              plVar2 = (longlong *)*plVar2;
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar3 = (longlong *)param_3[1];
            plVar2 = param_3;
            while ((plVar6 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar6[2]))) {
              cVar1 = *(char *)(plVar6[1] + 0x19);
              plVar3 = (longlong *)plVar6[1];
              plVar2 = plVar6;
            }
          }
        }
        if ((plVar6 == (longlong *)*param_1) ||
           (iVar4 = FUN_1805b2b90(param_4,plVar6 + 4), iVar4 < 0)) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_1806c4470(param_1,param_2,0,param_3,param_4,param_5);
            return param_2;
          }
          FUN_1806c4470(param_1,param_2,1,plVar6,param_4,param_5);
          return param_2;
        }
      }
    }
    puVar5 = (undefined8 *)FUN_1806c5ac0(param_1,auStack_30,0,param_4,param_5);
    *param_2 = *puVar5;
  }
  return param_2;
}

