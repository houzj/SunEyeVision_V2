
undefined8 * FUN_180573450(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_1807c6060;
    puVar1[1] = 0;
    *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
    *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
    puVar1[4] = 0;
    *(undefined4 *)(puVar1 + 2) = 0;
  }
  if (param_2 != 0) {
    func_0x0001805783e0(param_2,puVar1);
  }
  return puVar1;
}

