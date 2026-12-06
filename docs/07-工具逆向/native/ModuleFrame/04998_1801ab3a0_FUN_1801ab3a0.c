
longlong * FUN_1801ab3a0(longlong *param_1)

{
  if ((int)param_1[6] == 1) {
    FUN_1801940b0(param_1 + 5);
    if ((int)param_1[6] == 1) {
      (**(code **)(*param_1 + 0x50))(param_1);
      *(undefined4 *)(param_1 + 6) = 2;
    }
    FUN_1801941b0(param_1 + 5);
  }
  *(undefined4 *)(param_1 + 6) = 0;
  return param_1 + 7;
}

