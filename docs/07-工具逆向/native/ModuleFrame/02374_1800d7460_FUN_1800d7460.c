
longlong FUN_1800d7460(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = FUN_180020970();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined4 *)(lVar2 + 0x20) != (undefined4 *)0x0) {
    puVar1 = (undefined4 *)*param_3;
    *(undefined4 *)(lVar2 + 0x20) = *puVar1;
    *(undefined8 *)(lVar2 + 0x28) = *(undefined8 *)(puVar1 + 2);
    *(undefined8 *)(lVar2 + 0x30) = 0;
    *(undefined8 *)(lVar2 + 0x38) = 0;
    uVar3 = FUN_1800b1920();
    *(undefined8 *)(lVar2 + 0x30) = uVar3;
  }
  return lVar2;
}

