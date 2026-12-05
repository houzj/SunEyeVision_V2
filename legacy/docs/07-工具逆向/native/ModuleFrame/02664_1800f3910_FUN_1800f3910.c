
longlong FUN_1800f3910(void)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 *in_stack_00000028;
  
  lVar2 = FUN_1800735c0();
  if ((undefined4 *)(lVar2 + 0x10) != (undefined4 *)0x0) {
    puVar1 = (undefined4 *)*in_stack_00000028;
    *(undefined4 *)(lVar2 + 0x10) = *puVar1;
    *(undefined8 *)(lVar2 + 0x18) = 0;
    *(undefined8 *)(lVar2 + 0x20) = 0;
    uVar3 = FUN_18001f150(puVar1,0,0);
    *(undefined8 *)(lVar2 + 0x18) = uVar3;
  }
  return lVar2;
}

