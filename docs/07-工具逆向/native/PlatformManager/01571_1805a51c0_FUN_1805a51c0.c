
void FUN_1805a51c0(void)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined8 *in_R9;
  
  lVar2 = FUN_1805a50c0();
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
    *(undefined8 *)(lVar2 + 0x50) = in_R9[8];
  }
  return;
}

