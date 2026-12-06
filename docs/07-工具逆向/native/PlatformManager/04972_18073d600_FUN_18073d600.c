
char FUN_18073d600(longlong *param_1,int param_2)

{
  short *psVar1;
  byte bVar2;
  uint uVar3;
  longlong lVar4;
  longlong lVar5;
  
  lVar5 = 0;
  while ((*(int *)((longlong)param_1 + 0x9c) != 0 ||
         (FUN_18073db10(param_1), *(int *)((longlong)param_1 + 0x9c) != 0))) {
    *(undefined4 *)(param_1 + 0x11) = 0;
    bVar2 = *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x94) + param_1[10]);
    *(undefined2 *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) = 0;
    *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar2;
    *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
    psVar1 = (short *)((longlong)param_1 + (ulonglong)bVar2 * 4 + 0xbc);
    *psVar1 = *psVar1 + 1;
    *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
    *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) + -1;
    if (*(int *)((longlong)param_1 + 0x16f4) == (int)param_1[0x2de] + -1) {
      uVar3 = *(uint *)((longlong)param_1 + 0x84);
      lVar4 = lVar5;
      if (-1 < (int)uVar3) {
        lVar4 = (ulonglong)uVar3 + param_1[10];
      }
      FUN_18073eeb0(param_1,lVar4,*(int *)((longlong)param_1 + 0x94) - uVar3,0);
      *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
      FUN_18073dd20(*param_1);
      if (*(int *)(*param_1 + 0x18) == 0) {
        return '\0';
      }
    }
  }
  if (param_2 == 0) {
    return '\0';
  }
  *(undefined4 *)((longlong)param_1 + 0x170c) = 0;
  if (param_2 != 4) {
    if (*(int *)((longlong)param_1 + 0x16f4) != 0) {
      uVar3 = *(uint *)((longlong)param_1 + 0x84);
      if (-1 < (int)uVar3) {
        lVar5 = (ulonglong)uVar3 + param_1[10];
      }
      FUN_18073eeb0(param_1,lVar5,*(int *)((longlong)param_1 + 0x94) - uVar3,0);
      *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
      FUN_18073dd20(*param_1);
      if (*(int *)(*param_1 + 0x18) == 0) {
        return '\0';
      }
    }
    return '\x01';
  }
  uVar3 = *(uint *)((longlong)param_1 + 0x84);
  if (-1 < (int)uVar3) {
    lVar5 = (ulonglong)uVar3 + param_1[10];
  }
  FUN_18073eeb0(param_1,lVar5,*(int *)((longlong)param_1 + 0x94) - uVar3,1);
  *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
  FUN_18073dd20(*param_1);
  return (*(int *)(*param_1 + 0x18) != 0) + '\x02';
}

