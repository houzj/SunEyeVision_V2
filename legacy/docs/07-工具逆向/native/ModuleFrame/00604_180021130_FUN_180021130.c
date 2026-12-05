
void FUN_180021130(longlong param_1,ushort *param_2,int param_3,int param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  byte bVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong lVar6;
  
  lVar6 = (longlong)param_4;
  if (0 < param_4) {
    lVar5 = (longlong)param_3 - (longlong)param_2;
    do {
      *param_2 = 0;
      uVar2 = 0;
      uVar4 = 0;
      do {
        lVar1 = uVar2 + lVar5 + param_1;
        uVar2 = uVar2 + 1;
        bVar3 = (byte)uVar4;
        uVar4 = (ulonglong)((int)uVar4 + 8);
        *param_2 = *param_2 | (ushort)*(byte *)((longlong)param_2 + lVar1) << (bVar3 & 0x1f);
      } while ((longlong)uVar2 < 2);
      param_2 = param_2 + 1;
      lVar6 = lVar6 + -1;
    } while (lVar6 != 0);
  }
  return;
}

