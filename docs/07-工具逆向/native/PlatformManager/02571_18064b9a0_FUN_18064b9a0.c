
undefined8 * FUN_18064b9a0(longlong param_1,undefined8 *param_2)

{
  code *pcVar1;
  undefined8 *puVar2;
  
  if (param_2 == (undefined8 *)0x0) {
    param_2 = (undefined8 *)__2_YAPEAX_K_Z(0x20);
    if (param_2 == (undefined8 *)0x0) {
      __Xbad_alloc_std__YAXXZ();
      pcVar1 = (code *)swi(3);
      puVar2 = (undefined8 *)(*pcVar1)();
      return puVar2;
    }
  }
  *param_2 = &UNK_1807e49a8;
  param_2[1] = *(undefined8 *)(param_1 + 8);
  param_2[2] = *(undefined8 *)(param_1 + 0x10);
  return param_2;
}

