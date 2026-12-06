
void FUN_1800f3a00(void)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 *in_stack_00000028;
  
  lVar2 = FUN_180082170();
  if ((undefined4 *)(lVar2 + 0x10) != (undefined4 *)0x0) {
    uVar1 = *(undefined4 *)*in_stack_00000028;
    *(undefined4 *)(lVar2 + 0x14) = 0;
    *(undefined4 *)(lVar2 + 0x10) = uVar1;
  }
  return;
}

