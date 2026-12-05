
void FUN_18008bca0(undefined4 *param_1,undefined4 *param_2)

{
  *(short *)(param_2 + 0xc) = (short)param_1[0xb];
  *(undefined4 *)((longlong)param_2 + 0x32) = param_1[10];
  *(undefined4 *)((longlong)param_2 + 0x22) = param_1[0xd];
  *(undefined4 *)((longlong)param_2 + 0x46) = param_1[10];
  *(undefined4 *)((longlong)param_2 + 6) = param_1[9];
  *(undefined8 *)((longlong)param_2 + 10) = *(undefined8 *)(param_1 + 0x12);
  *(undefined8 *)((longlong)param_2 + 0x12) = *(undefined8 *)(param_1 + 0x14);
  *(undefined4 *)((longlong)param_2 + 0x1a) = *param_1;
  *(undefined4 *)((longlong)param_2 + 0x3e) = param_1[0xe];
  *(undefined8 *)((longlong)param_2 + 0x36) = *(undefined8 *)(param_1 + 0x16);
  *(undefined4 *)((longlong)param_2 + 0x26) = param_1[0xf];
  *(undefined4 *)((longlong)param_2 + 0x1e) = param_1[0xc];
  *param_2 = param_1[0x11];
  *(undefined4 *)((longlong)param_2 + 0x42) = param_1[0x10];
  *(undefined4 *)((longlong)param_2 + 0x2a) = param_1[0x1a];
  *(short *)((longlong)param_2 + 0x2e) = (short)param_1[0x1b];
  return;
}

