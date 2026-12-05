
undefined8 * FUN_180026840(undefined8 *param_1,longlong *param_2)

{
  char cVar1;
  short sVar2;
  undefined1 auVar3 [16];
  char *pcVar4;
  __uint64 _Var5;
  short *psVar6;
  longlong lVar7;
  longlong lVar8;
  char *pcVar9;
  short *psVar10;
  
  if ((void *)param_1[1] != (void *)0x0) {
    operator_delete__((void *)param_1[1]);
    param_1[1] = 0;
  }
  if ((void *)*param_1 != (void *)0x0) {
    operator_delete__((void *)*param_1);
    *param_1 = 0;
  }
  *(char *)(param_1 + 2) = (char)param_2[2];
  if (param_2[1] != 0) {
    lVar7 = -1;
    do {
      lVar8 = lVar7;
      lVar7 = lVar8 + 1;
    } while (*(char *)(param_2[1] + lVar7) != '\0');
    pcVar4 = operator_new(lVar8 + 2);
    param_1[1] = pcVar4;
    pcVar9 = (char *)param_2[1];
    do {
      cVar1 = *pcVar9;
      pcVar9 = pcVar9 + 1;
      *pcVar4 = cVar1;
      pcVar4 = pcVar4 + 1;
    } while (cVar1 != '\0');
  }
  if (*param_2 != 0) {
    lVar7 = -1;
    do {
      lVar8 = lVar7;
      lVar7 = lVar8 + 1;
    } while (*(short *)(*param_2 + lVar7 * 2) != 0);
    auVar3._8_8_ = 0;
    auVar3._0_8_ = lVar8 + 2;
    _Var5 = SUB168(ZEXT816(2) * auVar3,0);
    if (SUB168(ZEXT816(2) * auVar3,8) != 0) {
      _Var5 = 0xffffffffffffffff;
    }
    psVar6 = operator_new(_Var5);
    *param_1 = psVar6;
    psVar10 = (short *)*param_2;
    do {
      sVar2 = *psVar10;
      psVar10 = psVar10 + 1;
      *psVar6 = sVar2;
      psVar6 = psVar6 + 1;
    } while (sVar2 != 0);
  }
  return param_1;
}

