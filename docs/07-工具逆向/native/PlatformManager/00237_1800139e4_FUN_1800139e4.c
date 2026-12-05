
void FUN_1800139e4(undefined8 *param_1,longlong param_2,int param_3)

{
  char *pcVar1;
  char cVar2;
  uint uVar3;
  char *pcVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lVar9;
  char *pcVar10;
  ulonglong uVar4;
  
  uVar6 = 0;
  pcVar1 = (char *)(param_1 + 1);
  *param_1 = 0;
  lVar9 = 0x100;
  uVar4 = uVar6;
  pcVar5 = pcVar1;
  do {
    *pcVar5 = (char)uVar4;
    uVar3 = (int)uVar4 + 1;
    uVar4 = (ulonglong)uVar3;
    pcVar5 = pcVar5 + 1;
    uVar7 = uVar6;
    uVar8 = uVar6;
    pcVar10 = pcVar1;
  } while ((int)uVar3 < 0x100);
  do {
    cVar2 = *pcVar10;
    uVar7 = (ulonglong)(byte)(*(char *)(uVar8 + param_2) + (char)uVar7 + cVar2);
    uVar4 = uVar8 + 1;
    if ((longlong)param_3 <= (longlong)(uVar8 + 1)) {
      uVar4 = uVar6;
    }
    *pcVar10 = pcVar1[uVar7];
    lVar9 = lVar9 + -1;
    pcVar1[uVar7] = cVar2;
    uVar8 = uVar4;
    pcVar10 = pcVar10 + 1;
  } while (lVar9 != 0);
  return;
}

