
undefined8 FUN_180144460(int *param_1,undefined4 *param_2)

{
  int iVar1;
  undefined8 uVar2;
  
  iVar1 = *param_1;
  if (iVar1 == 0) {
    *param_2 = 0;
  }
  else if (iVar1 == 1) {
    *param_2 = 1;
  }
  else if (iVar1 == 2) {
    *param_2 = 2;
    param_2[1] = param_1[1];
  }
  else if (iVar1 == 3) {
    *param_2 = 3;
    param_2[1] = param_1[1];
    uVar2 = *(undefined8 *)(param_1 + 4);
    *(undefined8 *)(param_2 + 2) = *(undefined8 *)(param_1 + 2);
    *(undefined8 *)(param_2 + 4) = uVar2;
    uVar2 = *(undefined8 *)(param_1 + 8);
    *(undefined8 *)(param_2 + 6) = *(undefined8 *)(param_1 + 6);
    *(undefined8 *)(param_2 + 8) = uVar2;
    uVar2 = *(undefined8 *)(param_1 + 0xc);
    *(undefined8 *)(param_2 + 10) = *(undefined8 *)(param_1 + 10);
    *(undefined8 *)(param_2 + 0xc) = uVar2;
    uVar2 = *(undefined8 *)(param_1 + 0x10);
    *(undefined8 *)(param_2 + 0xe) = *(undefined8 *)(param_1 + 0xe);
    *(undefined8 *)(param_2 + 0x10) = uVar2;
    uVar2 = *(undefined8 *)(param_1 + 0x14);
    *(undefined8 *)(param_2 + 0x12) = *(undefined8 *)(param_1 + 0x12);
    *(undefined8 *)(param_2 + 0x14) = uVar2;
    uVar2 = *(undefined8 *)(param_1 + 0x18);
    *(undefined8 *)(param_2 + 0x16) = *(undefined8 *)(param_1 + 0x16);
    *(undefined8 *)(param_2 + 0x18) = uVar2;
    uVar2 = *(undefined8 *)(param_1 + 0x1c);
    *(undefined8 *)(param_2 + 0x1a) = *(undefined8 *)(param_1 + 0x1a);
    *(undefined8 *)(param_2 + 0x1c) = uVar2;
    uVar2 = *(undefined8 *)(param_1 + 0x20);
    *(undefined8 *)(param_2 + 0x1e) = *(undefined8 *)(param_1 + 0x1e);
    *(undefined8 *)(param_2 + 0x20) = uVar2;
  }
  param_2[0x22] = param_1[0x32];
  uVar2 = *(undefined8 *)(param_1 + 0x35);
  *(undefined8 *)(param_2 + 0x23) = *(undefined8 *)(param_1 + 0x33);
  *(undefined8 *)(param_2 + 0x25) = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x39);
  *(undefined8 *)(param_2 + 0x27) = *(undefined8 *)(param_1 + 0x37);
  *(undefined8 *)(param_2 + 0x29) = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x3d);
  *(undefined8 *)(param_2 + 0x2b) = *(undefined8 *)(param_1 + 0x3b);
  *(undefined8 *)(param_2 + 0x2d) = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x41);
  *(undefined8 *)(param_2 + 0x2f) = *(undefined8 *)(param_1 + 0x3f);
  *(undefined8 *)(param_2 + 0x31) = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x45);
  *(undefined8 *)(param_2 + 0x33) = *(undefined8 *)(param_1 + 0x43);
  *(undefined8 *)(param_2 + 0x35) = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x49);
  *(undefined8 *)(param_2 + 0x37) = *(undefined8 *)(param_1 + 0x47);
  *(undefined8 *)(param_2 + 0x39) = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x4d);
  *(undefined8 *)(param_2 + 0x3b) = *(undefined8 *)(param_1 + 0x4b);
  *(undefined8 *)(param_2 + 0x3d) = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x51);
  *(undefined8 *)(param_2 + 0x3f) = *(undefined8 *)(param_1 + 0x4f);
  *(undefined8 *)(param_2 + 0x41) = uVar2;
  return 0;
}

