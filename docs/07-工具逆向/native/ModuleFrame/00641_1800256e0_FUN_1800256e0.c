
void FUN_1800256e0(longlong param_1)

{
  undefined1 *puVar1;
  __uint64 _Var2;
  undefined1 *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  __uint64 _Var7;
  
  uVar4 = 0;
  uVar5 = *(longlong *)(param_1 + 0x3c0) - *(longlong *)(param_1 + 0x3b8) >> 3;
  uVar6 = *(ulonglong *)(param_1 + 0x368) >> 7;
  _Var7 = ((ulonglong)(uVar5 % uVar6 != 0) + uVar5 / uVar6) * *(ulonglong *)(param_1 + 0x368);
  puVar1 = operator_new(_Var7);
  _Var2 = _Var7;
  puVar3 = puVar1;
  if (_Var7 != 0) {
    for (; _Var2 != 0; _Var2 = _Var2 - 1) {
      *puVar3 = 0;
      puVar3 = puVar3 + 1;
    }
  }
  puVar3 = puVar1;
  if (uVar5 != 0) {
    do {
      FUN_180022010(*(undefined8 *)(*(longlong *)(param_1 + 0x3b8) + uVar4 * 8),puVar3);
      uVar4 = uVar4 + 1;
      puVar3 = puVar3 + 0x80;
    } while (uVar4 < uVar5);
  }
  FUN_180023a60(param_1,puVar1,_Var7,*(undefined4 *)(param_1 + 0x198),1);
                    /* WARNING: Could not recover jumptable at 0x0001800257b1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete__(puVar1);
  return;
}

