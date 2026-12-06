
bool FUN_1807460c0(void)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)_malloc_crt(0x100);
  uRam00000001809769a0 = EncodePointer(puVar1);
  uRam00000001809769a8 = uRam00000001809769a0;
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    FUN_180746900();
    FUN_180745c88(FUN_180746938);
    FUN_180745c88(&UNK_18074697c);
  }
  return puVar1 == (undefined8 *)0x0;
}

