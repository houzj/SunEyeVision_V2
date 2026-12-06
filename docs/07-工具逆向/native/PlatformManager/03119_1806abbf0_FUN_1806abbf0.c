
longlong * FUN_1806abbf0(longlong *param_1,undefined1 param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined1 auStackX_10 [24];
  
  uVar1 = ((longlong *)*param_1)[1];
  uVar2 = *(longlong *)*param_1 + 1;
  auStackX_10[0] = param_2;
  if (uVar1 < uVar2) {
    FUN_1806ab9e0(param_1,uVar1 + uVar2);
  }
  memmove(*param_1 + *(longlong *)*param_1 + 0x10,auStackX_10,1);
  *(ulonglong *)*param_1 = uVar2;
  *(undefined1 *)(*param_1 + 0x10 + uVar2) = 0;
  return param_1;
}

