
int FUN_180741640(uint *param_1,longlong param_2,byte *param_3,int param_4)

{
  char cVar1;
  char cVar2;
  byte *pbVar3;
  longlong lVar4;
  byte bVar5;
  uint uVar6;
  ulonglong uVar7;
  uint uVar8;
  ulonglong uVar9;
  
  uVar6 = *param_1;
  uVar7 = (ulonglong)uVar6;
  uVar8 = param_1[1];
  uVar9 = (ulonglong)uVar8;
  lVar4 = (longlong)param_4;
  if (0 < param_4) {
    pbVar3 = param_3;
    do {
      bVar5 = (char)uVar7 + 1;
      uVar7 = (ulonglong)bVar5;
      uVar6 = (uint)bVar5;
      cVar1 = *(char *)(uVar7 + 8 + (longlong)param_1);
      bVar5 = (char)uVar9 + cVar1;
      uVar9 = (ulonglong)bVar5;
      uVar8 = (uint)bVar5;
      cVar2 = *(char *)(uVar9 + 8 + (longlong)param_1);
      *(char *)(uVar7 + 8 + (longlong)param_1) = cVar2;
      *(char *)(uVar9 + 8 + (longlong)param_1) = cVar1;
      *pbVar3 = *(byte *)((ulonglong)(byte)(cVar2 + cVar1) + 8 + (longlong)param_1) ^
                pbVar3[param_2 - (longlong)param_3];
      lVar4 = lVar4 + -1;
      pbVar3 = pbVar3 + 1;
    } while (lVar4 != 0);
  }
  *param_1 = uVar6;
  param_1[1] = uVar8;
  return param_4;
}

