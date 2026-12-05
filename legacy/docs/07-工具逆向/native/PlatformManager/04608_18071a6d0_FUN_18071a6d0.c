
void FUN_18071a6d0(void)

{
  longlong lVar1;
  undefined8 *in_stack_00000028;
  
  lVar1 = FUN_18071bfb0();
  if ((undefined8 *)(lVar1 + 0x10) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar1 + 0x10) = *(undefined8 *)*in_stack_00000028;
    *(undefined8 *)(lVar1 + 0x18) = 0;
  }
  return;
}

