
longlong FUN_1800c27e0(void)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined8 *in_R9;
  
  lVar2 = FUN_1800c2880();
  if ((undefined8 *)(lVar2 + 0x10) != (undefined8 *)0x0) {
    uVar1 = in_R9[1];
    *(undefined8 *)(lVar2 + 0x10) = *in_R9;
    *(undefined8 *)(lVar2 + 0x18) = uVar1;
    uVar1 = in_R9[3];
    *(undefined8 *)(lVar2 + 0x20) = in_R9[2];
    *(undefined8 *)(lVar2 + 0x28) = uVar1;
    uVar1 = in_R9[5];
    *(undefined8 *)(lVar2 + 0x30) = in_R9[4];
    *(undefined8 *)(lVar2 + 0x38) = uVar1;
    uVar1 = in_R9[7];
    *(undefined8 *)(lVar2 + 0x40) = in_R9[6];
    *(undefined8 *)(lVar2 + 0x48) = uVar1;
    uVar1 = in_R9[9];
    *(undefined8 *)(lVar2 + 0x50) = in_R9[8];
    *(undefined8 *)(lVar2 + 0x58) = uVar1;
    uVar1 = in_R9[0xb];
    *(undefined8 *)(lVar2 + 0x60) = in_R9[10];
    *(undefined8 *)(lVar2 + 0x68) = uVar1;
    uVar1 = in_R9[0xd];
    *(undefined8 *)(lVar2 + 0x70) = in_R9[0xc];
    *(undefined8 *)(lVar2 + 0x78) = uVar1;
    uVar1 = in_R9[0xf];
    *(undefined8 *)(lVar2 + 0x80) = in_R9[0xe];
    *(undefined8 *)(lVar2 + 0x88) = uVar1;
    uVar1 = in_R9[0x11];
    *(undefined8 *)(lVar2 + 0x90) = in_R9[0x10];
    *(undefined8 *)(lVar2 + 0x98) = uVar1;
    uVar1 = in_R9[0x13];
    *(undefined8 *)(lVar2 + 0xa0) = in_R9[0x12];
    *(undefined8 *)(lVar2 + 0xa8) = uVar1;
    uVar1 = in_R9[0x15];
    *(undefined8 *)(lVar2 + 0xb0) = in_R9[0x14];
    *(undefined8 *)(lVar2 + 0xb8) = uVar1;
    uVar1 = in_R9[0x17];
    *(undefined8 *)(lVar2 + 0xc0) = in_R9[0x16];
    *(undefined8 *)(lVar2 + 200) = uVar1;
    *(undefined4 *)(lVar2 + 0xd0) = *(undefined4 *)(in_R9 + 0x18);
  }
  return lVar2;
}

