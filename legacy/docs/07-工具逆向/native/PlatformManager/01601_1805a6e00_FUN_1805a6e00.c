
longlong * FUN_1805a6e00(longlong *param_1,longlong param_2)

{
  *param_1 = param_2;
  if (param_2 != 0) {
    EnterCriticalSection(param_2);
  }
  return param_1;
}

