
longlong FUN_180038240(longlong param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  
  if (param_1 != param_2) {
    lVar2 = param_1 + 0x10;
    do {
      *(undefined2 *)(param_3 + 8) = *(undefined2 *)(lVar2 + -8);
      FUN_180030f00(param_3 + 0x10,lVar2);
      *(undefined8 *)(param_3 + 0x28) = *(undefined8 *)(lVar2 + 0x18);
      *(undefined8 *)(param_3 + 0x30) = *(undefined8 *)(lVar2 + 0x20);
      FUN_180032250(param_3 + 0x38,lVar2 + 0x28);
      *(undefined4 *)(param_3 + 0x50) = *(undefined4 *)(lVar2 + 0x40);
      *(undefined1 *)(param_3 + 0x54) = *(undefined1 *)(lVar2 + 0x44);
      *(undefined1 *)(param_3 + 0x55) = *(undefined1 *)(lVar2 + 0x45);
      FUN_180026840(param_3 + 0x58,lVar2 + 0x48);
      lVar1 = lVar2 + 0x60;
      param_3 = param_3 + 0x70;
      lVar2 = lVar2 + 0x70;
    } while (lVar1 != param_2);
  }
  return param_3;
}

