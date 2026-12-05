
void FUN_1801cc8a0(longlong param_1,longlong param_2,longlong param_3,undefined1 param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar1 = param_3 - param_1 >> 3;
  if (0x28 < lVar1) {
    lVar1 = lVar1 + 1;
    lVar2 = (longlong)(lVar1 + (ulonglong)((uint)(lVar1 >> 0x3f) & 7)) >> 3;
    lVar1 = lVar2 * 8 + param_1;
    FUN_1801cc810(param_1,lVar1,lVar2 * 0x10 + param_1);
    FUN_1801cc810(param_2 + lVar2 * -8,param_2,lVar2 * 8 + param_2,param_4);
    lVar3 = param_3 + lVar2 * -8;
    FUN_1801cc810(param_3 + lVar2 * -0x10,lVar3,param_3,param_4);
    FUN_1801cc810(lVar1,param_2,lVar3,param_4);
    return;
  }
  FUN_1801cc810();
  return;
}

