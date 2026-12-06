
undefined8 * FUN_1805756a0(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x40);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_1807c5c50;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    puVar1[6] = 0;
    puVar1[2] = 0;
    *(undefined4 *)(puVar1 + 7) = 0;
  }
  if (param_2 != 0) {
    func_0x0001805783e0(param_2,puVar1);
  }
  return puVar1;
}

