
undefined4 FUN_1800030b0(undefined8 *param_1,longlong *param_2)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  if ((param_1 == (undefined8 *)0x0) || (param_2 == (longlong *)0x0)) {
    uVar1 = 1;
  }
  else {
    do {
      func_0x0001807466a6(param_1 + 1,param_2 + 0x22);
      *(undefined4 *)((longlong)param_1 + 0x8c) = *(undefined4 *)((longlong)param_2 + 0x194);
      func_0x000180746604(param_1 + 0x12,param_2 + 0x33,*(undefined4 *)((longlong)param_2 + 0x194));
      uVar2 = func_0x0001807466ac(1);
      param_1[0x13] = uVar2;
      uVar1 = FUN_180003044(uVar2,param_2 + 0x37);
      puVar3 = param_1;
      if (*param_2 != 0) {
        puVar3 = (undefined8 *)func_0x0001807466ac(1,0xa0);
        *param_1 = puVar3;
      }
      param_2 = (longlong *)*param_2;
      param_1 = puVar3;
    } while (param_2 != (longlong *)0x0);
  }
  return uVar1;
}

