
undefined8 FUN_18007d920(undefined8 param_1,int *param_2,undefined4 *param_3)

{
  int iVar1;
  undefined8 uVar2;
  
  iVar1 = *param_2;
  if (iVar1 == 0) {
    *param_3 = 0;
  }
  else if (iVar1 == 1) {
    *param_3 = 1;
  }
  else if (iVar1 == 2) {
    *param_3 = 2;
    param_3[1] = param_2[1];
  }
  else if (iVar1 == 3) {
    *param_3 = 3;
    param_3[1] = param_2[1];
    uVar2 = *(undefined8 *)(param_2 + 4);
    *(undefined8 *)(param_3 + 2) = *(undefined8 *)(param_2 + 2);
    *(undefined8 *)(param_3 + 4) = uVar2;
    uVar2 = *(undefined8 *)(param_2 + 8);
    *(undefined8 *)(param_3 + 6) = *(undefined8 *)(param_2 + 6);
    *(undefined8 *)(param_3 + 8) = uVar2;
    uVar2 = *(undefined8 *)(param_2 + 0xc);
    *(undefined8 *)(param_3 + 10) = *(undefined8 *)(param_2 + 10);
    *(undefined8 *)(param_3 + 0xc) = uVar2;
    uVar2 = *(undefined8 *)(param_2 + 0x10);
    *(undefined8 *)(param_3 + 0xe) = *(undefined8 *)(param_2 + 0xe);
    *(undefined8 *)(param_3 + 0x10) = uVar2;
    uVar2 = *(undefined8 *)(param_2 + 0x14);
    *(undefined8 *)(param_3 + 0x12) = *(undefined8 *)(param_2 + 0x12);
    *(undefined8 *)(param_3 + 0x14) = uVar2;
    uVar2 = *(undefined8 *)(param_2 + 0x18);
    *(undefined8 *)(param_3 + 0x16) = *(undefined8 *)(param_2 + 0x16);
    *(undefined8 *)(param_3 + 0x18) = uVar2;
    uVar2 = *(undefined8 *)(param_2 + 0x1c);
    *(undefined8 *)(param_3 + 0x1a) = *(undefined8 *)(param_2 + 0x1a);
    *(undefined8 *)(param_3 + 0x1c) = uVar2;
    uVar2 = *(undefined8 *)(param_2 + 0x20);
    *(undefined8 *)(param_3 + 0x1e) = *(undefined8 *)(param_2 + 0x1e);
    *(undefined8 *)(param_3 + 0x20) = uVar2;
  }
  param_3[0x32] = param_2[0x22];
  uVar2 = *(undefined8 *)(param_2 + 0x25);
  *(undefined8 *)(param_3 + 0x33) = *(undefined8 *)(param_2 + 0x23);
  *(undefined8 *)(param_3 + 0x35) = uVar2;
  uVar2 = *(undefined8 *)(param_2 + 0x29);
  *(undefined8 *)(param_3 + 0x37) = *(undefined8 *)(param_2 + 0x27);
  *(undefined8 *)(param_3 + 0x39) = uVar2;
  uVar2 = *(undefined8 *)(param_2 + 0x2d);
  *(undefined8 *)(param_3 + 0x3b) = *(undefined8 *)(param_2 + 0x2b);
  *(undefined8 *)(param_3 + 0x3d) = uVar2;
  uVar2 = *(undefined8 *)(param_2 + 0x31);
  *(undefined8 *)(param_3 + 0x3f) = *(undefined8 *)(param_2 + 0x2f);
  *(undefined8 *)(param_3 + 0x41) = uVar2;
  uVar2 = *(undefined8 *)(param_2 + 0x35);
  *(undefined8 *)(param_3 + 0x43) = *(undefined8 *)(param_2 + 0x33);
  *(undefined8 *)(param_3 + 0x45) = uVar2;
  uVar2 = *(undefined8 *)(param_2 + 0x39);
  *(undefined8 *)(param_3 + 0x47) = *(undefined8 *)(param_2 + 0x37);
  *(undefined8 *)(param_3 + 0x49) = uVar2;
  uVar2 = *(undefined8 *)(param_2 + 0x3d);
  *(undefined8 *)(param_3 + 0x4b) = *(undefined8 *)(param_2 + 0x3b);
  *(undefined8 *)(param_3 + 0x4d) = uVar2;
  uVar2 = *(undefined8 *)(param_2 + 0x41);
  *(undefined8 *)(param_3 + 0x4f) = *(undefined8 *)(param_2 + 0x3f);
  *(undefined8 *)(param_3 + 0x51) = uVar2;
  return 0;
}

