
undefined8 FUN_180003044(undefined8 *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  if ((param_1 == (undefined8 *)0x0) || (param_2 == (longlong *)0x0)) {
    uVar2 = 1;
  }
  else {
    do {
      func_0x0001807466a6(param_1 + 1,param_2 + 1);
      func_0x0001807466a6(param_1 + 3,param_2 + 3);
      puVar1 = param_1;
      if (*param_2 != 0) {
        puVar1 = (undefined8 *)func_0x0001807466ac(1);
        *param_1 = puVar1;
      }
      param_2 = (longlong *)*param_2;
      param_1 = puVar1;
    } while (param_2 != (longlong *)0x0);
    uVar2 = 0;
  }
  return uVar2;
}

