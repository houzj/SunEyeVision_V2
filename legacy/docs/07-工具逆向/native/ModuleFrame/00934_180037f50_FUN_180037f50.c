
longlong FUN_180037f50(longlong param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  if (param_1 != param_2) {
    lVar2 = param_3;
    lVar3 = param_1 + 0x10;
    do {
      *(undefined2 *)(lVar2 + 8) = *(undefined2 *)(lVar3 + -8);
      FUN_180030f00(lVar2 + 0x10,lVar3);
      *(undefined8 *)(lVar2 + 0x28) = *(undefined8 *)(lVar3 + 0x18);
      *(undefined8 *)(lVar2 + 0x30) = *(undefined8 *)(lVar3 + 0x20);
      FUN_180032250(lVar2 + 0x38,lVar3 + 0x28);
      *(undefined2 *)(lVar2 + 0x50) = *(undefined2 *)(lVar3 + 0x40);
      param_3 = lVar2 + 0x68;
      *(undefined2 *)(lVar2 + 0x52) = *(undefined2 *)(lVar3 + 0x42);
      *(undefined2 *)(lVar2 + 0x54) = *(undefined2 *)(lVar3 + 0x44);
      *(undefined1 *)(lVar2 + 0x56) = *(undefined1 *)(lVar3 + 0x46);
      *(undefined1 *)(lVar2 + 0x57) = *(undefined1 *)(lVar3 + 0x47);
      *(undefined1 *)(lVar2 + 0x58) = *(undefined1 *)(lVar3 + 0x48);
      *(undefined1 *)(lVar2 + 0x59) = *(undefined1 *)(lVar3 + 0x49);
      *(undefined4 *)(lVar2 + 0x5c) = *(undefined4 *)(lVar3 + 0x4c);
      *(undefined4 *)(lVar2 + 0x60) = *(undefined4 *)(lVar3 + 0x50);
      *(undefined2 *)(lVar2 + 100) = *(undefined2 *)(lVar3 + 0x54);
      lVar1 = lVar3 + 0x58;
      lVar2 = param_3;
      lVar3 = lVar3 + 0x68;
    } while (lVar1 != param_2);
  }
  return param_3;
}

