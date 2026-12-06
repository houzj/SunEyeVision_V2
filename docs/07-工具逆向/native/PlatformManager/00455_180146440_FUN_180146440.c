
undefined8 FUN_180146440(longlong param_1)

{
  undefined4 *puVar1;
  
  func_0x000180746610(param_1,0,0x18);
  puVar1 = (undefined4 *)func_0x0001807466ac(1,0x2d8);
  *puVar1 = 0;
  puVar1[0x70] = 1;
  *(undefined4 **)(param_1 + 0x10) = puVar1;
  *(undefined4 *)(param_1 + 8) = 1;
  *(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x268) = param_1;
  return 0;
}

