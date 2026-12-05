
void FUN_18073fd50(longlong param_1,int param_2,longlong param_3)

{
  longlong lVar1;
  ushort uVar2;
  uint uVar3;
  undefined2 uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong lVar7;
  short asStack_2a [17];
  
  uVar5 = 0;
  lVar7 = 1;
  uVar6 = uVar5;
  do {
    lVar1 = lVar7 * 2;
    lVar7 = lVar7 + 1;
    uVar3 = ((int)uVar6 + (uint)*(ushort *)(param_3 + -2 + lVar1)) * 2;
    uVar6 = (ulonglong)uVar3;
    asStack_2a[lVar7] = (short)uVar3;
  } while (lVar7 < 0x10);
  if (-1 < param_2) {
    do {
      uVar2 = *(ushort *)(param_1 + 2 + uVar5 * 4);
      if (uVar2 != 0) {
        asStack_2a[(ulonglong)uVar2 + 1] = asStack_2a[(ulonglong)uVar2 + 1] + 1;
        uVar4 = func_0x00018073f2d0();
        *(undefined2 *)(param_1 + uVar5 * 4) = uVar4;
      }
      uVar5 = uVar5 + 1;
    } while ((longlong)uVar5 <= (longlong)param_2);
  }
  return;
}

