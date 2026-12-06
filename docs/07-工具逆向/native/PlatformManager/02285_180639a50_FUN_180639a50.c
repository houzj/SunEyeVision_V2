
undefined8 * FUN_180639a50(undefined8 *param_1)

{
  code *pcVar1;
  undefined8 *puVar2;
  
  puVar2 = (undefined8 *)__2_YAPEAX_K_Z(0x110);
  if (puVar2 == (undefined8 *)0x0) {
    __Xbad_alloc_std__YAXXZ();
    pcVar1 = (code *)swi(3);
    puVar2 = (undefined8 *)(*pcVar1)();
    return puVar2;
  }
  *puVar2 = *param_1;
  if (puVar2 + 1 != (undefined8 *)0x0) {
    puVar2[1] = *param_1;
  }
  if (puVar2 + 2 != (undefined8 *)0x0) {
    puVar2[2] = *param_1;
  }
  return puVar2;
}

