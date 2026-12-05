
longlong FUN_18071f8c0(longlong param_1,longlong param_2,longlong param_3)

{
  if ((param_1 != param_2) && (param_2 != param_3)) {
    FUN_18071ea70();
  }
  return param_1 + (param_3 - param_2 >> 3) * 8;
}

