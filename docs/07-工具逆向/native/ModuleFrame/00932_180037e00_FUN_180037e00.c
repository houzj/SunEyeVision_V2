
longlong FUN_180037e00(longlong param_1,longlong param_2,longlong param_3)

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
      *(undefined2 *)(param_3 + 0x50) = *(undefined2 *)(lVar2 + 0x40);
      *(undefined2 *)(param_3 + 0x52) = *(undefined2 *)(lVar2 + 0x42);
      *(undefined2 *)(param_3 + 0x54) = *(undefined2 *)(lVar2 + 0x44);
      *(undefined2 *)(param_3 + 0x56) = *(undefined2 *)(lVar2 + 0x46);
      *(undefined2 *)(param_3 + 0x58) = *(undefined2 *)(lVar2 + 0x48);
      *(undefined1 *)(param_3 + 0x5a) = *(undefined1 *)(lVar2 + 0x4a);
      *(undefined1 *)(param_3 + 0x5b) = *(undefined1 *)(lVar2 + 0x4b);
      *(undefined1 *)(param_3 + 0x5c) = *(undefined1 *)(lVar2 + 0x4c);
      *(undefined1 *)(param_3 + 0x5d) = *(undefined1 *)(lVar2 + 0x4d);
      FUN_180026840(param_3 + 0x60,lVar2 + 0x50);
      lVar1 = lVar2 + 0x68;
      param_3 = param_3 + 0x78;
      lVar2 = lVar2 + 0x78;
    } while (lVar1 != param_2);
  }
  return param_3;
}

