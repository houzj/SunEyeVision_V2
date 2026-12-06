
void FUN_1807415a0(undefined8 *param_1,longlong param_2,int param_3)

{
  char *pcVar1;
  char cVar2;
  uint uVar3;
  char *pcVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong lVar8;
  char *pcVar9;
  ulonglong uVar10;
  ulonglong uVar4;
  
  uVar6 = 0;
  pcVar1 = (char *)(param_1 + 1);
  *param_1 = 0;
  lVar8 = 0x100;
  uVar4 = uVar6;
  pcVar5 = pcVar1;
  do {
    *pcVar5 = (char)uVar4;
    uVar3 = (int)uVar4 + 1;
    uVar4 = (ulonglong)uVar3;
    pcVar5 = pcVar5 + 1;
    uVar7 = uVar6;
    pcVar9 = pcVar1;
    uVar10 = uVar6;
  } while ((int)uVar3 < 0x100);
  do {
    cVar2 = *pcVar9;
    uVar10 = (ulonglong)(byte)(*(char *)(uVar7 + param_2) + (char)uVar10 + cVar2);
    uVar4 = uVar7 + 1;
    if ((longlong)param_3 <= (longlong)(uVar7 + 1)) {
      uVar4 = uVar6;
    }
    *pcVar9 = pcVar1[uVar10];
    pcVar1[uVar10] = cVar2;
    lVar8 = lVar8 + -1;
    uVar7 = uVar4;
    pcVar9 = pcVar9 + 1;
  } while (lVar8 != 0);
  return;
}

