
longlong FUN_1800269c0(longlong *param_1,char *param_2)

{
  char cVar1;
  char cVar2;
  undefined1 auVar3 [16];
  longlong lVar4;
  longlong lVar5;
  void *pvVar6;
  __uint64 _Var7;
  ushort *puVar8;
  byte bVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  longlong lVar13;
  
  uVar10 = 0;
  if ((void *)param_1[1] != (void *)0x0) {
    operator_delete__((void *)param_1[1]);
    param_1[1] = 0;
  }
  if ((void *)*param_1 != (void *)0x0) {
    operator_delete__((void *)*param_1);
    *param_1 = 0;
  }
  cVar1 = *param_2;
  *(undefined1 *)(param_1 + 2) = 0;
  cVar2 = param_2[1];
  *(char *)(param_1 + 2) = cVar2;
  if (cVar2 == '\0') {
    pvVar6 = operator_new((longlong)(cVar1 + 1));
    uVar12 = (ulonglong)cVar1;
    param_1[1] = (longlong)pvVar6;
    if (cVar1 != '\0') {
      do {
        *(undefined1 *)(uVar10 + (longlong)pvVar6) = 0;
        uVar11 = uVar10 + 1;
        *(char *)(uVar10 + (longlong)pvVar6) = param_2[(int)uVar10 + 2];
        uVar10 = uVar11;
      } while (uVar11 < uVar12);
    }
    *(undefined1 *)(uVar12 + param_1[1]) = 0;
  }
  else {
    auVar3._8_8_ = 0;
    auVar3._0_8_ = (longlong)(cVar1 + 1);
    _Var7 = SUB168(ZEXT816(2) * auVar3,0);
    if (SUB168(ZEXT816(2) * auVar3,8) != 0) {
      _Var7 = 0xffffffffffffffff;
    }
    puVar8 = operator_new(_Var7);
    *param_1 = (longlong)puVar8;
    if ('\0' < cVar1) {
      lVar4 = 2 - (longlong)puVar8;
      lVar13 = (longlong)cVar1;
      do {
        *puVar8 = 0;
        uVar12 = uVar10;
        uVar11 = uVar10;
        do {
          lVar5 = uVar12 + lVar4;
          uVar12 = uVar12 + 1;
          bVar9 = (byte)uVar11;
          uVar11 = (ulonglong)((int)uVar11 + 8);
          *puVar8 = *puVar8 | (ushort)*(byte *)((longlong)puVar8 + (longlong)(param_2 + lVar5)) <<
                              (bVar9 & 0x1f);
        } while ((longlong)uVar12 < 2);
        puVar8 = puVar8 + 1;
        lVar13 = lVar13 + -1;
      } while (lVar13 != 0);
    }
    *(undefined2 *)(*param_1 + (longlong)cVar1 * 2) = 0;
    uVar12 = (ulonglong)(cVar1 * 2);
  }
  return uVar12 + 2;
}

