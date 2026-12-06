
longlong FUN_1800c9080(void)

{
  undefined2 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 *in_stack_00000028;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  lVar3 = FUN_18009f230();
  puVar1 = (undefined2 *)(lVar3 + 0x10);
  if (puVar1 != (undefined2 *)0x0) {
    uVar2 = *in_stack_00000028;
    *(undefined8 *)(lVar3 + 0x28) = 7;
    *(undefined8 *)(lVar3 + 0x20) = 0;
    *puVar1 = 0;
    FUN_18003efa0(puVar1,uVar2,0,0xffffffffffffffff,uVar4);
    *(undefined8 *)(lVar3 + 0x48) = 7;
    *(undefined8 *)(lVar3 + 0x40) = 0;
    *(undefined2 *)(lVar3 + 0x30) = 0;
  }
  return lVar3;
}

