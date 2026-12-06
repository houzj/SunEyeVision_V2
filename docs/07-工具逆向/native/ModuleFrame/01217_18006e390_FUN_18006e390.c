
void FUN_18006e390(longlong *param_1)

{
  FUN_18006e930(param_1,*(undefined8 *)(*param_1 + 8));
  *(longlong *)(*param_1 + 8) = *param_1;
  *(longlong *)*param_1 = *param_1;
  *(longlong *)(*param_1 + 0x10) = *param_1;
  param_1[1] = 0;
  return;
}

