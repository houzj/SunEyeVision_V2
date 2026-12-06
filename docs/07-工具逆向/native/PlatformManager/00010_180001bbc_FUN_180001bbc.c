
undefined8 * FUN_180001bbc(longlong param_1,undefined8 param_2)

{
  int iVar1;
  undefined8 *puVar2;
  
  puVar2 = *(undefined8 **)(param_1 + 0x10);
  while( true ) {
    if (puVar2 == (undefined8 *)0x0) {
      return (undefined8 *)0x0;
    }
    iVar1 = FUN_180001048(puVar2[7],param_2);
    if (iVar1 == 0) break;
    puVar2 = (undefined8 *)*puVar2;
  }
  return puVar2;
}

