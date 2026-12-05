
undefined4 * FUN_180600de0(undefined4 *param_1,undefined *param_2,undefined4 param_3)

{
  undefined *puVar1;
  
  puVar1 = &UNK_1807d45be;
  if (param_2 != (undefined *)0x0) {
    puVar1 = param_2;
  }
  func_0x000180571040();
  *param_1 = param_3;
  *(undefined2 *)((longlong)param_1 + 0xe) = 0x405;
  *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
  *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | (ulonglong)puVar1;
  return param_1;
}

