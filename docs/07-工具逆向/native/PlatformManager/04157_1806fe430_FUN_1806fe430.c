
undefined8 * FUN_1806fe430(longlong param_1)

{
  undefined8 *in_RAX;
  undefined8 *puVar1;
  
  if (*(longlong *)(param_1 + 0x10) == 0) {
    if (*(longlong *)(param_1 + 8) == 0) {
      puVar1 = (undefined8 *)func_0x000180745d1e();
      if (puVar1 != (undefined8 *)0x0) {
        *puVar1 = 0;
        puVar1[1] = 0;
        puVar1[2] = 0;
        *(undefined8 **)(param_1 + 0x10) = puVar1;
        return puVar1;
      }
      *(undefined8 *)(param_1 + 0x10) = 0;
      return (undefined8 *)0x0;
    }
    in_RAX = (undefined8 *)FUN_1806f9020(*(longlong *)(param_1 + 8),0);
    *(undefined8 **)(param_1 + 0x10) = in_RAX;
  }
  return in_RAX;
}

