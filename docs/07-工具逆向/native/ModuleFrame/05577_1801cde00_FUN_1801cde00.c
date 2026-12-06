
longlong FUN_1801cde00(longlong param_1,longlong param_2,longlong param_3)

{
  if ((param_1 != param_2) && (param_2 != param_3)) {
    FUN_1801ccfb0();
  }
  return param_1 + (param_3 - param_2 >> 3) * 8;
}

