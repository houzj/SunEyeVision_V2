
void FUN_180023530(undefined8 param_1,short *param_2,longlong *param_3,longlong *param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  longlong lVar3;
  __uint64 _Var4;
  void *pvVar5;
  int iVar6;
  int iVar7;
  longlong lVar8;
  
  lVar8 = -1;
  do {
    lVar3 = lVar8;
    lVar8 = lVar3 + 1;
  } while (param_2[lVar8] != 0);
  iVar6 = (int)lVar3;
  lVar3 = (longlong)iVar6;
  if (0 < iVar6) {
    do {
      if (param_2[lVar3] == 0x5c) break;
      lVar3 = lVar3 + -1;
      iVar6 = iVar6 + -1;
    } while (0 < lVar3);
  }
  iVar7 = iVar6;
  if (iVar6 != 0) {
    iVar7 = iVar6 + 1;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = (longlong)iVar7;
    _Var4 = SUB168(ZEXT816(2) * auVar1,0);
    if (SUB168(ZEXT816(2) * auVar1,8) != 0) {
      _Var4 = 0xffffffffffffffff;
    }
    pvVar5 = operator_new(_Var4);
    *param_3 = (longlong)pvVar5;
    memmove(pvVar5,param_2,((longlong)iVar6 * 2 >> 1) * 2);
    *(undefined2 *)((longlong)iVar6 * 2 + *param_3) = 0;
    if (iVar7 != 0) goto LAB_1800235e1;
  }
  if ((lVar8 != 0) && (*param_2 == 0x5c)) {
    iVar7 = iVar7 + 1;
  }
LAB_1800235e1:
  lVar3 = lVar8 - iVar7;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = lVar3 + 1;
  _Var4 = SUB168(ZEXT816(2) * auVar2,0);
  if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
    _Var4 = 0xffffffffffffffff;
  }
  pvVar5 = operator_new(_Var4);
  *param_4 = (longlong)pvVar5;
  memmove(pvVar5,param_2 + iVar7,
          ((lVar8 * 2 - (longlong)(param_2 + iVar7)) + (longlong)param_2 >> 1) * 2);
  *(undefined2 *)(*param_4 + lVar3 * 2) = 0;
  return;
}

