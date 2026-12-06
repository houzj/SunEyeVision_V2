
longlong FUN_18011cf70(void)

{
  longlong lVar1;
  undefined8 *in_stack_00000028;
  
  lVar1 = FUN_18011ba70();
  if ((undefined4 *)(lVar1 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x10) = *(undefined4 *)*in_stack_00000028;
    FUN_180081640(lVar1 + 0x18);
  }
  return lVar1;
}

