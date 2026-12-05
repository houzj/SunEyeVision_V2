
int FUN_180013a6c(uint *param_1,longlong param_2,byte *param_3,int param_4)

{
  char cVar1;
  char cVar2;
  byte bVar3;
  uint uVar4;
  ulonglong uVar5;
  longlong lVar6;
  uint uVar7;
  ulonglong uVar8;
  
  uVar4 = *param_1;
  uVar5 = (ulonglong)uVar4;
  uVar7 = param_1[1];
  uVar8 = (ulonglong)uVar7;
  lVar6 = (longlong)param_4;
  if (0 < param_4) {
    param_2 = param_2 - (longlong)param_3;
    do {
      bVar3 = (char)uVar5 + 1;
      uVar5 = (ulonglong)bVar3;
      uVar4 = (uint)bVar3;
      cVar1 = *(char *)(uVar5 + 8 + (longlong)param_1);
      bVar3 = (char)uVar8 + cVar1;
      uVar8 = (ulonglong)bVar3;
      uVar7 = (uint)bVar3;
      cVar2 = *(char *)(uVar8 + 8 + (longlong)param_1);
      *(char *)(uVar5 + 8 + (longlong)param_1) = cVar2;
      *(char *)(uVar8 + 8 + (longlong)param_1) = cVar1;
      *param_3 = *(byte *)((ulonglong)(byte)(cVar2 + cVar1) + 8 + (longlong)param_1) ^
                 param_3[param_2];
      param_3 = param_3 + 1;
      lVar6 = lVar6 + -1;
    } while (lVar6 != 0);
  }
  *param_1 = uVar4;
  param_1[1] = uVar7;
  return param_4;
}

