
longlong FUN_1805fbc20(void)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 *in_R9;
  
  lVar2 = FUN_1805a1950();
  puVar1 = (undefined8 *)(lVar2 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    *(undefined8 *)(lVar2 + 0x28) = 0xf;
    *(undefined8 *)(lVar2 + 0x20) = 0;
    *(undefined1 *)puVar1 = 0;
    if ((ulonglong)in_R9[3] < 0x10) {
      if (in_R9[2] != -1) {
        memmove(puVar1,in_R9);
      }
    }
    else {
      *puVar1 = *in_R9;
      *in_R9 = 0;
    }
    *(undefined8 *)(lVar2 + 0x20) = in_R9[2];
    *(undefined8 *)(lVar2 + 0x28) = in_R9[3];
    in_R9[3] = 0xf;
    in_R9[2] = 0;
    *(undefined1 *)in_R9 = 0;
  }
  return lVar2;
}

