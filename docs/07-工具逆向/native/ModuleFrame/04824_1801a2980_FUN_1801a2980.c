
bool FUN_1801a2980(longlong *param_1,uint param_2,longlong param_3)

{
  longlong *plVar1;
  byte *pbVar2;
  char cVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined4 local_res10 [4];
  undefined8 local_res20;
  ulonglong local_28;
  char local_20;
  
  uVar6 = param_2 >> 3;
  switch(param_2 & 7) {
  case 0:
    pbVar2 = (byte *)*param_1;
    if ((pbVar2 < (byte *)param_1[1]) && (*pbVar2 < 0x80)) {
      local_28 = (ulonglong)*pbVar2;
      *param_1 = (longlong)(pbVar2 + 1);
    }
    else {
      FUN_1801a6740(param_1,&local_28);
      if (local_20 == '\0') {
        return false;
      }
    }
    if (param_3 != 0) {
      FUN_1801a5010(param_3,uVar6,local_28);
    }
    break;
  case 1:
    if ((int)param_1[1] - (int)*param_1 < 8) {
      cVar3 = FUN_1801a62b0(param_1,&local_res20);
      if (cVar3 == '\0') {
        return false;
      }
    }
    else {
      local_res20 = *(undefined8 *)*param_1;
      *param_1 = (longlong)((undefined8 *)*param_1 + 1);
    }
    if (param_3 != 0) {
      FUN_1801a4d30(param_3,uVar6,local_res20);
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
      uVar4 = FUN_1801a6560(param_1,uVar7);
      uVar7 = uVar4 & 0xffffffff;
      if ((longlong)uVar4 < 0) {
        return false;
      }
    }
    if (param_3 == 0) {
      cVar3 = FUN_1801a6ef0(param_1,uVar7);
      if (cVar3 == '\0') {
        return false;
      }
      return true;
    }
    uVar5 = FUN_1801a4f10(param_3,uVar6);
    cVar3 = FUN_1801a6340(param_1,uVar5,uVar7);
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
        uVar5 = FUN_1801a4e10(param_3,uVar6);
      }
      cVar3 = FUN_1801a2bc0(param_1,uVar5);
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
      cVar3 = FUN_1801a6250(param_1,local_res10);
      if (cVar3 == '\0') {
        return false;
      }
    }
    else {
      local_res10[0] = *(undefined4 *)*param_1;
      *param_1 = (longlong)((undefined4 *)*param_1 + 1);
    }
    if (param_3 != 0) {
      FUN_1801a4c50(param_3,uVar6,local_res10[0]);
      return true;
    }
  }
  return true;
}

