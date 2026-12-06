
longlong FUN_1800d7790(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  longlong lVar5;
  undefined8 uVar6;
  
  lVar5 = FUN_180020970();
  *(undefined2 *)(lVar5 + 0x18) = 0;
  if ((undefined4 *)(lVar5 + 0x20) != (undefined4 *)0x0) {
    puVar1 = (undefined4 *)*param_3;
    uVar2 = puVar1[1];
    uVar3 = puVar1[2];
    uVar4 = puVar1[3];
    *(undefined4 *)(lVar5 + 0x20) = *puVar1;
    *(undefined4 *)(lVar5 + 0x24) = uVar2;
    *(undefined4 *)(lVar5 + 0x28) = uVar3;
    *(undefined4 *)(lVar5 + 0x2c) = uVar4;
    *(undefined8 *)(lVar5 + 0x30) = 0;
    *(undefined8 *)(lVar5 + 0x38) = 0;
    uVar6 = FUN_1800b1920();
    *(undefined8 *)(lVar5 + 0x30) = uVar6;
  }
  return lVar5;
}

