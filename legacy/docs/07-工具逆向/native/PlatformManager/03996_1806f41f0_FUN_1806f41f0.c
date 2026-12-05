
bool FUN_1806f41f0(longlong *param_1,uint param_2,longlong param_3)

{
  longlong *plVar1;
  byte *pbVar2;
  char cVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined4 auStackX_10 [4];
  undefined8 uStackX_20;
  ulonglong uStack_28;
  char cStack_20;
  
  uVar6 = param_2 >> 3;
  switch(param_2 & 7) {
  case 0:
    pbVar2 = (byte *)*param_1;
    if ((pbVar2 < (byte *)param_1[1]) && (*pbVar2 < 0x80)) {
      uStack_28 = (ulonglong)*pbVar2;
      *param_1 = (longlong)(pbVar2 + 1);
    }
    else {
      FUN_1806f7fc0(param_1,&uStack_28);
      if (cStack_20 == '\0') {
        return false;
      }
    }
    if (param_3 != 0) {
      FUN_1806f68c0(param_3,uVar6,uStack_28);
    }
    break;
  case 1:
    if ((int)param_1[1] - (int)*param_1 < 8) {
      cVar3 = FUN_1806f7b40(param_1,&uStackX_20);
      if (cVar3 == '\0') {
        return false;
      }
    }
    else {
      uStackX_20 = *(undefined8 *)*param_1;
      *param_1 = (longlong)((undefined8 *)*param_1 + 1);
    }
    if (param_3 != 0) {
      FUN_1806f65e0(param_3,uVar6,uStackX_20);
      return true;
    }
    break;
  case 2:
    pbVar2 = (byte *)*param_1;
    uVar7 = 0;
    if ((pbVar2 < (byte *)param_1[1]) && (uVar7 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
      *param_1 = (longlong)(pbVar2 + 1);
    }
    else {
      uVar4 = FUN_1806f7de0(param_1,uVar7);
      uVar7 = uVar4 & 0xffffffff;
      if ((longlong)uVar4 < 0) {
        return false;
      }
    }
    if (param_3 == 0) {
      cVar3 = FUN_1806f8810(param_1,uVar7);
      if (cVar3 == '\0') {
        return false;
      }
      return true;
    }
    uVar5 = FUN_1806f67c0(param_3,uVar6);
    cVar3 = func_0x0001806f7bc0(param_1,uVar5,uVar7);
    if (cVar3 == '\0') {
      return false;
    }
    return true;
  case 3:
    plVar1 = param_1 + 7;
    *(int *)plVar1 = (int)*plVar1 + -1;
    if (-1 < (int)*plVar1) {
      if (param_3 == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = FUN_1806f66c0(param_3,uVar6);
      }
      cVar3 = FUN_1806f4430(param_1,uVar5);
      if (cVar3 != '\0') {
        if ((int)param_1[7] < *(int *)((longlong)param_1 + 0x3c)) {
          *(int *)(param_1 + 7) = (int)param_1[7] + 1;
        }
        return *(uint *)(param_1 + 4) == (uVar6 * 8 | 4);
      }
    }
  default:
    return false;
  case 5:
    if ((int)param_1[1] - (int)*param_1 < 4) {
      cVar3 = FUN_1806f7ae0(param_1,auStackX_10);
      if (cVar3 == '\0') {
        return false;
      }
    }
    else {
      auStackX_10[0] = *(undefined4 *)*param_1;
      *param_1 = (longlong)((undefined4 *)*param_1 + 1);
    }
    if (param_3 != 0) {
      FUN_1806f6500(param_3,uVar6,auStackX_10[0]);
      return true;
    }
  }
  return true;
}

