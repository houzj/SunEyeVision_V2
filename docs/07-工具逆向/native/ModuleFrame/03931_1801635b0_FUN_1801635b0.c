
void FUN_1801635b0(longlong *param_1)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  uint uVar4;
  uint uVar5;
  ulonglong uVar7;
  ulonglong uVar6;
  
  uVar1 = *(uint *)((longlong)param_1 + 0x44);
  while( true ) {
    iVar3 = ((int)param_1[0xb] - *(int *)((longlong)param_1 + 0x9c)) -
            *(uint *)((longlong)param_1 + 0x94);
    if (*(int *)((longlong)param_1 + 0x44) + -0x106 + uVar1 <= *(uint *)((longlong)param_1 + 0x94))
    {
      memcpy((void *)param_1[10],(void *)(param_1[10] + (ulonglong)uVar1),(ulonglong)(uVar1 - iVar3)
            );
      *(uint *)(param_1 + 0x13) = (int)param_1[0x13] - uVar1;
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) - uVar1;
      *(int *)((longlong)param_1 + 0x84) = *(int *)((longlong)param_1 + 0x84) - uVar1;
      FUN_180163b70(param_1);
      iVar3 = iVar3 + uVar1;
    }
    if (*(int *)(*param_1 + 8) == 0) break;
    iVar2 = FUN_180163ad0(*param_1,(ulonglong)*(uint *)((longlong)param_1 + 0x9c) +
                                   (ulonglong)*(uint *)((longlong)param_1 + 0x94) + param_1[10],
                          iVar3);
    iVar3 = *(int *)((longlong)param_1 + 0x170c);
    *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) + iVar2;
    if (2 < (uint)(*(int *)((longlong)param_1 + 0x9c) + iVar3)) {
      uVar5 = *(int *)((longlong)param_1 + 0x94) - iVar3;
      uVar6 = (ulonglong)uVar5;
      uVar4 = (uint)*(byte *)(uVar6 + param_1[10]);
      *(uint *)(param_1 + 0xe) = uVar4;
      *(uint *)(param_1 + 0xe) =
           ((uint)*(byte *)((ulonglong)(uVar5 + 1) + param_1[10]) ^
           uVar4 << ((byte)(int)param_1[0x10] & 0x1f)) & *(uint *)((longlong)param_1 + 0x7c);
      if (iVar3 != 0) {
        uVar5 = uVar5 + 2;
        do {
          uVar7 = (ulonglong)uVar5;
          uVar5 = uVar5 + 1;
          uVar4 = ((uint)*(byte *)(uVar7 + param_1[10]) ^
                  (int)param_1[0xe] << ((byte)(int)param_1[0x10] & 0x1f)) &
                  *(uint *)((longlong)param_1 + 0x7c);
          *(uint *)(param_1 + 0xe) = uVar4;
          *(undefined2 *)(param_1[0xc] + (*(uint *)((longlong)param_1 + 0x4c) & uVar6) * 2) =
               *(undefined2 *)(param_1[0xd] + (ulonglong)uVar4 * 2);
          *(short *)(param_1[0xd] + (ulonglong)*(uint *)(param_1 + 0xe) * 2) = (short)uVar6;
          *(int *)((longlong)param_1 + 0x170c) = *(int *)((longlong)param_1 + 0x170c) + -1;
          uVar6 = (ulonglong)((int)uVar6 + 1);
          if ((uint)(*(int *)((longlong)param_1 + 0x9c) + *(int *)((longlong)param_1 + 0x170c)) < 3)
          break;
        } while (*(int *)((longlong)param_1 + 0x170c) != 0);
      }
    }
    if ((0x105 < *(uint *)((longlong)param_1 + 0x9c)) || (*(int *)(*param_1 + 8) == 0)) break;
  }
  uVar1 = *(uint *)(param_1 + 0x2e3);
  uVar4 = *(uint *)(param_1 + 0xb);
  if (uVar1 < uVar4) {
    uVar5 = *(int *)((longlong)param_1 + 0x9c) + *(int *)((longlong)param_1 + 0x94);
    if (uVar1 < uVar5) {
      uVar4 = uVar4 - uVar5;
      if (0x102 < uVar4) {
        uVar4 = 0x102;
      }
      memset((void *)((ulonglong)uVar5 + param_1[10]),0,(ulonglong)uVar4);
      *(uint *)(param_1 + 0x2e3) = uVar4 + uVar5;
      return;
    }
    if (uVar1 < uVar5 + 0x102) {
      uVar5 = (uVar5 - uVar1) + 0x102;
      if (uVar4 - uVar1 < uVar5) {
        uVar5 = uVar4 - uVar1;
      }
      memset((void *)((ulonglong)uVar1 + param_1[10]),0,(ulonglong)uVar5);
      *(uint *)(param_1 + 0x2e3) = (int)param_1[0x2e3] + uVar5;
    }
  }
  return;
}

