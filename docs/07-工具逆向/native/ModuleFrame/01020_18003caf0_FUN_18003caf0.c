
undefined8 * FUN_18003caf0(void)

{
  undefined8 *puVar1;
  
  puVar1 = operator_new(0x38);
  if (puVar1 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar1 = DAT_1802b21a0;
  if (puVar1 + 1 != (undefined8 *)0x0) {
    puVar1[1] = DAT_1802b21a0;
  }
  if (puVar1 + 2 != (undefined8 *)0x0) {
    puVar1[2] = DAT_1802b21a0;
  }
  return puVar1;
}

