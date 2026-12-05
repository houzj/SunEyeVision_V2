
longlong FUN_1800f38a0(void)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *in_stack_00000028;
  
  lVar1 = FUN_1800735c0();
  if ((undefined4 *)(lVar1 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x10) = *(undefined4 *)*in_stack_00000028;
    *(undefined8 *)(lVar1 + 0x18) = 0;
    *(undefined8 *)(lVar1 + 0x20) = 0;
    uVar2 = FUN_180070470();
    *(undefined8 *)(lVar1 + 0x18) = uVar2;
  }
  return lVar1;
}

