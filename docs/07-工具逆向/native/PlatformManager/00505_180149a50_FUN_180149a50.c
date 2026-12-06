
void FUN_180149a50(undefined8 param_1,undefined8 *param_2)

{
  if (((*(byte *)(param_2 + 7) & 1) != 0) && (*(int *)(param_2 + 0x14) == 0)) {
    if (param_2[0x19] != 0) {
      func_0x00018074608e();
      param_2[0x19] = 0;
    }
    if (param_2[0x16] != 0) {
      func_0x00018074608e();
      param_2[0x16] = 0;
    }
    if (param_2[0x17] != 0) {
      func_0x00018074608e();
      param_2[0x17] = 0;
    }
    if (param_2[8] != 0) {
      func_0x00018074608e();
      param_2[8] = 0;
    }
    if (param_2[0x18] != 0) {
      func_0x00018074608e();
      param_2[0x18] = 0;
    }
    *(undefined8 *)param_2[5] = param_2[4];
    *(undefined8 *)(param_2[4] + 8) = param_2[5];
    *(int *)(param_2[2] + 0x10) = *(int *)(param_2[2] + 0x10) + -1;
    *(uint *)(param_2 + 7) = *(uint *)(param_2 + 7) | 2;
    if ((code *)*param_2 != (code *)0x0) {
      (*(code *)*param_2)(param_2);
    }
  }
  return;
}

