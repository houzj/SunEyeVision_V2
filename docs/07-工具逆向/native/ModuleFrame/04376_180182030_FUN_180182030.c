
void FUN_180182030(void)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  puVar1 = DAT_1802b1570;
  if (DAT_1802b1570 != (undefined8 *)0x0) {
    FUN_1800201d0(DAT_1802b1570,local_res8,*(undefined8 *)*DAT_1802b1570,
                  (undefined8 *)*DAT_1802b1570);
    operator_delete((void *)*puVar1);
    operator_delete(puVar1);
    return;
  }
  return;
}

