
longlong FUN_1801ab400(longlong *param_1)

{
  if ((int)param_1[6] == 0) {
    FUN_1801940b0(param_1 + 5);
    if ((int)param_1[6] == 0) {
      (**(code **)(*param_1 + 0x48))(param_1);
      *(undefined4 *)(param_1 + 6) = 2;
    }
    FUN_1801941b0(param_1 + 5);
    *(undefined4 *)(param_1 + 6) = 1;
    return param_1[2];
  }
  *(undefined4 *)(param_1 + 6) = 1;
  return param_1[2];
}

