
void FUN_1801c8b60(void)

{
  longlong lVar1;
  undefined8 *in_stack_00000028;
  
  lVar1 = FUN_1801ca3f0();
  if ((undefined8 *)(lVar1 + 0x10) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar1 + 0x10) = *(undefined8 *)*in_stack_00000028;
    *(undefined8 *)(lVar1 + 0x18) = 0;
  }
  return;
}

