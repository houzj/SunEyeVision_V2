
longlong FUN_1806fcda0(longlong *param_1)

{
  if ((int)param_1[6] == 0) {
    func_0x0001806e5a40(param_1 + 5);
    if ((int)param_1[6] == 0) {
      (**(code **)(*param_1 + 0x48))(param_1);
      *(undefined4 *)(param_1 + 6) = 2;
    }
    func_0x0001806e5b40(param_1 + 5);
    *(undefined4 *)(param_1 + 6) = 1;
    return param_1[2];
  }
  *(undefined4 *)(param_1 + 6) = 1;
  return param_1[2];
}

