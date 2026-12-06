
void FUN_180082b20(void)

{
  longlong lVar1;
  undefined8 *in_R9;
  
  lVar1 = FUN_180082170();
  if ((undefined8 *)(lVar1 + 0x10) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar1 + 0x10) = *in_R9;
  }
  return;
}

