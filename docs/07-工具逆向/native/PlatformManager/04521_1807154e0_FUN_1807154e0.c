
undefined8 * FUN_1807154e0(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)func_0x000180745d1e(0x20);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_18076cf38;
    puVar1[1] = 0;
    *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
    *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
    *(undefined4 *)(puVar1 + 2) = 0;
  }
  if (param_2 != 0) {
    func_0x000180706240(param_2,puVar1);
  }
  return puVar1;
}

