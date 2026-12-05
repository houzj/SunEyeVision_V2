
longlong FUN_18011cf00(void)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 *in_stack_00000028;
  
  lVar2 = FUN_1800735c0();
  if ((undefined4 *)(lVar2 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar2 + 0x10) = *(undefined4 *)*in_stack_00000028;
    puVar1 = (undefined8 *)(lVar2 + 0x18);
    *puVar1 = 0;
    *(undefined8 *)(lVar2 + 0x20) = 0;
    uVar3 = FUN_180079120(puVar1);
    *puVar1 = uVar3;
  }
  return lVar2;
}

