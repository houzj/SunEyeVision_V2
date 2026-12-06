
void FUN_18008abb0(longlong param_1,undefined4 *param_2,undefined8 *param_3,undefined4 *param_4)

{
  undefined4 uVar1;
  
  *param_4 = 0x150;
  *(undefined1 *)(param_4 + 1) = *(undefined1 *)(param_1 + 4);
  *(undefined1 *)((longlong)param_4 + 5) = *(undefined1 *)(param_1 + 5);
  param_4[3] = *(undefined4 *)(param_1 + 0xc);
  param_4[4] = *(undefined4 *)(param_1 + 0x10);
  uVar1 = FUN_18008ada0(param_1 + 0x24);
  param_4[5] = uVar1;
  param_4[6] = *(undefined4 *)(param_1 + 0x30);
  param_4[7] = *(undefined4 *)(param_1 + 0x34);
  param_4[8] = *(undefined4 *)(param_1 + 0x38);
  param_4[9] = (uint)*(byte *)(param_1 + 0x3c);
  param_4[10] = *(undefined4 *)(param_1 + 0x3d);
  *(undefined1 *)(param_4 + 2) = *(undefined1 *)(param_1 + 8);
  *(undefined1 *)((longlong)param_4 + 9) = *(undefined1 *)(param_1 + 9);
  *(undefined1 *)((longlong)param_4 + 10) = *(undefined1 *)(param_1 + 10);
  *(undefined1 *)((longlong)param_4 + 0xb) = *(undefined1 *)(param_1 + 0xb);
  if (param_2 != (undefined4 *)0x0) {
    param_4[0xc] = *param_2;
    param_4[0xb] = param_2[1];
  }
  if (param_3 != (undefined8 *)0x0) {
    param_4[0x51] = (uint)*(byte *)(param_3 + 1);
    *(undefined8 *)(param_4 + 0x52) = *param_3;
  }
  *(undefined8 *)(param_4 + 0xd) = *(undefined8 *)(param_1 + 0x14);
  *(undefined8 *)(param_4 + 0xf) = *(undefined8 *)(param_1 + 0x1c);
  func_0x000180746604(param_4 + 0x11,param_1 + 0x41,0x80);
  func_0x000180746604(param_4 + 0x31,param_1 + 0xc1,0x80);
  return;
}

