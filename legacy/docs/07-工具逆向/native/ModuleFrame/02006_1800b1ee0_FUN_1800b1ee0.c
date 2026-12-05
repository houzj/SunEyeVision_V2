
longlong FUN_1800b1ee0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  
  lVar1 = FUN_18007f150();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined4 *)(lVar1 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x20) = *(undefined4 *)*param_3;
    *(undefined8 *)(lVar1 + 0x28) = 0;
    *(undefined8 *)(lVar1 + 0x30) = 0;
    uVar2 = FUN_18003c820();
    *(undefined8 *)(lVar1 + 0x28) = uVar2;
  }
  return lVar1;
}

