
void FUN_18009b420(void)

{
  longlong lVar1;
  undefined8 *in_stack_00000028;
  
  lVar1 = FUN_18009af20();
  if ((undefined4 *)(lVar1 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x10) = *(undefined4 *)*in_stack_00000028;
    *(undefined8 *)(lVar1 + 0x20) = 0;
    *(undefined8 *)(lVar1 + 0x28) = 0;
    *(undefined8 *)(lVar1 + 0x30) = 0;
    *(undefined8 *)(lVar1 + 0x38) = 0;
  }
  return;
}

