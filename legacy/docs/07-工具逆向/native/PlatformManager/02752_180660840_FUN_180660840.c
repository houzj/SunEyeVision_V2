
longlong FUN_180660840(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = FUN_1805a3b20();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined4 *)(lVar2 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar2 + 0x20) = *(undefined4 *)*param_3;
    puVar1 = (undefined8 *)(lVar2 + 0x28);
    *puVar1 = 0;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    uVar3 = FUN_180596d80(puVar1);
    *puVar1 = uVar3;
  }
  return lVar2;
}

