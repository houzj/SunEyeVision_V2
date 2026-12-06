
undefined8 * FUN_180571780(longlong param_1)

{
  undefined8 *puVar1;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
  if (*(longlong *)(param_1 + 0x18) == 0) {
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x48);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = &UNK_1807c5b70;
      puVar1[1] = 0;
      FUN_180574170(puVar1);
    }
    *(undefined8 **)(param_1 + 0x18) = puVar1;
  }
  else {
    puVar1 = *(undefined8 **)(param_1 + 0x18);
  }
  return puVar1;
}

