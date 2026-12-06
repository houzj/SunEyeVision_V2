
longlong FUN_1800ab6c0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined2 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = FUN_180073490();
  puVar1 = (undefined2 *)(lVar3 + 0x20);
  *(undefined2 *)(lVar3 + 0x18) = 0;
  if (puVar1 != (undefined2 *)0x0) {
    uVar2 = *param_3;
    *(undefined8 *)(lVar3 + 0x38) = 7;
    *(undefined8 *)(lVar3 + 0x30) = 0;
    *puVar1 = 0;
    FUN_18003ee10(puVar1,uVar2);
    *(undefined4 *)(lVar3 + 0x40) = 0;
  }
  return lVar3;
}

