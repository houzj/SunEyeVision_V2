
bool FUN_1806ef880(longlong *param_1,uint param_2)

{
  longlong *plVar1;
  byte *pbVar2;
  char cVar3;
  ulonglong uVar4;
  byte bVar5;
  undefined1 auStackX_10 [8];
  undefined1 auStackX_18 [16];
  undefined1 auStack_18 [8];
  char cStack_10;
  
  switch(param_2 & 7) {
  case 0:
    pbVar2 = (byte *)*param_1;
    if ((pbVar2 < (byte *)param_1[1]) && (*pbVar2 < 0x80)) {
      *param_1 = (longlong)(pbVar2 + 1);
      return true;
    }
    FUN_1806f7fc0(param_1,auStack_18);
    if (cStack_10 != '\0') {
      return true;
    }
    break;
  case 1:
    if (7 < (int)param_1[1] - (int)*param_1) {
      *param_1 = *param_1 + 8;
      return true;
    }
    cVar3 = FUN_1806f7b40(param_1,auStackX_18);
    if (cVar3 != '\0') {
      return true;
    }
    break;
  case 2:
    pbVar2 = (byte *)*param_1;
    bVar5 = 0;
    if ((pbVar2 < (byte *)param_1[1]) && (bVar5 = *pbVar2, bVar5 < 0x80)) {
      *param_1 = (longlong)(pbVar2 + 1);
      cVar3 = FUN_1806f8810(param_1,bVar5);
      return cVar3 != '\0';
    }
    uVar4 = FUN_1806f7de0(param_1,bVar5);
    if (-1 < (longlong)uVar4) {
      cVar3 = FUN_1806f8810(param_1,uVar4 & 0xffffffff);
      return cVar3 != '\0';
    }
    break;
  case 3:
    plVar1 = param_1 + 7;
    *(int *)plVar1 = (int)*plVar1 + -1;
    if ((-1 < (int)*plVar1) && (cVar3 = FUN_1806efa40(param_1), cVar3 != '\0')) {
      if ((int)param_1[7] < *(int *)((longlong)param_1 + 0x3c)) {
        *(int *)(param_1 + 7) = (int)param_1[7] + 1;
      }
      return *(uint *)(param_1 + 4) == (param_2 & 0xfffffff8 | 4);
    }
    break;
  case 5:
    if (3 < (int)param_1[1] - (int)*param_1) {
      *param_1 = *param_1 + 4;
      return true;
    }
    cVar3 = FUN_1806f7ae0(param_1,auStackX_10);
    if (cVar3 != '\0') {
      return true;
    }
  }
  return false;
}

