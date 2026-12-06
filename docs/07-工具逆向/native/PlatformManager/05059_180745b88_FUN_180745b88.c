
undefined4 FUN_180745b88(void)

{
  undefined8 *puVar1;
  
  if (lRam00000001809769a8 == 0) {
    puVar1 = (undefined8 *)_calloc_crt(0x20);
    lRam00000001809769a0 = EncodePointer(puVar1);
    if (puVar1 == (undefined8 *)0x0) {
      lRam00000001809769a8 = lRam00000001809769a0;
      return 0x18;
    }
    lRam00000001809769a8 = lRam00000001809769a0;
    *puVar1 = 0;
  }
  return 0;
}

