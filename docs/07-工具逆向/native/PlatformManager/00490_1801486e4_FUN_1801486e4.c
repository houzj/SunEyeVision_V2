
void FUN_1801486e4(undefined8 param_1,undefined8 *param_2)

{
  if (((*(byte *)(param_2 + 7) & 1) != 0) && (*(char *)(param_2 + 0x13) == '\0')) {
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

