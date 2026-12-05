
longlong FUN_1800e5130(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = FUN_180073490();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined4 *)(lVar2 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar2 + 0x20) = *(undefined4 *)*param_3;
    puVar1 = (undefined8 *)(lVar2 + 0x28);
    *puVar1 = 0;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    uVar3 = FUN_180079120(puVar1);
    *puVar1 = uVar3;
    *(undefined8 *)(lVar2 + 0x38) = 0;
    *(undefined8 *)(lVar2 + 0x40) = 0;
    uVar3 = FUN_180079120(lVar2 + 0x38);
    *(undefined8 *)(lVar2 + 0x38) = uVar3;
  }
  return lVar2;
}

