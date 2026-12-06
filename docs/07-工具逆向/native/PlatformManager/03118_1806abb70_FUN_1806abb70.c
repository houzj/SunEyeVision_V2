
longlong * FUN_1806abb70(longlong *param_1,undefined8 param_2,longlong param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  
  uVar1 = ((longlong *)*param_1)[1];
  uVar2 = *(longlong *)*param_1 + param_3;
  if (uVar1 < uVar2) {
    FUN_1806ab9e0(param_1,uVar1 + uVar2);
  }
  memmove(*param_1 + *(longlong *)*param_1 + 0x10,param_2,param_3);
  *(ulonglong *)*param_1 = uVar2;
  *(undefined1 *)(*param_1 + 0x10 + uVar2) = 0;
  return param_1;
}

